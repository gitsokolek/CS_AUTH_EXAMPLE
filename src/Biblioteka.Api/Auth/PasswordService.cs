// Klasa Account, czyli konto użytkownika.
using Biblioteka.Api.Data;
// Gotowa klasa od Microsoftu do bezpiecznego liczenia skrótów haseł.
using Microsoft.AspNetCore.Identity;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: zamienia hasła na skróty i sprawdza, czy wpisane hasło pasuje do skrótu.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: używa jej <see cref="Accounts.AccountService"/> oraz <see cref="DatabaseSetup"/>.
/// Skrót liczy się celowo wolno (PBKDF2-HMAC-SHA512, 220 000 powtórzeń, tyle zaleca OWASP).
/// Człowiek tego nie zauważy, a złodziejowi bazy zgadywanie haseł zajęłoby całe lata.
/// </remarks>
/// <param name="hasher">Gotowe narzędzie do liczenia skrótów. Ustawia je <see cref="TokensSetup"/>.</param>
public class PasswordService(IPasswordHasher<Account> hasher)
{
    /// <summary>Konto na niby. Gotowe narzędzie wymaga jakiegoś konta, choć wcale z niego nie korzysta.</summary>
    private static readonly Account Nobody = new() { Login = "", PasswordHash = "", Role = Role.Client };

    /// <summary>Skrót losowego tekstu. Porównujemy z nim hasło, gdy ktoś poda login, którego nie ma.</summary>
    private readonly string fakeHash = hasher.HashPassword(Nobody, Guid.NewGuid().ToString());

    /// <summary>
    /// Po co: zamienia hasło na skrót, który wolno zapisać w bazie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: przy zakładaniu konta, przy zmianie hasła i przy tworzeniu pierwszego admina.</remarks>
    /// <param name="password">Hasło wpisane przez człowieka.</param>
    /// <returns>Skrót hasła razem z losową „solą”, dzięki której dwa takie same hasła mają różne skróty.</returns>
    public string Hash(string password) => hasher.HashPassword(Nobody, password);

    /// <summary>
    /// Po co: sprawdza, czy hasło pasuje do konta.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: przy logowaniu i przy zmianie własnego hasła.</remarks>
    /// <param name="account">Konto znalezione w bazie albo null, gdy takiego loginu nie ma.</param>
    /// <param name="password">Hasło do sprawdzenia.</param>
    /// <returns>Prawda tylko wtedy, gdy konto istnieje i hasło się zgadza.</returns>
    public bool IsCorrect(Account? account, string password)
    {
        // Gdy konta nie ma, liczymy na niby. Odpowiedź trwa wtedy tyle samo, więc po czasie nie zgadniesz, jakie loginy istnieją.
        var hash = account?.PasswordHash ?? fakeHash;

        // Liczymy skrót wpisanego hasła i porównujemy go z zapisanym.
        var result = hasher.VerifyHashedPassword(Nobody, hash, password);

        // Wpuszczamy tylko prawdziwe konto z dobrym hasłem.
        return account is not null && result != PasswordVerificationResult.Failed;
    }
}
