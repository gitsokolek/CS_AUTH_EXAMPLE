// Kody odpowiedzi, na przykład RequestEntityTooLarge.
using System.Net;
// Wysyłanie danych w formacie JSON.
using System.Net.Http.Json;
// Serwer, przeglądarka i wspólne czynności.
using Biblioteka.E2E.Tools;

// Szufladka na testy strony.
namespace Biblioteka.E2E;

/// <summary>
/// Po co: testy ustawień, które działają tylko na prawdziwym serwerze Kestrel, a nie w szybkich testach.
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
/// <param name="browser">Wspólna przeglądarka.</param>
public sealed class RealServerTests(EdgeBrowser browser) : PageTest(browser)
{
    /// <summary>Po co: serwer nie podaje swojej nazwy, bo ułatwiłaby szukanie dziur.</summary>
    [Fact]
    public async Task ServerDoesNotIntroduceItself()
    {
        // Łączymy się z serwerem.
        using var http = new HttpClient { BaseAddress = Address };
        // Pobieramy stronę główną.
        using var response = await http.GetAsync(new Uri("/", UriKind.Relative), TestContext.Current.CancellationToken);

        // Strona jest.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        // Nagłówka z nazwą serwera nie ma.
        Assert.Empty(response.Headers.Server);
    }

    /// <summary>Po co: ogromne żądanie odpada, zanim zajmie pamięć serwera (OWASP API4).</summary>
    [Fact]
    public async Task HugeRequestIsRejected()
    {
        // Łączymy się z serwerem, który przyjmuje najwyżej 16 kilobajtów.
        using var http = new HttpClient { BaseAddress = Address };
        // Wysyłamy login długi na 17 tysięcy liter.
        using var response = await http.PostAsJsonAsync(
            "/api/auth/client/login", new { login = new string('a', 17_000), password = "x" }, TestContext.Current.CancellationToken);

        // Serwer odmawia.
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        // Wyjaśnia też dlaczego.
        Assert.Contains("Żądanie jest za duże.", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
