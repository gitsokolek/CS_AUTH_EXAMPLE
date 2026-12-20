// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: jedno konto użytkownika. Każdy obiekt tej klasy to jeden wiersz tabeli Accounts w bazie.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: czyta je logowanie (<see cref="Auth.AuthEndpoints"/>), a zmienia admin
/// (<see cref="Accounts.AdminEndpoints"/>) i bibliotekarz (<see cref="Accounts.ClientEndpoints"/>).
/// </remarks>
public class Account
{
    /// <summary>Numer konta. Baza nadaje go sama: 1, 2, 3 i tak dalej.</summary>
    public int Id { get; set; }

    /// <summary>Nazwa, którą wpisuje się przy logowaniu. Dwa konta nie mogą mieć tej samej.</summary>
    public required string Login { get; set; }

    /// <summary>Skrót hasła. Samego hasła nie zapisujemy nigdzie, więc złodziej bazy go nie pozna.</summary>
    public required string PasswordHash { get; set; }

    /// <summary>Kim jest właściciel konta: adminem, bibliotekarzem czy klientem.</summary>
    public required Role Role { get; set; }

    /// <summary>Status klienta. Admin i bibliotekarz nic nie wypożyczają, więc mają tu pustą wartość (null).</summary>
    public ClientStatus? Status { get; set; }

    /// <summary>Książki, które klient ma teraz wypożyczone. Na początku lista jest pusta.</summary>
    public List<Loan> Loans { get; } = [];
}
