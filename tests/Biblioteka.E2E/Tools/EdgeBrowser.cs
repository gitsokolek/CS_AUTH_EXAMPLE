// Klasa, którą rejestrujemy kilka linijek niżej.
using Biblioteka.E2E.Tools;
// Sterowanie przeglądarką.
using Microsoft.Playwright;
// Typ ParallelMode, czyli wybór: testy naraz czy po kolei.
using Xunit.Sdk;
// Atrybut, w którym zapisuje się ten wybór.
using Xunit.v3;

// Jedna przeglądarka wystarczy na wszystkie testy. Jej uruchamianie trwa najdłużej.
[assembly: AssemblyFixture(typeof(EdgeBrowser))]

// Testy strony działają po kolei, a nie naraz. Dzięki temu nie zabierają sobie czasu, a niektóre z nich mierzą sekundy.
[assembly: Parallelization(Mode = ParallelMode.None)]

// Szufladka na narzędzia pomagające w testach strony.
namespace Biblioteka.E2E.Tools;

/// <summary>
/// Po co: uruchamia przeglądarkę Microsoft Edge, niewidoczną na ekranie.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: xUnit tworzy jeden egzemplarz na początku i podaje go wszystkim klasom z testami.
/// Edge jest na każdym nowym Windowsie, więc nie trzeba pobierać osobnej przeglądarki.
/// </remarks>
public sealed class EdgeBrowser : IAsyncLifetime
{
    /// <summary>Program, który steruje przeglądarką.</summary>
    private IPlaywright playwright = null!;

    /// <summary>Uruchomiona przeglądarka.</summary>
    private IBrowser browser = null!;

    /// <summary>
    /// Po co: włącza przeglądarkę.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: xUnit woła ją raz, przed pierwszym testem.</remarks>
    /// <returns>Zadanie, które kończy się po uruchomieniu.</returns>
    public async ValueTask InitializeAsync()
    {
        // Włączamy program sterujący.
        playwright = await Playwright.CreateAsync();

        // Napis msedge wybiera przeglądarkę Edge zainstalowaną w systemie.
        browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge" });
    }

    /// <summary>
    /// Po co: otwiera nowe, puste okno z własnymi ciasteczkami.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: każdy test ma swoje okno, więc nie widzi cudzych sesji.</remarks>
    /// <param name="address">Adres strony. Potem wystarczy podawać same końcówki.</param>
    /// <returns>Okno, w którym można otwierać karty.</returns>
    public Task<IBrowserContext> OpenWindowAsync(Uri address) =>
        // Język polski wpływa na przykład na zapis godziny.
        browser.NewContextAsync(new() { BaseURL = address.ToString(), Locale = "pl-PL" });

    /// <summary>
    /// Po co: wyłącza przeglądarkę.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: xUnit woła ją raz, po ostatnim teście.</remarks>
    /// <returns>Zadanie, które kończy się po wyłączeniu.</returns>
    public async ValueTask DisposeAsync()
    {
        // Najpierw przeglądarka.
        await browser.DisposeAsync();

        // Potem program, który nią sterował.
        playwright.Dispose();
    }
}
