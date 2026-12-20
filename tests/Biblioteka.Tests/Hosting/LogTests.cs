// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;

// Szufladka na testy ustawień serwera i zabezpieczeń.
namespace Biblioteka.Tests.Hosting;

/// <summary>
/// Po co: testy dziennika. Mają w nim być ważne zdarzenia, ale żadnych haseł ani tokenów (OWASP A09).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class LogTests : ApiTest
{
    /// <summary>Po co: w dzienniku widać logowania, odmowy i próbę użycia skradzionego tokena.</summary>
    [Fact]
    public async Task ImportantEventsAreLogged()
    {
        // Udane logowanie admina, który ma konto numer 1.
        var admin = await App.LogInAsync(Role.Admin);
        // Nieudane logowanie.
        await App.CreateVisitor(Role.Admin).LogInAsync("admin", "zle");
        // Wejście bez JWT.
        await App.CreateVisitor(Role.Admin).TryAsync(HttpMethod.Get, "/api/admin/accounts");
        // Wejście z JWT, ale złą rolą.
        await admin.TryAsync(HttpMethod.Get, "/api/loans");
        // Złodziej ma własną „przeglądarkę”.
        var thief = App.CreateVisitor(Role.Admin);
        // Kopiuje do niej refresh token admina.
        thief.RefreshToken = admin.RefreshToken;
        // Admin odświeża JWT, więc skopiowany token jest już zużyty.
        await admin.RefreshAsync();
        // Złodziej próbuje go użyć.
        await thief.RefreshAsync();

        // W dzienniku jest udane logowanie.
        Assert.Contains("Logowanie: rola Admin, konto 1, udane: True", App.Log.Text);
        // Jest nieudane logowanie.
        Assert.Contains("Logowanie: rola Admin, konto 1, udane: False", App.Log.Text);
        // Jest wejście bez JWT.
        Assert.Contains("GET /api/admin/accounts: kod 401, konto brak", App.Log.Text);
        // Jest wejście ze złą rolą.
        Assert.Contains("GET /api/loans: kod 403, konto 1", App.Log.Text);
        // Jest też ostrzeżenie o skradzionym tokenie.
        Assert.Contains("Warning: Refresh token użyty drugi raz. Kończę sesję konta 1.", App.Log.Text);
    }

    /// <summary>Po co: ktoś, kto przeczyta dziennik, nie pozna żadnego hasła ani tokena.</summary>
    [Fact]
    public async Task SecretsAreNeverLogged()
    {
        // Klient zakłada konto i loguje się.
        var client = await App.LogInAsync(Role.Client, "ola");
        // Ktoś wpisuje hasło w polu na login.
        await App.CreateVisitor(Role.Client).LogInAsync("haslo-wpisane-w-zle-pole", "cokolwiek-innego");
        // Zapamiętujemy pierwsze tokeny klienta.
        var (firstJwt, firstRefreshToken) = (client.AccessToken, client.RefreshToken);
        // Klient odświeża JWT.
        await client.RefreshAsync();
        // Klient zmienia hasło.
        await client.TryAsync(HttpMethod.Put, "/api/account/password", new { currentPassword = TestApp.Password, password = "srebrny-rower-9" });

        // Dziennik nie jest pusty.
        Assert.Contains("PUT /api/account/password: kod 204", App.Log.Text);
        // Wszystkie tajne teksty z tego testu.
        string[] secrets = [TestApp.Password, "srebrny-rower-9", "haslo-wpisane-w-zle-pole", "cokolwiek-innego",
            firstJwt, firstRefreshToken, client.AccessToken, client.RefreshToken];
        // Żadnego z nich nie ma w dzienniku.
        Assert.All(secrets, secret => Assert.DoesNotContain(secret, App.Log.Text));
    }

    /// <summary>Po co: nikt nie dopisze do dziennika fałszywego zdarzenia za pomocą dziwnego adresu.</summary>
    [Fact]
    public async Task FakeEntriesCannotBeInjected()
    {
        // Znaki %0A to ukryty Enter, po którym mógłby się zacząć zmyślony wpis.
        await App.CreateVisitor(Role.Client).TryAsync(HttpMethod.Get, "/api/x%0AInformation: Logowanie: rola Admin, konto 1, udane: True");

        // Dziwny adres jest w dzienniku, ale zamiast Entera ma kod %0A.
        Assert.Contains("GET /api/x%0AInformation", App.Log.Text);
        // Żadna linijka nie zaczyna się od zmyślonego wpisu.
        Assert.DoesNotContain("\nInformation: Logowanie", App.Log.Text);
    }
}
