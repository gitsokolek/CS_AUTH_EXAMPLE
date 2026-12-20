// Lista, do której może pisać wiele zadań naraz.
using System.Collections.Concurrent;
// Dziennik zdarzeń.
using Microsoft.Extensions.Logging;

// Szufladka na narzędzia pomagające w testach.
namespace Biblioteka.Tests.Tools;

/// <summary>
/// Po co: dziennik, który zamiast do konsoli pisze do pamięci, żeby test mógł go przeczytać.
/// </summary>
/// <remarks>Gdzie i w jakim celu: <see cref="TestApp"/> wkłada go do programu, a testy dziennika sprawdzają, co w nim jest.</remarks>
public sealed class MemoryLog : ILoggerProvider, ILogger
{
    /// <summary>Zapisane zdarzenia.</summary>
    private readonly ConcurrentQueue<string> lines = new();

    /// <summary>Cały dziennik jako jeden tekst.</summary>
    public string Text => string.Join('\n', lines);

    /// <summary>Po co: zwraca dziennik dla wybranej części programu.</summary>
    /// <remarks>Gdzie i w jakim celu: woła ją platforma .NET. U nas wszystkie części piszą do tego samego dziennika.</remarks>
    /// <param name="categoryName">Nazwa części programu.</param>
    /// <returns>Ten sam obiekt.</returns>
    public ILogger CreateLogger(string categoryName) => this;

    /// <summary>Po co: zapisuje jedno zdarzenie.</summary>
    /// <remarks>Gdzie i w jakim celu: woła ją platforma .NET, gdy program coś zapisuje.</remarks>
    /// <typeparam name="TState">Rodzaj danych zdarzenia.</typeparam>
    /// <param name="logLevel">Ważność.</param>
    /// <param name="eventId">Numer rodzaju zdarzenia.</param>
    /// <param name="state">Dane zdarzenia.</param>
    /// <param name="exception">Błąd, jeśli jakiś był.</param>
    /// <param name="formatter">Funkcja, która składa z danych zdanie.</param>
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
        // Zapisujemy ważność, zdanie i ewentualny błąd.
        lines.Enqueue($"{logLevel}: {formatter(state, exception)} {exception}");

    /// <summary>Po co: mówi, czy zapisywać zdarzenia o tej ważności.</summary>
    /// <remarks>Gdzie i w jakim celu: woła ją platforma .NET. W teście chcemy widzieć wszystko.</remarks>
    /// <param name="logLevel">Ważność.</param>
    /// <returns>Zawsze prawda.</returns>
    public bool IsEnabled(LogLevel logLevel) => true;

    /// <summary>Po co: dopisuje do zdarzeń wspólny opis. Nam nie jest potrzebny.</summary>
    /// <remarks>Gdzie i w jakim celu: wymaga jej umowa ILogger.</remarks>
    /// <typeparam name="TState">Rodzaj opisu.</typeparam>
    /// <param name="state">Opis.</param>
    /// <returns>Null, czyli nic.</returns>
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    /// <summary>Po co: sprząta po dzienniku. Nie ma czego sprzątać.</summary>
    /// <remarks>Gdzie i w jakim celu: wymaga jej umowa ILoggerProvider.</remarks>
    public void Dispose()
    {
        // Zapiski zostają, bo test może chcieć je przeczytać także po wyłączeniu programu.
    }
}
