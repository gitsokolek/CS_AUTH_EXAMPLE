// Kody odpowiedzi, na przykład OK albo BadRequest.
using System.Net;
// Wysyłanie zwykłego tekstu.
using System.Text;
// Odczytywanie dowolnego JSON-a.
using System.Text.Json;
// Zarządzanie kontami.
using Biblioteka.Api.Accounts;
// Ustawienia tokenów.
using Biblioteka.Api.Auth;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;
// Składanie programu z części.
using Microsoft.AspNetCore.Builder;
// Uruchamianie całej aplikacji wewnątrz testu.
using Microsoft.AspNetCore.Mvc.Testing;
// Podmienianie części programu na testowe.
using Microsoft.AspNetCore.TestHost;
// Ustawienia zapisane w pamięci zamiast w pliku.
using Microsoft.Extensions.Configuration;
// Lista części programu.
using Microsoft.Extensions.DependencyInjection;
// Dziennik zdarzeń.
using Microsoft.Extensions.Logging;
// Błąd zgłaszany, gdy ustawienia są złe.
using Microsoft.Extensions.Options;

// Szufladka na testy ustawień serwera i zabezpieczeń.
namespace Biblioteka.Tests.Hosting;

/// <summary>
/// Po co: testy ogólnego zachowania serwera: nagłówków, błędów, plików strony i ustawień.
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class ServerTests : ApiTest
{
    /// <summary>Po co: nagłówki bezpieczeństwa są w każdej odpowiedzi: na stronie, w API i przy błędzie.</summary>
    /// <param name="path">Adres.</param>
    /// <param name="cacheControl">Co przeglądarka ma zrobić z kopią odpowiedzi.</param>
    [Theory]
    [InlineData("/", "no-cache")]
    [InlineData("/js/app.js", "no-cache")]
    [InlineData("/api/books", "no-store")]
    [InlineData("/api/nic-tu-nie-ma", "no-store")]
    public async Task EveryResponseHasSecurityHeaders(string path, string cacheControl)
    {
        // Wystarczy zwykłe wejście bez logowania.
        using var response = await App.CreateVisitor(Role.Client).SendAsync(HttpMethod.Get, path);

        // Skrypty, style i dane tylko z naszego serwera.
        Assert.Equal("default-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'; form-action 'self'",
            response.Headers.GetValues("Content-Security-Policy").Single());
        // Przeglądarka nie zgaduje rodzaju pliku.
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        // Inne strony nie dowiedzą się, skąd ktoś przyszedł.
        Assert.Equal("no-referrer", response.Headers.GetValues("Referrer-Policy").Single());
        // Inne strony nie sterują naszym oknem.
        Assert.Equal("same-origin", response.Headers.GetValues("Cross-Origin-Opener-Policy").Single());
        // Inne strony nie wczytują naszych plików.
        Assert.Equal("same-origin", response.Headers.GetValues("Cross-Origin-Resource-Policy").Single());
        // Odpowiedzi API przeglądarka zapomina, a pliki strony zawsze sprawdza.
        Assert.Equal(cacheControl, response.Headers.CacheControl!.ToString());
        // Nie pozwalamy innym stronom czytać odpowiedzi.
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    /// <summary>Po co: strona działa pod adresem głównym, a pliki z ustawieniami są niedostępne (wymaganie 6.1).</summary>
    /// <param name="path">Adres.</param>
    /// <param name="expected">Spodziewany rodzaj treści.</param>
    [Theory]
    [InlineData("/", "text/html")]
    [InlineData("/css/site.css", "text/css")]
    [InlineData("/js/session.js", "text/javascript")]
    [InlineData("/favicon.svg", "image/svg+xml")]
    [InlineData("/appsettings.json", "application/problem+json")]
    [InlineData("/lib/alpinejs-csp-3.17.6/LICENSE.md", "application/problem+json")]
    public async Task OnlyPageFilesAreServed(string path, string expected)
    {
        // Wchodzimy jak zwykła przeglądarka.
        using var response = await App.CreateVisitor(Role.Client).SendAsync(HttpMethod.Get, path);

        // Rodzaj application/problem+json oznacza, że zamiast pliku przyszło wyjaśnienie błędu.
        Assert.Equal(expected, response.Content.Headers.ContentType!.MediaType);
    }

    /// <summary>Po co: zepsute dane to zwykły błąd 400 z wyjaśnieniem po polsku.</summary>
    /// <param name="content">Treść, której nie da się odczytać.</param>
    [Theory]
    [InlineData("{zepsuty")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("")]
    public async Task BrokenJsonIsExplained(string content)
    {
        // Wysyłamy zepsutą treść.
        var (status, text) = await PostTextAsync(App, "/api/auth/client/login", content);

        // Kod 400 znaczy „w danych jest błąd”.
        Assert.Equal(HttpStatusCode.BadRequest, status);
        // Wyjaśnienie jest po polsku.
        Assert.Contains("W przysłanych danych jest błąd.", text);
        // To nie jest awaria programu, więc w dzienniku nie ma błędu.
        Assert.DoesNotContain("Error:", App.Log.Text);
    }

    /// <summary>Po co: odpowiedź wskazuje złe pole, ale nie zdradza nazw klas ani języka programu (OWASP A10).</summary>
    /// <param name="content">Treść ze złą wartością.</param>
    /// <param name="field">Pole, które ma wskazać serwer. Znak $ to cała treść.</param>
    [Theory]
    [InlineData("""{"login":5,"password":"x"}""", "$.login")]
    [InlineData("{zepsuty", "$")]
    public async Task WrongValueRevealsNothing(string content, string field)
    {
        // Wysyłamy złą wartość.
        var (_, text) = await PostTextAsync(App, "/api/auth/client/login", content);

        // Wyjaśnienie przy złym polu.
        var message = JsonDocument.Parse(text).RootElement.GetProperty("errors").GetProperty(field)[0].GetString();
        // Stoi tam nasze zdanie, a nie gotowy opis z .NET.
        Assert.Equal("Nie da się odczytać tej wartości. Sprawdź, czy JSON jest dobrze zapisany.", message);
        // W całej odpowiedzi nie ma nazw klas.
        Assert.DoesNotContain("System.", text);
    }

    /// <summary>Po co: gdy w programie zdarzy się niespodziewany błąd, użytkownik nie widzi żadnych szczegółów (OWASP A10).</summary>
    [Fact]
    public async Task UnexpectedErrorRevealsNothing()
    {
        // Psujemy program: zarządzanie kontami zgłasza błąd z tajną informacją.
        await using var broken = App.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddScoped<AccountService>(_ => throw new InvalidOperationException("tajna informacja"))));

        // Próbujemy się zalogować.
        var (status, text) = await PostTextAsync(broken, "/api/auth/admin/login", """{"login":"admin","password":"admin"}""");

        // Kod 500 znaczy „awaria po stronie serwera”.
        Assert.Equal(HttpStatusCode.InternalServerError, status);
        // Wiadomość jest spokojna.
        Assert.Contains("Coś poszło nie tak. Spróbuj ponownie.", text);
        // Nie ma w niej tajnej informacji.
        Assert.DoesNotContain("tajna informacja", text);
        // Programista znajdzie szczegóły w dzienniku.
        Assert.Contains("tajna informacja", App.Log.Text);
    }

    /// <summary>Po co: serwer odpowiada tylko pod własną nazwą.</summary>
    [Fact]
    public async Task ForeignHostNameIsRejected()
    {
        // Ktoś wpisuje inną nazwę serwera.
        using var http = App.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://zla-strona.example") });
        // Próbuje otworzyć stronę.
        using var response = await http.GetAsync(new Uri("/", UriKind.Relative), TestContext.Current.CancellationToken);

        // Serwer odmawia.
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>Po co: na prawdziwym serwerze nie ma konta admin/admin. Bez podania własnych danych program nie wystartuje.</summary>
    [Fact]
    public async Task ProductionNeedsItsOwnFirstAdmin()
    {
        // Program w trybie Production, bez żadnych dodatkowych ustawień.
        await using var app = new TestApp { Settings = { ["environment"] = "Production" } };

        // Start się nie udaje.
        var error = Assert.Throws<OptionsValidationException>(() => app.Services);
        // Błąd mówi, czego brakuje.
        Assert.Contains("Ustaw FirstAdmin:Login, czyli login pierwszego admina.", error.Message);
    }

    /// <summary>Po co: po podaniu danych admina program w trybie Production działa i wymusza https.</summary>
    [Fact]
    public async Task ProductionWorksWithItsOwnFirstAdmin()
    {
        // Login i hasło admina podane w ustawieniach. Nazwa serwera inna niż localhost, bo dla niej HSTS jest wyłączony.
        await using var app = new TestApp
        {
            // Ustawienia tylko dla tego testu.
            Settings =
            {
                // Tryb prawdziwego serwera.
                ["environment"] = "Production",
                // Login pierwszego admina.
                ["FirstAdmin:Login"] = "szefowa",
                ["FirstAdmin:Password"] = TestApp.Password,
                // Nazwa serwera.
                ["AllowedHosts"] = "biblioteka.example"
            }
        };
        // Łączymy się pod nową nazwą.
        using var http = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://biblioteka.example") });

        // Dane admin/admin nie działają.
        Assert.Equal(HttpStatusCode.Unauthorized, await new ApiUser(http, Role.Admin).LogInAsync("admin", "admin"));
        // Nowe dane działają.
        Assert.Equal(HttpStatusCode.OK, await new ApiUser(http, Role.Admin).LogInAsync("szefowa", TestApp.Password));

        // Otwieramy stronę.
        using var response = await http.GetAsync(new Uri("/", UriKind.Relative), TestContext.Current.CancellationToken);
        // Przeglądarka ma przez rok pamiętać, że wolno tylko https.
        Assert.Equal("max-age=31536000; includeSubDomains", response.Headers.GetValues("Strict-Transport-Security").Single());
    }

    /// <summary>Po co: bezsensowne ustawienia tokenów zatrzymują program już przy starcie.</summary>
    /// <param name="name">Nazwa ustawienia.</param>
    /// <param name="value">Zła wartość.</param>
    [Theory]
    [InlineData("Tokens:AccessTokenLifetime", "00:00:00")]
    [InlineData("Tokens:AccessTokenLifetime", "01:00:00")]
    [InlineData("Tokens:RefreshTokenLifetime", "2.00:00:00")]
    [InlineData("Tokens:Issuer", "")]
    [InlineData("Tokens:Audience", "")]
    public async Task WrongTokenSettingsStopTheProgram(string name, string value)
    {
        // Budujemy samą część programu odpowiedzialną za tokeny. Błąd przy starcie trafia wtedy prosto do testu.
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });

        // Wpisujemy dobre ustawienia, takie jak w pliku appsettings.json.
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            // Wystawca.
            ["Tokens:Issuer"] = "biblioteka",
            ["Tokens:Audience"] = "biblioteka-api",
            // Czas ważności JWT.
            ["Tokens:AccessTokenLifetime"] = "00:00:15",
            ["Tokens:RefreshTokenLifetime"] = "00:30:00"
        });

        // Jedno z nich psujemy.
        builder.Configuration[name] = value;

        // Wyłączamy zapiski w konsoli, bo zasłaniałyby wyniki testów.
        builder.Logging.ClearProviders();

        // Dokładamy tokeny.
        builder.AddTokens();
        // Składamy program.
        await using var app = builder.Build();

        // Start kończy się błędem.
        var error = await Assert.ThrowsAsync<OptionsValidationException>(() => app.StartAsync(TestContext.Current.CancellationToken));
        // Błąd podaje nazwę złego ustawienia.
        Assert.Contains(name, error.Message);
    }

    /// <summary>
    /// Po co: wysyła dowolny tekst, nawet taki, który nie jest poprawnym JSON-em.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy zepsutych danych. Klasa ApiUser zawsze tworzy poprawny JSON, więc się do tego nie nadaje.</remarks>
    /// <param name="app">Program, do którego wysyłamy.</param>
    /// <param name="path">Adres.</param>
    /// <param name="content">Treść żądania.</param>
    /// <returns>Kod i treść odpowiedzi.</returns>
    private static async Task<(HttpStatusCode Status, string Text)> PostTextAsync(
        WebApplicationFactory<Program> app, string path, string content)
    {
        // Łączymy się przez https.
        using var http = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        // Mówimy, że to JSON, choć czasem to nieprawda.
        using var body = new StringContent(content, Encoding.UTF8, "application/json");

        // Wysyłamy.
        using var response = await http.PostAsync(path, body, TestContext.Current.CancellationToken);
        // Oddajemy kod i treść odpowiedzi.
        return (response.StatusCode, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
