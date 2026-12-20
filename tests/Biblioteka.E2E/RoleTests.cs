// Serwer, przeglądarka i wspólne czynności.
using Biblioteka.E2E.Tools;
// Sterowanie przeglądarką.
using Microsoft.Playwright;

// Szufladka na testy strony.
namespace Biblioteka.E2E;

/// <summary>
/// Po co: testy tego, co na stronie robią klient, bibliotekarz i admin (rozdział 3 wymagań).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
/// <param name="browser">Wspólna przeglądarka.</param>
public sealed class RoleTests(EdgeBrowser browser) : PageTest(browser)
{
    /// <summary>Nowe hasło używane w testach zmiany hasła.</summary>
    private const string NewPassword = "srebrny-rower-9";

    /// <summary>Kod dla przeglądarki. Liczy przyciski i krótkie napisy w tabelkach, które nie mieszczą się w jednej linijce.</summary>
    private const string CountBrokenLabels = """
        // Sprawdzamy po kolei każdy taki napis.
        [...document.querySelectorAll('td button, td span')].filter(label => {
            // Zaznaczamy jego tekst tak, jak robi się to myszką.
            const selection = document.createRange();
            selection.selectNodeContents(label);
            // Zaznaczenie ma osobny prostokąt dla każdej linijki. Więcej niż jeden oznacza połamany napis.
            return selection.getClientRects().length > 1;
        }).length
        """;

    /// <summary>Po co: klient zakłada konto, wypożycza książki aż do limitu i jedną oddaje.</summary>
    [Fact]
    public async Task ClientBorrowsUpToTheLimitAndReturns()
    {
        // Strona klienta.
        var page = await OpenAsync("klient");
        // Próbujemy założyć konto ze zbyt łatwym hasłem.
        await SubmitAsync(page, "Załóż konto", ("login", "ola"), ("password", "password"));
        // Strona pokazuje wyjaśnienie z serwera.
        await ExpectMessageAsync(page, "To hasło łatwo zgadnąć. Wymyśl dłuższe, na przykład z trzech przypadkowych słów.");

        // Dobre hasło. Login został w polu, więc nie trzeba go wpisywać drugi raz.
        await SubmitAsync(page, "Załóż konto", ("password", Password));
        // Tym razem się udaje.
        await ExpectMessageAsync(page, "Konto założone. Zalogowano.");

        // Tytuł z licznikiem książek.
        var title = page.Locator("#loans-title");
        // Przyciski do wypożyczania.
        var borrow = page.GetByRole(AriaRole.Button, new() { Name = "Wypożycz", Exact = true });

        // Trzy książki mieszczą się w limicie statusu bronze.
        for (var count = 1; count <= 3; count++)
        {
            // Klikamy pierwszy przycisk.
            await borrow.First.ClickAsync();
            // Czekamy, aż licznik się zmieni.
            await Assertions.Expect(title).ToHaveTextAsync($"Moje książki: {count} z 3");
        }

        // Prosimy o czwartą książkę.
        await borrow.First.ClickAsync();
        // Serwer jej nie wyda i mówi dlaczego.
        await ExpectMessageAsync(page, "Limit książek dla statusu bronze to 3. Oddaj jakąś książkę albo poproś o wyższy status.");

        // Klient oddaje jedną książkę bez pomocy bibliotekarza.
        await page.GetByRole(AriaRole.Button, new() { Name = "Oddaj", Exact = true }).First.ClickAsync();
        // Licznik się zmniejsza.
        await Assertions.Expect(title).ToHaveTextAsync("Moje książki: 2 z 3");
    }

    /// <summary>Po co: bibliotekarz widzi klientów z ich książkami, zmienia status i dodaje książkę, a złośliwy tytuł jest zwykłym tekstem.</summary>
    [Fact]
    public async Task LibrarianSeesClientsAndAddsBooks()
    {
        // Zalogowany klient.
        var client = await OpenAsNewClientAsync("ola");
        // Klient wypożycza pierwszą książkę z listy.
        await client.GetByRole(AriaRole.Button, new() { Name = "Wypożycz", Exact = true }).First.ClickAsync();

        // Zalogowany admin.
        var admin = await OpenAsAdminAsync();
        // Admin dodaje bibliotekarza. Ta rola jest w formularzu wybrana od początku.
        await SubmitAsync(admin, "Dodaj", ("login", "basia"), ("password", Password));
        // Konto powstało.
        await ExpectMessageAsync(admin, "Konto pracownika dodane.");

        // Strona bibliotekarza.
        var page = await OpenAsync("bibliotekarz");
        // Bibliotekarz loguje się.
        await SubmitAsync(page, "Zaloguj", ("login", "basia"), ("password", Password));
        // W rogu widzi swoją rolę.
        await Assertions.Expect(page.Locator(".badge")).ToHaveTextAsync("Bibliotekarz");

        // Widzi klienta i jego książkę.
        await Assertions.Expect(RowOf(page, "ola")).ToContainTextAsync("Akademia pana Kleksa");

        // Zmienia klientowi status.
        await page.GetByLabel("Status: ola").SelectOptionAsync("silver");
        // Klient widzi nowy status bez ponownego logowania.
        await Assertions.Expect(client.Locator(".badge")).ToHaveTextAsync("Status: silver");

        // Tytuł, w którym ktoś ukrył kod.
        const string Trick = "<img src=x onerror=alert(1)>";
        // Bibliotekarz dodaje taką książkę.
        await SubmitAsync(page, "Dodaj", ("title", Trick), ("author", "Haker"));

        // Strona pokazuje go jako zwykły napis.
        await Assertions.Expect(page.GetByRole(AriaRole.Cell, new() { Name = Trick })).ToBeVisibleAsync();
        // Kod się nie uruchomił, bo na stronie nie ma żadnego obrazka.
        await Assertions.Expect(page.Locator("img")).ToHaveCountAsync(0);
    }

