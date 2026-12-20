// Serwer, przeglądarka i wspólne czynności.
using Biblioteka.E2E.Tools;
// Sterowanie przeglądarką.
using Microsoft.Playwright;

// Szufladka na testy strony.
namespace Biblioteka.E2E;

/// <summary>
/// Po co: testy tego, co strona robi z tokenami. To najważniejsza część demo (wymagania 4.4 i 4.5).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
/// <param name="browser">Wspólna przeglądarka.</param>
public sealed class TokenTests(EdgeBrowser browser) : PageTest(browser)
{
    /// <summary>Po co: gdy JWT straci ważność, strona sama zdobywa nowy, a użytkownik niczego nie musi robić.</summary>
    [Fact]
    public async Task JwtIsRefreshedByItself()
    {
        // Zalogowany klient.
        var page = await OpenAsNewClientAsync("ola");
        // Jego pierwszy JWT.
        var firstJwt = await page.Locator(".token").InnerTextAsync();

        // Niczego nie klikamy. Po chwili na stronie jest inny JWT.
        await Assertions.Expect(page.Locator(".token")).Not.ToHaveTextAsync(firstJwt);

        // Dziennik mówi, co się stało.
        await Assertions.Expect(page.Locator(".events")).ToContainTextAsync("Refresh token wymieniony na nowy JWT i nowy refresh token.");
        // Klient nadal jest zalogowany.
        await Assertions.Expect(page.Locator(".badge")).ToHaveTextAsync("Status: bronze");
    }

    /// <summary>Po co: gdy automatyczne odświeżanie jest wyłączone, strona odświeża JWT dopiero po odmowie serwera.</summary>
    [Fact]
    public async Task ExpiredJwtIsExchangedOnDemand()
    {
        // Zalogowany klient.
        var page = await OpenAsNewClientAsync("ola");
        // Klient wyłącza automatyczne odświeżanie.
        await page.GetByLabel("Odświeżaj sam").UncheckAsync();

        // Wpisy w dzienniku na stronie. Najnowszy jest pierwszy.
        var events = page.Locator(".events li span");
        // Czekamy, aż JWT straci ważność.
        await Assertions.Expect(events.First).ToHaveTextAsync("JWT stracił ważność.");

        // Klient wypożycza pierwszą książkę z listy.
        await page.GetByRole(AriaRole.Button, new() { Name = "Wypożycz", Exact = true }).First.ClickAsync();
        // Nie zauważa żadnego problemu.
        await ExpectMessageAsync(page, "Wypożyczono: Akademia pana Kleksa.");

        // Najnowsze zdarzenia są na górze, więc czytamy od góry aż do utraty ważności i odwracamy kolejność.
        var story = (await events.AllInnerTextsAsync()).TakeWhile(text => text != "JWT stracił ważność.").Reverse().Take(5);

        // Tak powinna wyglądać cała historia: odmowa, wymiana tokena i druga, udana próba.
        string[] expected =
        [
            "POST /api/loans → 401",
            "Serwer nie przyjął JWT. Proszę o nowy i spróbuję jeszcze raz.",
            "POST /api/auth/client/refresh → 200",
            "Refresh token wymieniony na nowy JWT i nowy refresh token.",
            "POST /api/loans → 201"
        ];

        // Dziennik na stronie mówi dokładnie to samo.
        Assert.Equal(expected, story);
    }

    /// <summary>Po co: po ponownym otwarciu strony nie trzeba podawać hasła, choć JWT nigdzie nie jest zapisany.</summary>
    [Fact]
    public async Task ReopenedPageReturnsToSession()
    {
        // Zalogowany klient.
        var page = await OpenAsNewClientAsync("ola");

        // Złośliwy skrypt szukałby tokenów w schowkach przeglądarki. Zaglądamy do wszystkich trzech.
        var visibleForScripts = await page.EvaluateAsync<string>("JSON.stringify([localStorage, sessionStorage, document.cookie])");
        // Nic w nich nie ma.
        Assert.Equal("[{},{},\"\"]", visibleForScripts);

        // Otwieramy stronę od nowa.
        await page.ReloadAsync();
        // Klient nadal jest zalogowany dzięki ciasteczku z refresh tokenem.
        await Assertions.Expect(page.Locator(".user strong")).ToHaveTextAsync("ola");
    }

