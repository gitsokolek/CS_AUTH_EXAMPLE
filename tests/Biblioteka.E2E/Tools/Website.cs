// Adres IP własnego komputera.
using System.Net;
// Ustawienia hostingu, które test może podmienić.
using Microsoft.AspNetCore.Hosting;
// Uruchamianie całej aplikacji razem z testem.
using Microsoft.AspNetCore.Mvc.Testing;
// Dziennik zdarzeń.
using Microsoft.Extensions.Logging;

// Szufladka na narzędzia pomagające w testach strony.
namespace Biblioteka.E2E.Tools;

/// <summary>
/// Po co: uruchamia web service na prawdziwym serwerze, żeby mogła się z nim połączyć przeglądarka.
/// </summary>
/// <remarks>Gdzie i w jakim celu: klasa <see cref="PageTest"/> tworzy nowy egzemplarz dla każdego testu, więc każdy ma świeżą bazę.</remarks>
public sealed class Website : WebApplicationFactory<Program>
{
    /// <summary>Ile sekund działa JWT w tych testach. Krócej niż naprawdę, żeby nie czekać 15 sekund.</summary>
    private const int JwtSeconds = 3;

    /// <summary>
    /// Po co: włącza serwer.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="PageTest"/> przed otwarciem strony.</remarks>
    /// <returns>Adres strony.</returns>
    public Uri Start()
    {
        // Kestrel to prawdziwy serwer. Numer 0 znaczy „wybierz dowolny wolny port”, więc nic się z nami nie pokłóci.
        UseKestrel(options => options.Listen(IPAddress.Loopback, 0));

        // Uruchamiamy serwer.
        StartServer();

        // Program odpowiada tylko pod nazwą localhost, więc taką nazwę wstawiamy do adresu.
        return new UriBuilder(ClientOptions.BaseAddress) { Host = "localhost" }.Uri;
    }

    /// <summary>
    /// Po co: zmienia ustawienia programu na wygodne w testach.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: klasa bazowa woła ją raz, przed uruchomieniem programu.</remarks>
    /// <param name="builder">Budowniczy serwera.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Krótszy czas życia JWT.
        builder.UseSetting("Tokens:AccessTokenLifetime", TimeSpan.FromSeconds(JwtSeconds).ToString());

        // Testy logują się często, więc limit prób jest wysoki.
        builder.UseSetting("LoginAttemptsPerMinute", "100000");

        // Wyłączamy zapiski w konsoli, bo zasłaniałyby wyniki testów.
        builder.ConfigureLogging(logging => logging.ClearProviders());
    }
}
