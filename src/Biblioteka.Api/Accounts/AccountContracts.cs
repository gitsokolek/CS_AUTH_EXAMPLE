// Atrybut Required, czyli „to pole musi być wypełnione”.
using System.ComponentModel.DataAnnotations;
// Opis książki wysyłany do przeglądarki.
using Biblioteka.Api.Books;
// Konta, role i statusy.
using Biblioteka.Api.Data;

// Szufladka na zarządzanie kontami.
namespace Biblioteka.Api.Accounts;

/// <summary>
/// Po co: opis konta, który wolno pokazać na zewnątrz.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: odsyłają go <see cref="AdminEndpoints"/> i zakładanie konta w <see cref="Auth.AuthEndpoints"/>.
/// Nie wysyłamy całej klasy <see cref="Account"/>, bo jest w niej skrót hasła (OWASP ASVS 15.3.1).
/// </remarks>
/// <param name="Id">Numer konta.</param>
/// <param name="Login">Login.</param>
/// <param name="Role">Rola: admin, librarian albo client.</param>
/// <param name="Status">Status klienta albo null, gdy to nie klient.</param>
public record AccountResponse(int Id, string Login, Role Role, ClientStatus? Status)
{
    /// <summary>
    /// Po co: przepisuje z konta tylko te dane, które wolno pokazać.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: przy odsyłaniu nowo utworzonego konta.</remarks>
    /// <param name="account">Konto z bazy.</param>
    /// <returns>Bezpieczny opis konta.</returns>
    public static AccountResponse From(Account account) => new(account.Id, account.Login, account.Role, account.Status);
}

/// <summary>
/// Po co: opis klienta dla bibliotekarza, razem z wypożyczonymi książkami.
/// </summary>
/// <remarks>Gdzie i w jakim celu: odsyła go lista klientów w <see cref="ClientEndpoints"/> (wymaganie 3.10).</remarks>
/// <param name="Id">Numer konta klienta.</param>
/// <param name="Login">Login klienta.</param>
/// <param name="Status">Status klienta.</param>
/// <param name="Books">Książki, które klient ma teraz wypożyczone.</param>
public record ClientResponse(int Id, string Login, ClientStatus Status, List<BookResponse> Books);

/// <summary>
/// Po co: nowy status dla klienta.
/// </summary>
/// <remarks>Gdzie i w jakim celu: wysyła go admin albo bibliotekarz, a przyjmuje <see cref="ClientEndpoints"/>.</remarks>
/// <param name="Status">Nowy status: bronze, silver, gold albo platinum.</param>
public record StatusChange(
    // Znak zapytania pozwala zauważyć, że ktoś w ogóle nie podał statusu.
    [Required(ErrorMessage = "Podaj status: bronze, silver, gold albo platinum.")]
    ClientStatus? Status);
