// Rozpoznawanie rodzaju pliku po jego końcówce.
using Microsoft.AspNetCore.StaticFiles;

// Szufladka na ustawienia serwera.
namespace Biblioteka.Api.Hosting;

/// <summary>
/// Po co: trzy „przystanki”, przez które przechodzi każde żądanie: dziennik, nagłówki bezpieczeństwa i pliki strony.
/// </summary>
/// <remarks>Gdzie i w jakim celu: Program.cs ustawia je w odpowiedniej kolejności, zanim żądanie dotrze do adresów API.</remarks>
public static class ServerPipeline
{
    /// <summary>Wszystkie adresy API zaczynają się tak samo.</summary>
    private const string ApiPath = "/api";

    /// <summary>
    /// Zasady dla przeglądarki: skąd strona może brać skrypty, style i dane. Wszystko tylko z naszego serwera.
    /// Nawet gdyby ktoś przemycił na stronę cudzy skrypt, przeglądarka go nie uruchomi (OWASP ASVS 3.4.3).
    /// </summary>
    private const string ContentSecurityPolicy =
        "default-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'; form-action 'self'";

    /// <summary>Rodzaje plików, które serwer oddaje. Innych nie wyda, nawet gdyby leżały w folderze strony (OWASP ASVS 13.4.7).</summary>
    private static readonly Dictionary<string, string> AllowedFiles = new(StringComparer.OrdinalIgnoreCase)
    {
        // Szkielet strony.
        [".html"] = "text/html; charset=utf-8",
        // Wygląd strony.
        [".css"] = "text/css; charset=utf-8",
        // Skrypty strony.
        [".js"] = "text/javascript; charset=utf-8",
        // Ikona strony.
        [".svg"] = "image/svg+xml; charset=utf-8"
    };

    /// <summary>
    /// Po co: zapisuje w dzienniku, kto co zmienił i komu odmówiono dostępu.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs stawia ten przystanek jako pierwszy, żeby widział ostateczny wynik (OWASP A09).</remarks>
    /// <param name="app">Aplikacja, do której dokładamy przystanek.</param>
    public static void UseAuditLog(this WebApplication app) => app.Use(async (context, next) =>
    {
        // Najpierw przepuszczamy żądanie dalej i czekamy na wynik.
        await next(context);

        // Kod odpowiedzi.
        var statusCode = context.Response.StatusCode;

        // Zwykłego oglądania (GET) nie zapisujemy, chyba że skończyło się błędem.
        if (!HttpMethods.IsGet(context.Request.Method) || statusCode >= StatusCodes.Status400BadRequest)
        {
            // Co zrobiono, z jakim skutkiem, kto i skąd. Datę dopisuje dziennik.
            // Dziwne znaki w adresie są zamienione na kody (Enter to %0A), więc nikt nie dopisze fałszywego wpisu (OWASP ASVS 16.4.1).
            app.Logger.LogInformation(
                "{Method} {Path}: kod {StatusCode}, konto {AccountId}, adres {Address}",
                context.Request.Method,
                context.Request.Path,
                statusCode,
                context.User.FindFirst("sub")?.Value ?? "brak",
                context.Connection.RemoteIpAddress);
        }
    });

    /// <summary>
    /// Po co: dołącza do każdej odpowiedzi nagłówki, które mówią przeglądarce, jak ma chronić użytkownika.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs stawia ten przystanek na początku, więc obejmuje on też odpowiedzi z błędami.</remarks>
    /// <param name="app">Aplikacja, do której dokładamy przystanek.</param>
    public static void UseSecurityHeaders(this WebApplication app) => app.Use((context, next) =>
    {
        // Nagłówki dopisujemy w ostatniej chwili przed wysłaniem. Dzięki temu obsługa błędów ich nie skasuje.
        context.Response.OnStarting(() =>
        {
            // Skrócona nazwa listy nagłówków.
            var headers = context.Response.Headers;

            // Skąd wolno pobierać skrypty, style i dane.
            headers.ContentSecurityPolicy = ContentSecurityPolicy;
            // Przeglądarka ma wierzyć w podany rodzaj pliku, a nie zgadywać.
            headers.XContentTypeOptions = "nosniff";
            // Inne strony nie dowiedzą się, z jakiego adresu ktoś przyszedł.
            headers["Referrer-Policy"] = "no-referrer";
            // Obca strona nie może sterować oknem naszej strony.
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
            // Obca strona nie może wczytać naszych plików u siebie.
            headers["Cross-Origin-Resource-Policy"] = "same-origin";
            // Odpowiedzi API przeglądarka ma od razu zapomnieć, a przy plikach strony ma zawsze sprawdzać, czy są aktualne.
            headers.CacheControl = context.Request.Path.StartsWithSegments(ApiPath) ? "no-store" : "no-cache";

            // Nie mamy na co czekać, więc od razu zgłaszamy koniec pracy.
            return Task.CompletedTask;
        });

        // Przepuszczamy żądanie dalej.
        return next(context);
    });

    /// <summary>
    /// Po co: wydaje pliki strony z folderu wwwroot.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: dzięki temu cała strona działa pod tym samym adresem co API (wymaganie 6.1).</remarks>
    /// <param name="app">Aplikacja, do której dokładamy przystanek.</param>
    public static void UseWebPage(this WebApplication app)
    {
        // Gdy ktoś wejdzie na sam adres, bez nazwy pliku, dostanie index.html.
        app.UseDefaultFiles();

        // Wydajemy pliki, ale tylko rodzajów z listy AllowedFiles.
        app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = new FileExtensionContentTypeProvider(AllowedFiles) });
    }
}
