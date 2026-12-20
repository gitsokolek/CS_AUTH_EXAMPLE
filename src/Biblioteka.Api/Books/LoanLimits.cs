// Typ ClientStatus, czyli status klienta.
using Biblioteka.Api.Data;

// Szufladka na książki i wypożyczenia.
namespace Biblioteka.Api.Books;

/// <summary>
/// Po co: mówi, ile książek naraz może mieć klient z danym statusem (wymaganie 5.3).
/// </summary>
/// <remarks>Gdzie i w jakim celu: korzysta z niej <see cref="LoanEndpoints"/> przy wypożyczaniu i przy pokazywaniu limitu.</remarks>
public static class LoanLimits
{
    /// <summary>
    /// Po co: zamienia status na liczbę książek.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="LoanEndpoints"/>, podając status odczytany z JWT.</remarks>
    /// <param name="status">Status klienta.</param>
    /// <returns>Największa dozwolona liczba wypożyczonych książek.</returns>
    public static int For(ClientStatus status) => status switch
    {
        // Brązowy: 3 książki.
        ClientStatus.Bronze => 3,
        // Srebrny: 5 książek.
        ClientStatus.Silver => 5,
        // Złoty: 10 książek.
        ClientStatus.Gold => 10,
        // Platynowy: 15 książek.
        ClientStatus.Platinum => 15,
        // Nieznany status to błąd w programie. Lepiej go zgłosić, niż zgadywać limit.
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Nieznany status klienta.")
    };
}
