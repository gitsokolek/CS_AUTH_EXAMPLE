// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: mówi, kim jest właściciel konta. Od roli zależy, co wolno mu robić.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: konto (<see cref="Account"/>) pamięta swoją rolę, JWT ma ją wypisaną w środku,
/// a każdy adres API sprawdza, czy rola pasuje. Z nazw ról powstają też trzy adresy logowania.
/// </remarks>
public enum Role
{
    /// <summary>Szef biblioteki. Zarządza kontami i hasłami.</summary>
    Admin,

    /// <summary>Pracownik biblioteki. Widzi klientów i dodaje książki.</summary>
    Librarian,

    /// <summary>Zwykły użytkownik. Wypożycza i oddaje książki.</summary>
    Client
}
