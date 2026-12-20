// Szufladka na narzędzia pomagające w testach.
namespace Biblioteka.Tests.Tools;

/// <summary>
/// Po co: wspólny początek i koniec testów, które potrzebują działającego web service.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: dziedziczą po niej klasy z testami. Biblioteka xUnit tworzy nowy obiekt klasy dla każdego testu,
/// więc każdy test zaczyna z nowym programem i nową bazą, a na końcu wszystko po sobie sprząta.
/// </remarks>
public abstract class ApiTest : IAsyncDisposable
{
    /// <summary>Program uruchomiony specjalnie dla tego jednego testu.</summary>
    protected TestApp App { get; } = new();

    /// <summary>
    /// Po co: wyłącza program po teście.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: xUnit woła ją sam, gdy test się skończy.</remarks>
    /// <returns>Zadanie, które kończy się po wyłączeniu programu.</returns>
    public async ValueTask DisposeAsync()
    {
        // Wyłączamy program. Baza w pamięci znika razem z nim.
        await App.DisposeAsync();

        // Mówimy środowisku .NET, że nie ma już czego sprzątać.
        GC.SuppressFinalize(this);
    }
}
