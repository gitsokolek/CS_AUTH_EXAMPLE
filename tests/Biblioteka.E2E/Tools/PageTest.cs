// Sterowanie przeglądarką.
using Microsoft.Playwright;

// Szufladka na narzędzia pomagające w testach strony.
namespace Biblioteka.E2E.Tools;

/// <summary>
/// Po co: wspólny początek i koniec testów strony oraz czynności, które powtarzają się w wielu testach.
/// </summary>
/// <remarks>Gdzie i w jakim celu: dziedziczą po niej klasy z testami. Każdy test dostaje nowy serwer, nową bazę i nowe okno przeglądarki.</remarks>
/// <param name="browser">Wspólna przeglądarka.</param>
public abstract class PageTest(EdgeBrowser browser) : IAsyncLifetime
{
    /// <summary>Hasło używane w testach. Jest dość trudne, żeby serwer je przyjął.</summary>
    protected const string Password = "zielony-parasol-7";

    /// <summary>Ile milisekund najdłużej czekamy, aż strona pokaże to, czego szukamy.</summary>
    private const int PatienceMs = 15_000;

    /// <summary>Serwer uruchomiony dla tego jednego testu.</summary>
    private readonly Website website = new();

    /// <summary>Problemy, które zgłosiła przeglądarka, na przykład błąd w skrypcie.</summary>
    private readonly List<string> problems = [];

    /// <summary>Okno przeglądarki.</summary>
    private IBrowserContext window = null!;

    /// <summary>Adres strony.</summary>
    protected Uri Address { get; private set; } = null!;

    /// <summary>
    /// Po co: włącza serwer i otwiera okno.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: xUnit woła ją przed każdym testem.</remarks>
    /// <returns>Zadanie, które kończy się, gdy wszystko jest gotowe.</returns>
    public async ValueTask InitializeAsync()
    {
        // Najpierw serwer.
        Address = website.Start();

        // Potem okno przeglądarki.
        window = await browser.OpenWindowAsync(Address);

        // Ustalamy cierpliwość przy klikaniu.
        window.SetDefaultTimeout(PatienceMs);

        // Ustalamy cierpliwość przy czekaniu na napisy.
        Assertions.SetDefaultExpectTimeout(PatienceMs);
    }