    /// <summary>Po co: admin kasuje pracownika dopiero po drugim kliknięciu i ustawia innym nowe hasła.</summary>
    [Fact]
    public async Task AdminDeletesStaffAndSetsPasswords()
    {
        // Jakiś klient. Przyda się za chwilę.
        await OpenAsNewClientAsync("ola");
        // Zalogowany admin.
        var page = await OpenAsAdminAsync();
        // Wybieramy rolę nowego pracownika.
        await page.Locator("select[name=kind]").SelectOptionAsync("admin");
        // Dodajemy drugiego admina.
        await SubmitAsync(page, "Dodaj", ("login", "drugi"), ("password", Password));

        // Wiersz drugiego admina.
        var row = RowOf(page, "drugi");
        // Pierwsze kliknięcie tylko pyta.
        await row.GetByRole(AriaRole.Button, new() { Name = "Usuń" }).ClickAsync();
        // Drugie kasuje.
        await row.GetByRole(AriaRole.Button, new() { Name = "Na pewno usunąć?" }).ClickAsync();
        // Strona to potwierdza.
        await ExpectMessageAsync(page, "Konto drugi usunięte.");
        // Wiersz znika z tabelki.
        await Assertions.Expect(row).ToHaveCountAsync(0);

        // Klient jest w tabelce.
        await Assertions.Expect(RowOf(page, "ola")).ToHaveCountAsync(1);
        // Nie ma przy nim przycisku kasowania.
        await Assertions.Expect(RowOf(page, "ola").GetByRole(AriaRole.Button)).ToHaveCountAsync(0);

        // Admin wybiera klienta z listy.
        await page.Locator("select[name=id]").SelectOptionAsync("ola (klient)");
        // Ustawia mu nowe hasło.
        await SubmitAsync(page, "Ustaw hasło", ("password", NewPassword));
        // Strona przypomina, co to oznacza.
        await ExpectMessageAsync(page, "Hasło zmienione. Ten użytkownik musi zalogować się od nowa.");
    }

    /// <summary>Po co: po zmianie własnego hasła trzeba zalogować się nowym.</summary>
    [Fact]
    public async Task UserChangesOwnPassword()
    {
        // Zalogowany klient.
        var page = await OpenAsNewClientAsync("ola");
        // Klient zmienia hasło, podając stare i nowe.
        await SubmitAsync(page, "Zmień hasło", ("currentPassword", Password), ("password", NewPassword));
        // Strona go wylogowuje.
        await ExpectMessageAsync(page, "Hasło zmienione. Zaloguj się nowym hasłem.");

        // Klient wpisuje stare hasło.
        await SubmitAsync(page, "Zaloguj", ("login", "ola"), ("password", Password));
        // To hasło już nie działa.
        await ExpectMessageAsync(page, "Zły login lub hasło.");

        // Klient wpisuje nowe hasło. Login został w polu.
        await SubmitAsync(page, "Zaloguj", ("password", NewPassword));
        // To hasło działa.
        await ExpectMessageAsync(page, "Zalogowano.");
    }

    /// <summary>Po co: strona mieści się na ekranie telefonu, nie trzeba jej przesuwać w bok, a krótkie napisy nie są połamane.</summary>
    [Fact]
    public async Task PageFitsOnPhone()
    {
        // Zalogowany admin.
        var admin = await OpenAsAdminAsync();
        // Najdłuższy możliwy login zajmuje w tabelce najwięcej miejsca.
        var longLogin = new string('w', 30);
        // Dostaje go nowy bibliotekarz.
        await SubmitAsync(admin, "Dodaj", ("login", longLogin), ("password", Password));
        // Czekamy, aż pojawi się na liście.
        await Assertions.Expect(RowOf(admin, longLogin)).ToBeVisibleAsync();
        // Nazwa roli mieści się obok długiego loginu.
        await ExpectFitsOnPhoneAsync(admin);

        // Nowy klient.
        var client = await OpenAsNewClientAsync("ola");
        // Przyciski „Wypożycz” mieszczą się obok tytułów i autorów.
        await ExpectFitsOnPhoneAsync(client);

        // Admin odświeża listę.
        await admin.GetByRole(AriaRole.Button, new() { Name = "Odśwież teraz", Exact = true }).ClickAsync();
        // Pojawia się na niej klient z listą statusów.
        await Assertions.Expect(RowOf(admin, "ola")).ToBeVisibleAsync();
        // Ona też się mieści.
        await ExpectFitsOnPhoneAsync(admin);
    }

    /// <summary>
    /// Po co: zmniejsza okno do rozmiaru telefonu i sprawdza, czy wszystko się w nim mieści.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście powyżej, dla strony admina i dla strony klienta.</remarks>
    /// <param name="page">Otwarta strona.</param>
    /// <returns>Zadanie, które kończy się po sprawdzeniu.</returns>
    private static async Task ExpectFitsOnPhoneAsync(IPage page)
    {
        // Ekran o szerokości 390 punktów ma typowy telefon.
        await page.SetViewportSizeAsync(390, 844);

        // Treść nie jest szersza niż ekran.
        Assert.Equal(390, await page.EvaluateAsync<int>("document.documentElement.scrollWidth"));
        // Przyciski i nazwy ról nie są połamane w środku słowa.
        Assert.Equal(0, await page.EvaluateAsync<int>(CountBrokenLabels));
    }
}
