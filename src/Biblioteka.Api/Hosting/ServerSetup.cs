// Wersje szyfrowanego połączenia TLS.
using System.Security.Authentication;
// Zasady nazywania pól w formacie JSON.
using System.Text.Json;
// Zapisywanie ról i statusów słowami zamiast liczbami.
using System.Text.Json.Serialization;

// Szufladka na ustawienia serwera.
namespace Biblioteka.Api.Hosting;

/// <summary>
/// Po co: ogólne ustawienia serwera: szyfrowanie, rozmiar żądań, JSON i wiadomości o błędach.
/// </summary>
/// <remarks>Gdzie i w jakim celu: Program.cs woła <see cref="AddServer"/> raz, przed zbudowaniem aplikacji.</remarks>
public static class ServerSetup
{
    /// <summary>Największy rozmiar żądania: 16 kilobajtów. Login, hasło czy tytuł książki zajmują dużo mniej.</summary>
    private const int MaxRequestBytes = 16 * 1024;

    /// <summary>Ile dni przeglądarka ma pamiętać, że ta strona działa tylko przez https (rok).</summary>
    private const int HstsDays = 365;

    /// <summary>
    /// Po co: dokłada do aplikacji ogólne ustawienia serwera.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją na początku.</remarks>
    /// <param name="builder">Budowniczy aplikacji, do którego dokładamy kolejne części.</param>
    public static void AddServer(this WebApplicationBuilder builder)
    {
        // Kestrel to serwer wbudowany w ASP.NET Core. To on rozmawia z przeglądarką.
        builder.WebHost.ConfigureKestrel(options =>
        {
            // Nie chwalimy się nazwą serwera. Włamywaczowi ułatwiłaby szukanie dziur.
            options.AddServerHeader = false;
            // Zbyt duże żądania odrzucamy od razu, żeby nikt nie zapchał serwera (OWASP API4).
            options.Limits.MaxRequestBodySize = MaxRequestBytes;
            // Pozwalamy tylko na nowoczesne szyfrowanie: TLS 1.2 i 1.3 (OWASP ASVS 12.1.1).
            options.ConfigureHttpsDefaults(https => https.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13);
        });

        // HSTS: przeglądarka zapamiętuje, żeby zawsze łączyć się przez https (OWASP ASVS 3.4.1).
        builder.Services.AddHsts(options =>
        {
            // Jak długo ma pamiętać.
            options.MaxAge = TimeSpan.FromDays(HstsDays);
            // Zasada obejmuje też wszystkie poddomeny.
            options.IncludeSubDomains = true;
        });

        // Role i statusy zapisujemy w JSON-ie słowami („gold”), a nie liczbami.
        builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(
            // Nazwy zaczynają się małą literą, a liczb w ich miejscu nie przyjmujemy.
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false)));

        // ASP.NET Core sam sprawdza zasady zapisane nad polami, na przykład Required.
        builder.Services.AddValidation();

        // Zepsute dane to pomyłka użytkownika, a nie awaria programu. Nie zaśmiecamy nią dziennika, także na komputerze programisty.
        builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

        // Wszystkie błędy wysyłamy w jednym, standardowym formacie (RFC 9457), a metoda Simplify usuwa z nich szczegóły techniczne.
        builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = Simplify);
    }

    /// <summary>
    /// Po co: zamienia opis błędu na taki, który zrozumie człowiek i z którego nic nie wyczyta włamywacz (OWASP A10).
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: ASP.NET Core woła ją przed wysłaniem każdej odpowiedzi z błędem.</remarks>
    /// <param name="context">Przygotowana odpowiedź z błędem.</param>
    private static void Simplify(ProblemDetailsContext context)
    {
        // Jeśli nikt nie wpisał wyjaśnienia, dodajemy własne, dobrane do kodu błędu.
        context.ProblemDetails.Detail ??= Explain(context.HttpContext.Response.StatusCode);

        // Lista błędów w poszczególnych polach istnieje tylko przy kodzie 400.
        if (context.ProblemDetails is HttpValidationProblemDetails { Errors: var errors })
        {
            // Nazwa pola ze znakiem $ oznacza wartość, której .NET nie umiał odczytać z JSON-a.
            foreach (var field in errors.Keys.Where(field => field.StartsWith('$')).ToList())
            {
                // Gotowy opis jest po angielsku i zdradza nazwy naszych klas, więc wstawiamy własny.
                errors[field] = ["Nie da się odczytać tej wartości. Sprawdź, czy JSON jest dobrze zapisany."];
            }
        }
    }

    /// <summary>
    /// Po co: tłumaczy kod błędu na zwykłe zdanie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="Simplify"/>, gdy błąd zgłosił sam ASP.NET Core, a nie nasz kod.</remarks>
    /// <param name="statusCode">Kod odpowiedzi HTTP.</param>
    /// <returns>Wyjaśnienie po polsku.</returns>
    private static string Explain(int statusCode) => statusCode switch
    {
        // Błąd w przysłanych danych.
        StatusCodes.Status400BadRequest => "W przysłanych danych jest błąd. Popraw je i spróbuj ponownie.",
        // Brak biletu albo bilet nieważny.
        StatusCodes.Status401Unauthorized => "Brakuje ważnego JWT. Zaloguj się albo odśwież token.",
        // Bilet ważny, ale rola nie ta.
        StatusCodes.Status403Forbidden => "Twoja rola na to nie pozwala.",
        // Zły adres.
        StatusCodes.Status404NotFound => "Pod tym adresem nic nie ma.",
        // Dobry adres, ale zła metoda, na przykład GET zamiast POST.
        StatusCodes.Status405MethodNotAllowed => "Ten adres nie obsługuje takiej metody HTTP.",
        // Żądanie większe niż MaxRequestBytes.
        StatusCodes.Status413PayloadTooLarge => "Żądanie jest za duże.",
        // Dane w innym formacie niż JSON.
        StatusCodes.Status415UnsupportedMediaType => "Wyślij dane w formacie JSON.",
        // Za dużo prób logowania.
        StatusCodes.Status429TooManyRequests => "Za dużo prób. Odczekaj chwilę i spróbuj ponownie.",
        // Każdy inny problem. Szczegóły zapisujemy tylko w dzienniku serwera.
        _ => "Coś poszło nie tak. Spróbuj ponownie."
    };
}