    /// <summary>
    /// Po co: sprząta po teście i sprawdza, czy przeglądarka nie zgłosiła problemów.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: xUnit woła ją po każdym teście.</remarks>
    /// <returns>Zadanie, które kończy się po sprzątaniu.</returns>
    public async ValueTask DisposeAsync()
    {
        // Zamykamy okno.
        await window.DisposeAsync();

        // Wyłączamy serwer.
        await website.DisposeAsync();

        // Błąd w skrypcie albo plik zablokowany przez zasady bezpieczeństwa też oznacza nieudany test.
        Assert.Empty(problems);

        // Mówimy środowisku .NET, że nie ma już czego sprzątać.
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Po co: otwiera stronę wybranej roli w nowej karcie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: początek każdego testu. Karty w jednym oknie mają wspólne ciasteczka, jak u człowieka.</remarks>
    /// <param name="role">Nazwa z adresu: klient, bibliotekarz albo admin.</param>
    /// <returns>Karta z otwartą stroną.</returns>
    protected async Task<IPage> OpenAsync(string role)
    {
        // Nowa karta.
        var page = await window.NewPageAsync();

        // Zapisujemy błędy w skryptach.
        page.PageError += (_, error) => problems.Add(error);

        // Zapisujemy błędy z konsoli. Odmowy serwera (na przykład kod 401) są częścią tego demo, więc je pomijamy.
        page.Console += (_, message) =>
        {
            // Tylko prawdziwe błędy.
            if (message.Type == "error" && !message.Text.StartsWith("Failed to load resource", StringComparison.Ordinal))
            {
                // Treść błędu zobaczymy w wyniku testu.
                problems.Add(message.Text);
            }
        };

        // Otwieramy stronę.
        await page.GotoAsync($"/?rola={role}");

        // Pierwszy wpis w dzienniku znaczy, że strona zapytała już serwer o dawną sesję.
        await Assertions.Expect(page.Locator(".events li")).Not.ToHaveCountAsync(0);

        // Oddajemy gotową kartę.
        return page;
    }

    /// <summary>
    /// Po co: otwiera stronę klienta i zakłada mu konto, a strona sama go loguje.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy, w których potrzebny jest zalogowany klient.</remarks>
    /// <param name="login">Login nowego klienta.</param>
    /// <returns>Karta z zalogowanym klientem.</returns>
    protected async Task<IPage> OpenAsNewClientAsync(string login)
    {
        // Strona klienta.
        var page = await OpenAsync("klient");

        // Zakładamy konto.
        await SubmitAsync(page, "Załóż konto", ("login", login), ("password", Password));

        // Czekamy na potwierdzenie.
        await ExpectMessageAsync(page, "Konto założone. Zalogowano.");

        // Oddajemy kartę.
        return page;
    }

    /// <summary>
    /// Po co: otwiera stronę admina i loguje pierwszego admina.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy, w których potrzebny jest zalogowany admin.</remarks>
    /// <returns>Karta z zalogowanym adminem.</returns>
    protected async Task<IPage> OpenAsAdminAsync()
    {
        // Strona admina.
        var page = await OpenAsync("admin");

        // Login i hasło z pliku appsettings.Development.json.
        await SubmitAsync(page, "Zaloguj", ("login", "admin"), ("password", "admin"));

        // Czekamy na potwierdzenie.
        await ExpectMessageAsync(page, "Zalogowano.");

        // Oddajemy kartę.
        return page;
    }

    /// <summary>
    /// Po co: wypełnia formularz i wysyła go.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wszystkie formularze na stronie działają tak samo.</remarks>
    /// <param name="page">Karta.</param>
    /// <param name="button">Napis na przycisku. Po nim poznajemy formularz.</param>
    /// <param name="fields">Nazwy pól i wartości do wpisania.</param>
    /// <returns>Zadanie, które kończy się po kliknięciu.</returns>
    protected static async Task SubmitAsync(IPage page, string button, params (string Name, string Value)[] fields)
    {
        // Przycisk o podanym napisie.
        var submit = page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true });

        // Formularz, w którym jest ten przycisk.
        var form = page.Locator("form").Filter(new() { Has = submit });

        // Wpisujemy wartości po kolei.
        foreach (var (name, value) in fields)
        {
            // Jedno pole.
            await form.Locator($"input[name={name}]").FillAsync(value);
        }

        // Wysyłamy formularz.
        await form.GetByRole(AriaRole.Button).ClickAsync();
    }

    /// <summary>
    /// Po co: znajduje w tabelce wiersz wybranego konta.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy stron admina i bibliotekarza.</remarks>
    /// <param name="page">Karta.</param>
    /// <param name="login">Login, który ma być w jednej z komórek.</param>
    /// <returns>Wiersz tabelki.</returns>
    protected static ILocator RowOf(IPage page, string login) =>
        // Login musi zgadzać się dokładnie, bo na przykład „ola” jest też częścią słowa „rola”.
        page.GetByRole(AriaRole.Row).Filter(new() { Has = page.GetByRole(AriaRole.Cell, new() { Name = login, Exact = true }) });

    /// <summary>
    /// Po co: czeka, aż na górze strony pojawi się podana wiadomość.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: po każdej czynności strona mówi, jak poszło.</remarks>
    /// <param name="page">Karta.</param>
    /// <param name="text">Cała treść wiadomości.</param>
    /// <returns>Zadanie, które kończy się, gdy wiadomość jest widoczna.</returns>
    protected static Task ExpectMessageAsync(IPage page, string text) =>
        // Test nie przejdzie, gdy wiadomość będzie inna.
        Assertions.Expect(page.Locator("output.message")).ToHaveTextAsync(text);
}