    /// <summary>Po co: dwie karty mają wspólny refresh token, ale nie zużywają go sobie nawzajem.</summary>
    [Fact]
    public async Task TwoTabsShareOneSession()
    {
        // Klient loguje się w pierwszej karcie.
        var first = await OpenAsNewClientAsync("ola");
        // Otwiera drugą kartę.
        var second = await OpenAsync("klient");
        // Druga karta przejmuje sesję z pierwszej.
        await Assertions.Expect(second.Locator(".user strong")).ToHaveTextAsync("ola");

        // W obu kartach naraz prosimy o nowy JWT, wiele razy z rzędu.
        await Task.WhenAll(RefreshManyTimesAsync(first), RefreshManyTimesAsync(second));

        // Gdyby karty użyły tego samego refresh tokena, serwer uznałby to za kradzież i zakończył sesję.
        await Assertions.Expect(first.Locator(".user strong")).ToHaveTextAsync("ola");
        // W drugiej karcie klient też jest nadal zalogowany.
        await Assertions.Expect(second.Locator(".user strong")).ToHaveTextAsync("ola");
        // W dzienniku drugiej karty nie ma ani jednej nieudanej wymiany.
        Assert.DoesNotContain("Nie ma ważnego refresh tokena, więc trzeba podać hasło.", await second.Locator(".events").InnerTextAsync());
    }

    /// <summary>Po co: admin zmienia status, a klient widzi efekt bez ponownego logowania, w lewym górnym rogu (wymagania 4.5 i 6.2).</summary>
    [Fact]
    public async Task ClientSeesStatusChangedByAdmin()
    {
        // Pierwsza karta: klient.
        var client = await OpenAsNewClientAsync("ola");
        // Napis w rogu strony klienta.
        var badge = client.Locator(".badge");
        // Nowy klient ma status bronze.
        await Assertions.Expect(badge).ToHaveTextAsync("Status: bronze");
        // Druga karta w tym samym oknie: admin.
        var admin = await OpenAsAdminAsync();

        // Admin wybiera nowy status.
        await admin.GetByLabel("Status: ola").SelectOptionAsync("gold");
        // Strona admina mówi, czego się spodziewać.
        await ExpectMessageAsync(admin, "ola: nowy status to gold. Klient zobaczy go, gdy odświeży się jego JWT.");

        // Klient niczego nie klika. Nowy status przychodzi razem z nowym JWT.
        await Assertions.Expect(badge).ToHaveTextAsync("Status: gold");
        // Strona klienta mówi, co się zmieniło.
        await ExpectMessageAsync(client, "Nowy JWT przyniósł zmianę statusu: bronze → gold.");
        // Razem ze statusem zmienia się limit książek.
        await Assertions.Expect(client.Locator("#loans-title")).ToHaveTextAsync("Moje książki: 0 z 10");

        // Mierzymy, w którym miejscu ekranu jest napis.
        var box = await badge.BoundingBoxAsync();
        // Jest tuż przy lewej krawędzi.
        Assert.InRange(box!.X, 0, 40);
        // Jest tuż przy górnej krawędzi.
        Assert.InRange(box.Y, 0, 40);
    }

    /// <summary>Po co: po wylogowaniu na stronie nie zostają żadne dane, a ponowne otwarcie strony nie przywraca sesji.</summary>
    [Fact]
    public async Task LogoutClearsThePage()
    {
        // Zalogowany klient.
        var page = await OpenAsNewClientAsync("ola");
        // Klient się wylogowuje.
        await page.GetByRole(AriaRole.Button, new() { Name = "Wyloguj" }).ClickAsync();
        // Strona to potwierdza.
        await ExpectMessageAsync(page, "Wylogowano. Ani JWT, ani refresh token już nie działają.");

        // Zniknęły wszystkie tabelki i cały JWT.
        await Assertions.Expect(page.Locator("table, .token, .user")).ToHaveCountAsync(0);
        // W rogu nie ma już statusu.
        await Assertions.Expect(page.Locator(".badge")).ToHaveTextAsync("Nie zalogowano");

        // Otwieramy stronę od nowa.
        await page.ReloadAsync();
        // Nie ma czego odświeżyć.
        await Assertions.Expect(page.Locator(".events")).ToContainTextAsync("Nie ma ważnego refresh tokena, więc trzeba podać hasło.");
        // Trzeba podać hasło.
        await Assertions.Expect(page.Locator("h2", new() { HasText = "Logowanie klienta" })).ToBeVisibleAsync();
    }

    /// <summary>
    /// Po co: dwadzieścia razy prosi o nowy JWT.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: test z dwiema kartami. Klika skrypt, bo robi to szybciej niż udawana myszka.</remarks>
    /// <param name="page">Karta.</param>
    /// <returns>Zadanie, które kończy się po ostatnim kliknięciu.</returns>
    private static Task RefreshManyTimesAsync(IPage page) => page.EvaluateAsync(
        // Skrypt znajduje przycisk „Odśwież teraz” i klika go co 25 milisekund.
        """
        async () => {
            const button = [...document.querySelectorAll('button')].find(item => item.textContent === 'Odśwież teraz');
            for (let i = 0; i < 20; i++) {
                button.click();
                await new Promise(resolve => setTimeout(resolve, 25));
            }
        }
        """);
}
