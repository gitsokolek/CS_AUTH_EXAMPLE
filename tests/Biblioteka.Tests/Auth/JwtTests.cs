// Zapis base64url, w którym zapisane są części JWT.
using System.Buffers.Text;
// Kody odpowiedzi, na przykład OK albo Unauthorized.
using System.Net;
// Losowanie cudzego klucza.
using System.Security.Cryptography;
// Zamiana tekstu na bajty.
using System.Text;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;
// Ustawienia strażnika, który sprawdza JWT.
using Microsoft.AspNetCore.Authentication.JwtBearer;
// Wyciąganie części programu, na przykład tajnego klucza.
using Microsoft.Extensions.DependencyInjection;
// Odczytywanie ustawień części programu.
using Microsoft.Extensions.Options;
// Tworzenie JWT.
using Microsoft.IdentityModel.JsonWebTokens;
// Przepis na JWT i klucze.
using Microsoft.IdentityModel.Tokens;

// Szufladka na testy logowania, haseł i tokenów.
namespace Biblioteka.Tests.Auth;

/// <summary>
/// Po co: testy strażnika, który sprawdza JWT. Próbujemy go oszukać na wiele sposobów.
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class JwtTests : ApiTest
{
    /// <summary>Adres, pod który wpuszcza się tylko admina z ważnym JWT.</summary>
    private const string AdminPath = "/api/admin/accounts";

    /// <summary>Oszustwa: nazwa i zmiana, którą robimy w poprawnym przepisie na bilet admina.</summary>
    private static readonly Dictionary<string, Action<SecurityTokenDescriptor>> Forgeries = new()
    {
        // Podpis zrobiony innym kluczem.
        ["cudzy klucz"] = recipe => recipe.SigningCredentials =
            new SigningCredentials(new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32)), SecurityAlgorithms.HmacSha256),
        // W ogóle bez podpisu.
        ["bez podpisu"] = recipe => recipe.SigningCredentials = null,
        // Bilet wystawiony przez kogoś innego.
        ["inny wystawca"] = recipe => recipe.Issuer = "ktos-inny",
        // Bilet do innego programu.
        ["inny odbiorca"] = recipe => recipe.Audience = "inny-program",
        // Inny rodzaj tokena.
        ["inny rodzaj"] = recipe => recipe.TokenType = "JWT",
        // Bilet, który nigdy się nie kończy.
        ["bez daty końca"] = recipe => recipe.Expires = null,
        // Bilet bez daty początku.
        ["bez daty początku"] = recipe => recipe.NotBefore = null,
        // Bilet, który zacznie działać dopiero za chwilę.
        ["z przyszłości"] = recipe => recipe.NotBefore = TestApp.Start.UtcDateTime.AddSeconds(1)
    };

    /// <summary>Nazwy oszustw, po jednym teście na każde.</summary>
    public static TheoryData<string> ForgeryNames => [.. Forgeries.Keys];

    /// <summary>Po co: JWT działa 15 sekund i ani chwili dłużej (wymaganie 4.3).</summary>
    /// <param name="seconds">Ile sekund minęło.</param>
    /// <param name="expected">Spodziewana odpowiedź.</param>
    [Theory]
    [InlineData(14, HttpStatusCode.OK)]
    [InlineData(15, HttpStatusCode.Unauthorized)]
    public async Task JwtWorksForFifteenSeconds(int seconds, HttpStatusCode expected)
    {
        // Logujemy się.
        var admin = await App.LogInAsync(Role.Admin);

        // Przesuwamy zegar.
        App.Clock.Advance(TimeSpan.FromSeconds(seconds));

        // Sprawdzamy, czy bilet jeszcze działa.
        Assert.Equal(expected, await admin.TryAsync(HttpMethod.Get, AdminPath));
    }

    /// <summary>Po co: próba kontrolna. Bilet zrobiony przez test bez żadnej zmiany jest przyjmowany.</summary>
    [Fact]
    public async Task UnchangedRecipeIsAccepted() =>
        // Dzięki temu wiemy, że w następnym teście bilet odpada przez oszustwo, a nie przez błąd w teście.
        Assert.Equal(HttpStatusCode.OK, await TryJwtAsync(Create(_ => { })));

    /// <summary>Po co: każdy podrobiony bilet odpada.</summary>
    /// <param name="forgery">Nazwa oszustwa.</param>
    [Theory]
    [MemberData(nameof(ForgeryNames))]
    public async Task ForgedJwtIsRejected(string forgery) =>
        // Robimy podróbkę i pokazujemy ją strażnikowi.
        Assert.Equal(HttpStatusCode.Unauthorized, await TryJwtAsync(Create(Forgeries[forgery])));

    /// <summary>Po co: strażnik uznaje tylko jedną metodę podpisu. Z długiej listy złodziej wybrałby najsłabszą (OWASP ASVS 9.1.2).</summary>
    [Fact]
    public void OnlyOneSigningMethodIsAllowed() =>
        // Zaglądamy do ustawień strażnika. HS256 to skrót od HMAC-SHA256.
        Assert.Equal(["HS256"], App.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme).TokenValidationParameters.ValidAlgorithms);

    /// <summary>Po co: klient nie zostanie adminem, gdy przerobi napis na swoim bilecie.</summary>
    [Fact]
    public async Task ChangedRoleBreaksTheSignature()
    {
        // Klient z prawdziwym biletem.
        var client = await App.LogInAsync(Role.Client);
        // Rozcinamy bilet na trzy części.
        var parts = client.AccessToken.Split('.');

        // W środkowej części zamieniamy rolę client na admin.
        var payload = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(parts[1])).Replace("\"role\":\"client\"", "\"role\":\"admin\"");
        // Wkładamy zmienioną część z powrotem.
        parts[1] = Base64Url.EncodeToString(Encoding.UTF8.GetBytes(payload));

        // Podpis pasował tylko do starej treści, więc strażnik odrzuca bilet.
        Assert.Equal(HttpStatusCode.Unauthorized, await TryJwtAsync(string.Join('.', parts)));
    }

    /// <summary>
    /// Po co: tworzy poprawny bilet admina, a potem psuje go w wybrany sposób.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wspólny pomocnik testów z podróbkami.</remarks>
    /// <param name="change">Zmiana w przepisie.</param>
    /// <returns>Gotowy JWT.</returns>
    private string Create(Action<SecurityTokenDescriptor> change)
    {
        // Przepis taki sam jak w klasie JwtIssuer, z prawdziwym kluczem serwera.
        var recipe = new SecurityTokenDescriptor
        {
            // Rodzaj tokena.
            TokenType = "at+jwt",
            Issuer = "biblioteka",
            Audience = "biblioteka-api",
            // Od kiedy działa.
            NotBefore = TestApp.Start.UtcDateTime,
            Expires = TestApp.Start.UtcDateTime.AddSeconds(15),
            // Napisy: konto numer 1, rola admin i losowa sesja.
            Claims = new Dictionary<string, object> { ["sub"] = "1", ["role"] = "admin", ["sid"] = Guid.NewGuid().ToString() },
            // Podpis prawdziwym kluczem.
            SigningCredentials = new SigningCredentials(App.Services.GetRequiredService<SymmetricSecurityKey>(), SecurityAlgorithms.HmacSha256)
        };

        // Psujemy przepis.
        change(recipe);

        // Tworzymy bilet. Wyłączamy dopisywanie brakujących dat, bo jedna z podróbek ma ich nie mieć.
        return new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(recipe);
    }

    /// <summary>
    /// Po co: pokazuje strażnikowi podany bilet.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wspólny pomocnik testów z podróbkami.</remarks>
    /// <param name="jwt">Bilet.</param>
    /// <returns>Kod odpowiedzi.</returns>
    private Task<HttpStatusCode> TryJwtAsync(string jwt)
    {
        // Ktoś, kto się nie logował.
        var visitor = App.CreateVisitor(Role.Admin);
        // Ma jednak jakiś bilet.
        visitor.AccessToken = jwt;

        // Próbuje wejść tam, gdzie wolno tylko adminowi.
        return visitor.TryAsync(HttpMethod.Get, AdminPath);
    }
}
