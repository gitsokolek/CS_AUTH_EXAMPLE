// CultureInfo.InvariantCulture, czyli zapis liczb taki sam na każdym komputerze.
using System.Globalization;
// Liczniki prób.
using System.Threading.RateLimiting;

// Szufladka na ustawienia serwera.
namespace Biblioteka.Api.Hosting;

/// <summary>
/// Po co: ogranicza liczbę prób logowania. Automat zgadujący hasła szybko się zatrzyma.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: Program.cs woła <see cref="AddLoginRateLimit"/>, a adresy z hasłem w <see cref="Auth.AuthEndpoints"/>
/// włączają limit po nazwie. Liczymy próby z jednego komputera, a nie na jedno konto.
/// Dzięki temu złośliwy ktoś nie zablokuje konta innej osobie (OWASP ASVS 6.1.1 i 6.3.1).
/// </remarks>
public static class LoginRateLimit
{
    /// <summary>Nazwa limitu. Po niej rozpoznają go adresy API.</summary>
    public const string PolicyName = "login";

    /// <summary>
    /// Po co: dokłada limit do aplikacji.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją raz, przed zbudowaniem aplikacji.</remarks>
    /// <param name="builder">Budowniczy aplikacji, do którego dokładamy kolejne części.</param>
    public static void AddLoginRateLimit(this WebApplicationBuilder builder) =>
        // Włączamy wbudowane w ASP.NET Core ograniczanie liczby żądań.
        builder.Services.AddRateLimiter(options =>
        {
            // Kod 429 znaczy „za dużo prób”.
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Każdy komputer, rozpoznany po adresie IP, ma własny licznik.
            options.AddPolicy(PolicyName, http => RateLimitPartition.GetFixedWindowLimiter(
                // Adres IP komputera, z którego przyszło żądanie.
                partitionKey: http.Connection.RemoteIpAddress,
                // Zasady liczenia dla jednego komputera.
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    // Ile prób wolno zrobić. Liczbę bierzemy z pliku appsettings.json.
                    PermitLimit = http.RequestServices.GetRequiredService<IConfiguration>().GetValue<int>("LoginAttemptsPerMinute"),
                    // Po minucie liczymy od zera.
                    Window = TimeSpan.FromMinutes(1)
                }));

            // Ten kod działa, gdy ktoś przekroczył limit.
            options.OnRejected = (context, _) =>
            {
                // Sprawdzamy, ile trzeba poczekać.
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var wait))
                {
                    // Mówimy o tym w nagłówku Retry-After, w pełnych sekundach.
                    context.HttpContext.Response.Headers.RetryAfter =
                        Math.Ceiling(wait.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                }

                // Nie mamy na co czekać, więc od razu zgłaszamy koniec pracy.
                return ValueTask.CompletedTask;
            };
        });
}
