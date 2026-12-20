// Wspólna przeglądarka.
using Biblioteka.E2E.Tools;
// Sterowanie przeglądarką.
using Microsoft.Playwright;

// Szufladka na testy strony.
namespace Biblioteka.E2E;

/// <summary>
/// Po co: testy dokumentacji HTML z folderu docs. Oglądają ją tak jak człowiek: prosto z dysku, bez serwera i bez internetu (wymagania 10.1 i 10.2).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test. Słów na stronach pilnują osobno testy zgodności.</remarks>
/// <param name="browser">Wspólna przeglądarka.</param>
public sealed class OfflineDocsTests(EdgeBrowser browser)
{
    /// <summary>Szerokość ekranu najmniejszego telefonu.</summary>
    private const int PhoneWidth = 320;

    /// <summary>Folder docs na dysku. Program z testami leży pięć folderów głębiej niż główny folder projektu.</summary>
    private static readonly Uri Docs = new(Path.GetFullPath("../../../../../docs/", AppContext.BaseDirectory));

    /// <summary>Po co: każdy kafelek otwiera stronę o tym samym tytule, a pasek na górze i stopka prowadzą z powrotem.</summary>
    [Fact]
    public async Task EveryTileOpensItsPage()
    {
        // Nowe okno.
        await using var window = await browser.OpenWindowAsync(Docs);
        // Odłączamy je od internetu.
        await window.SetOfflineAsync(true);
        // Otwieramy kartę.
        var page = await window.NewPageAsync();
        // Wchodzimy na stronę główną.
        await page.GotoAsync("index.html");

        // Kafelki.
        var tiles = page.Locator(".kafelek");
        // Ma ich być tyle, ile stron z treścią, czyli o jeden mniej niż wszystkich stron w folderze.
        var count = Directory.GetFiles(Docs.LocalPath, "*.html").Length - 1;
        // Wszystkie już widać.
        await Assertions.Expect(tiles).ToHaveCountAsync(count);

        // Sprawdzamy każdy kafelek z każdym sposobem powrotu: najpierw paskiem, a potem stopką.
        foreach (var (number, back) in from number in Enumerable.Range(0, count) from back in new[] { ".pasek a", ".stopka a" } select (number, back))
        {
            // Tytuł na kafelku.
            var title = await tiles.Nth(number).Locator("h2").InnerTextAsync();
            // Klikamy kafelek.
            await tiles.Nth(number).ClickAsync();
            // Otwarta strona ma ten sam tytuł.
            await Assertions.Expect(page.Locator("h1")).ToHaveTextAsync(title);

            // Wracamy.
            await page.Locator(back).ClickAsync();
            // Znowu widać wszystkie kafelki.
            await Assertions.Expect(tiles).ToHaveCountAsync(count);
        }
    }

    /// <summary>Po co: na najmniejszym telefonie żadnej strony nie trzeba przesuwać w bok.</summary>
    [Fact]
    public async Task DocsFitOnSmallPhone()
    {
        // Nowe okno.
        await using var window = await browser.OpenWindowAsync(Docs);
        // Odłączamy je od internetu.
        await window.SetOfflineAsync(true);
        // Otwieramy kartę.
        var page = await window.NewPageAsync();
        // Zmniejszamy ją do rozmiaru telefonu.
        await page.SetViewportSizeAsync(PhoneWidth, 640);

        // Szerokość każdej strony.
        var widths = new Dictionary<string, int>();
        // Oglądamy wszystkie strony z folderu, także te, które dojdą kiedyś.
        foreach (var file in Directory.GetFiles(Docs.LocalPath, "*.html").Select(path => Path.GetFileName(path)))
        {
            // Wchodzimy na stronę.
            await page.GotoAsync(file);
            // Mierzymy ją razem z tym, co wystaje poza ekran.
            widths[file] = await page.EvaluateAsync<int>("document.documentElement.scrollWidth");
        }

        // Jakieś strony były.
        Assert.NotEmpty(widths);
        // Żadna nie jest szersza niż ekran.
        Assert.DoesNotContain(widths, width => width.Value > PhoneWidth);
    }
}
