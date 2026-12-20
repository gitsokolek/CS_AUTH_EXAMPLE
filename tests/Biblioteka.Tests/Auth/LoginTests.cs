// Kody odpowiedzi, na przykład OK albo Unauthorized.
using System.Net;
// Odczytywanie danych w formacie JSON.
using System.Net.Http.Json;
// Odczytywanie dowolnego JSON-a.
using System.Text.Json;
// Sprawdzanie kont i haseł.
using Biblioteka.Api.Accounts;
// Zakładanie sesji.
using Biblioteka.Api.Auth;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;
// Pobieranie części programu po ich typie.
using Microsoft.Extensions.DependencyInjection;
// Odczytywanie JWT.
using Microsoft.IdentityModel.JsonWebTokens;

// Szufladka na testy logowania, haseł i tokenów.
namespace Biblioteka.Tests.Auth;

/// <summary>
/// Po co: testy logowania, wylogowania i ciasteczka z refresh tokenem.
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class LoginTests : ApiTest
{
    /// <summary>Wszystkie pary: rola konta i rola z adresu logowania. Razem dziewięć.</summary>
    public static MatrixTheoryData<Role, Role> RolePairs { get; } = new(Enum.GetValues<Role>(), Enum.GetValues<Role>());

    /// <summary>Po co: każda rola loguje się tylko na swoim adresie (wymaganie 4.1).</summary>
    /// <param name="accountRole">Rola konta.</param>
    /// <param name="addressRole">Rola z adresu logowania.</param>
    [Theory]
    [MemberData(nameof(RolePairs))]
    public async Task EachRoleLogsInOnlyAtItsOwnAddress(Role accountRole, Role addressRole)
    {
        // Zakładamy konto.
        await App.CreateAccountAsync(accountRole, "jan");

        // Próbujemy się zalogować pod wybranym adresem.
        var status = await App.CreateVisitor(addressRole).LogInAsync("jan", TestApp.Password);

        // Udać się może tylko wtedy, gdy rola konta i rola z adresu są takie same.
        Assert.Equal(accountRole == addressRole ? HttpStatusCode.OK : HttpStatusCode.Unauthorized, status);
    }

    /// <summary>Po co: odpowiedź nie zdradza, czy zły był login, czy hasło.</summary>
    [Fact]
    public async Task WrongPasswordAndUnknownLoginGiveTheSameAnswer()
    {
        // Ktoś, kto zgaduje.
        var visitor = App.CreateVisitor(Role.Admin);

        // Dobry login i złe hasło.
        var wrongPassword = await visitor.ReadAsync(HttpMethod.Post, visitor.AuthPath + "/login", new { login = "admin", password = "zle" });
        // Login, którego nie ma.
        var unknownLogin = await visitor.ReadAsync(HttpMethod.Post, visitor.AuthPath + "/login", new { login = "nikt", password = "zle" });

        // Przy złym haśle jest odmowa.
        Assert.Equal(401, wrongPassword.GetProperty("status").GetInt32());
        // Przy złym loginie też.
        Assert.Equal(401, unknownLogin.GetProperty("status").GetInt32());
        // Wyjaśnienie nie mówi, co było źle.
        Assert.Equal("Zły login lub hasło.", wrongPassword.GetProperty("detail").GetString());
        // Jest identyczne w obu przypadkach.
        Assert.Equal("Zły login lub hasło.", unknownLogin.GetProperty("detail").GetString());
    }

    /// <summary>Po co: gdy admin zmieni hasło albo skasuje konto w chwili, gdy ktoś loguje się starym hasłem, sesja nie powstaje.</summary>
    /// <param name="deleted">Prawda, gdy admin kasuje konto, a fałsz, gdy zmienia hasło.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChangedAccountStopsLoginInProgress(bool deleted)
    {
        // Admin, który za chwilę coś zmieni.
        var admin = await App.LogInAsync(Role.Admin);
        // Konto, na które ktoś się loguje.
        await App.CreateAccountAsync(Role.Librarian, "jan");
        // Wołamy kroki logowania po kolei, prosto z programu. Z zewnątrz nie da się trafić dokładnie w przerwę między nimi.
        await using var scope = App.Services.CreateAsyncScope();

        // Krok pierwszy: login i hasło się zgadzają.
        var account = await scope.ServiceProvider.GetRequiredService<AccountService>()
            .FindByPasswordAsync(Role.Librarian, "jan", TestApp.Password);
        // Takie konto istnieje.
        Assert.NotNull(account);

        // Właśnie teraz wkracza admin.
        var path = $"/api/admin/accounts/{account.Id}";
        // Kasuje konto albo ustawia nowe hasło.
        Assert.Equal(HttpStatusCode.NoContent, deleted
            ? await admin.TryAsync(HttpMethod.Delete, path)
            : await admin.TryAsync(HttpMethod.Put, path + "/password", new { password = "srebrny-rower-9" }));

        // Krok drugi: stare hasło nie otwiera już sesji.
        Assert.Null(await scope.ServiceProvider.GetRequiredService<SessionService>().StartAsync(account));
    }

    /// <summary>Po co: w JWT jest napisane, kim jest użytkownik, a bilet działa 15 sekund (wymagania 4.3 i 5.3).</summary>
    /// <param name="role">Rola konta.</param>
    /// <param name="expectedRole">Rola, która ma być w JWT.</param>
    /// <param name="expectedStatus">Status, który ma być w JWT, albo null, gdy ma go nie być.</param>
    [Theory]
    [InlineData(Role.Admin, "admin", null)]
    [InlineData(Role.Librarian, "librarian", null)]
    [InlineData(Role.Client, "client", "bronze")]
    public async Task JwtSaysWhoTheUserIs(Role role, string expectedRole, string? expectedStatus)
    {
        // Logujemy się.
        var user = await App.LogInAsync(role, "jan");
        // Czytamy JWT.
        var jwt = new JsonWebToken(user.AccessToken);

        // Login.
        Assert.Equal("jan", jwt.GetClaim("name").Value);
        // Rola.
        Assert.Equal(expectedRole, jwt.GetClaim("role").Value);
        // Numer konta.
        Assert.Equal((await App.FindAccountIdAsync("jan")).ToString(), jwt.Subject);
        // Status ma tylko klient.
        Assert.Equal(expectedStatus, jwt.Claims.SingleOrDefault(claim => claim.Type == "status")?.Value);
        // Bilet wydano właśnie teraz.
        Assert.Equal(TestApp.Start.UtcDateTime, jwt.IssuedAt);
        // Straci ważność dokładnie 15 sekund później.
        Assert.Equal(TestApp.Start.UtcDateTime.AddSeconds(15), jwt.ValidTo);
    }

    /// <summary>Po co: refresh token jest tylko w ciasteczku, do którego nie ma dostępu żaden skrypt.</summary>
    [Fact]
    public async Task RefreshTokenIsHiddenInSafeCookie()
    {
        // Ktoś, kto się jeszcze nie zalogował.
        var visitor = App.CreateVisitor(Role.Admin);
        // Loguje się, a my oglądamy całą odpowiedź.
        using var response = await visitor.SendAsync(HttpMethod.Post, visitor.AuthPath + "/login", new { login = "admin", password = "admin" });
        // Ciasteczko z odpowiedzi.
        var cookie = response.Headers.GetValues("Set-Cookie").Single();
        // Treść odpowiedzi.
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        // Ciasteczko ma bezpieczną nazwę.
        Assert.StartsWith("__Host-refresh-admin=", cookie);
        // Ma też wszystkie cechy ochronne.
        Assert.Contains("; path=/; secure; samesite=strict; httponly", cookie);
        // Znika razem z końcem sesji, czyli po 30 minutach.
        Assert.Contains("; expires=Tue, 01 Jan 2030 12:30:00 GMT", cookie);
        // W treści odpowiedzi jest tylko JWT i jego czas.
        Assert.Equal(["accessToken", "expiresInSeconds"], body.EnumerateObject().Select(property => property.Name));
    }

    /// <summary>Po co: ponowne logowanie w tej samej przeglądarce zamyka starą sesję.</summary>
    [Fact]
    public async Task NewLoginEndsPreviousSessionInTheSameBrowser()
    {
        // Pierwsze logowanie.
        var user = await App.LogInAsync(Role.Admin);
        // Zapamiętujemy JWT.
        var firstJwt = user.AccessToken;

        // Drugie logowanie. Przeglądarka dołącza ciasteczko z pierwszego.
        await user.LogInAsync("admin", "admin");

        // Nowy JWT działa.
        Assert.Equal(HttpStatusCode.OK, await user.TryAsync(HttpMethod.Get, "/api/admin/accounts"));
        // Wracamy do starego.
        user.AccessToken = firstJwt;
        // Ten już nie działa.
        Assert.Equal(HttpStatusCode.Unauthorized, await user.TryAsync(HttpMethod.Get, "/api/admin/accounts"));
    }

    /// <summary>Po co: po wylogowaniu od razu przestaje działać i JWT, i refresh token, choć zegar nie ruszył.</summary>
    [Fact]
    public async Task LogoutStopsBothTokensAtOnce()
    {
        // Ktoś loguje się na jednym komputerze.
        var user = await App.LogInAsync(Role.Admin);
        // Ta sama osoba loguje się na drugim.
        var otherComputer = await App.LogInAsync(Role.Admin);

        // Wylogowujemy się na jednym.
        using var response = await user.SendAsync(HttpMethod.Post, user.AuthPath + "/logout");

        // Serwer potwierdza.
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        // Każe też wyrzucić ciasteczko: ustawia datę ważności z dalekiej przeszłości.
        Assert.Contains("__Host-refresh-admin=; expires=Thu, 01 Jan 1970", response.Headers.GetValues("Set-Cookie").Single());
        // JWT nie działa.
        Assert.Equal(HttpStatusCode.Unauthorized, await user.TryAsync(HttpMethod.Get, "/api/admin/accounts"));
        // Refresh token też nie.
        Assert.Equal(HttpStatusCode.Unauthorized, await user.RefreshAsync());
        // Drugi komputer pozostaje zalogowany.
        Assert.Equal(HttpStatusCode.OK, await otherComputer.TryAsync(HttpMethod.Get, "/api/admin/accounts"));
    }

    /// <summary>Po co: wylogowanie kogoś, kto nie jest zalogowany, nie jest błędem.</summary>
    [Fact]
    public async Task LogoutWithoutSessionIsHarmless()
    {
        // Ktoś bez ciasteczka.
        var visitor = App.CreateVisitor(Role.Client);

        // Odpowiedź jest taka sama jak przy zwykłym wylogowaniu.
        Assert.Equal(HttpStatusCode.NoContent, await visitor.TryAsync(HttpMethod.Post, visitor.AuthPath + "/logout"));
    }
}
