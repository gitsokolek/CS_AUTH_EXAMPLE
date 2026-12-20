// Klasy opisujące odczyt danych z bazy.
using System.Data.Common;
// Sposób na wtrącenie się w rozmowę programu z bazą.
using Microsoft.EntityFrameworkCore.Diagnostics;

// Szufladka na narzędzia pomagające w testach.
namespace Biblioteka.Tests.Tools;

/// <summary>
/// Po co: na życzenie spowalnia odczytywanie danych z bazy.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: w testach, w których wiele osób robi coś w tej samej chwili. Program najpierw sprawdza,
/// czy coś wolno, a potem to zapisuje. Między jednym a drugim ktoś inny mógłby się wcisnąć. Zwykle trwa to ułamek
/// milisekundy, więc błąd ujawniłby się raz na wiele prób. Z przerwą po każdym odczycie ujawni się za każdym razem.
/// </remarks>
public sealed class SlowReads : DbCommandInterceptor
{
    /// <summary>Przerwa po każdym odczycie. Na początku jest zerowa, więc baza działa normalnie.</summary>
    public TimeSpan Delay { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Po co: robi przerwę po odczytaniu danych.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: EF Core woła ją po każdym zapytaniu, zanim program dostanie wynik.</remarks>
    /// <param name="command">Zapytanie wysłane do bazy.</param>
    /// <param name="eventData">Dodatkowe informacje o zapytaniu.</param>
    /// <param name="result">Wynik zapytania.</param>
    /// <param name="cancellationToken">Sygnał, że nikt już nie czeka na wynik.</param>
    /// <returns>Ten sam wynik, tylko trochę później.</returns>
    public override async ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken cancellationToken = default)
    {
        // Dane są już odczytane, ale program jeszcze o tym nie wie.
        await Task.Delay(Delay, cancellationToken);

        // Teraz je oddajemy.
        return result;
    }
}
