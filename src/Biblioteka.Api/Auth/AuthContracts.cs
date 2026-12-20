// Atrybuty Required, StringLength i RegularExpression, czyli proste zasady sprawdzania danych.
using System.ComponentModel.DataAnnotations;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: login i hasło wpisane przy logowaniu.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: przyjmują je trzy adresy logowania w <see cref="AuthEndpoints"/>.
/// Siły hasła tu nie sprawdzamy, bo liczy się tylko to, czy jest prawdziwe.
/// </remarks>
/// <param name="Login">Login użytkownika.</param>
/// <param name="Password">Hasło użytkownika.</param>
public record Credentials(
    // Pole nie może być puste ani dłuższe niż najdłuższy możliwy login.
    [Required(ErrorMessage = "Podaj login.")]
    [StringLength(NewAccount.MaxLoginLength, ErrorMessage = "Login jest za długi.")]
    string Login,
    // Pole nie może być puste ani dłuższe niż najdłuższe możliwe hasło.
    [Required(ErrorMessage = "Podaj hasło.")]
    [StringLength(StrongPasswordAttribute.MaxLength, ErrorMessage = "Hasło jest za długie.")]
    string Password);

/// <summary>
/// Po co: dane nowego konta.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: klient wysyła je przy zakładaniu konta, a admin przy dodawaniu pracownika.
/// Celowo nie ma tu pola z rolą. Rolę wybiera serwer na podstawie adresu, więc nikt nie wpisze sobie „admin” (OWASP API3).
/// </remarks>
/// <param name="Login">Login nowego konta.</param>
/// <param name="Password">Hasło nowego konta.</param>
public record NewAccount(
    // Tylko proste znaki, żeby nikt nie udawał kogoś innego podobnie wyglądającą literą z obcego alfabetu.
    [Required(ErrorMessage = "Podaj login.")]
    [RegularExpression("^[A-Za-z0-9._-]{3,30}$", ErrorMessage = "Login musi mieć od 3 do 30 znaków: litery od a do z, cyfry, kropka, myślnik lub podkreślenie.")]
    string Login,
    // Hasło musi być trudne do zgadnięcia.
    [StrongPassword]
    string Password)
{
    /// <summary>Najdłuższy dozwolony login. Ta sama liczba stoi we wzorze powyżej.</summary>
    public const int MaxLoginLength = 30;
}

/// <summary>
/// Po co: nowe hasło, które admin ustawia komuś innemu.
/// </summary>
/// <remarks>Gdzie i w jakim celu: przyjmuje je adres zmiany hasła w <see cref="Accounts.AdminEndpoints"/>.</remarks>
/// <param name="Password">Nowe hasło.</param>
public record NewPassword(
    // Hasło musi być trudne do zgadnięcia.
    [StrongPassword]
    string Password);

/// <summary>
/// Po co: zmiana własnego hasła. Trzeba znać stare, żeby ktoś obcy przy odblokowanym komputerze nie przejął konta.
/// </summary>
/// <remarks>Gdzie i w jakim celu: przyjmuje je adres zmiany własnego hasła w <see cref="AuthEndpoints"/> (OWASP ASVS 6.2.3).</remarks>
/// <param name="CurrentPassword">Dotychczasowe hasło.</param>
/// <param name="Password">Nowe hasło.</param>
public record OwnPasswordChange(
    // Stare hasło musi być podane i nie może być dłuższe niż najdłuższe możliwe hasło.
    [Required(ErrorMessage = "Podaj dotychczasowe hasło.")]
    [StringLength(StrongPasswordAttribute.MaxLength, ErrorMessage = "Hasło jest za długie.")]
    string CurrentPassword,
    // Nowe hasło musi być trudne do zgadnięcia.
    [StrongPassword]
    string Password);

/// <summary>
/// Po co: odpowiedź po zalogowaniu i po odświeżeniu.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: odsyła ją <see cref="AuthEndpoints"/>. Nie ma w niej refresh tokena,
/// bo ten podróżuje tylko w ciasteczku niewidocznym dla skryptów (OWASP ASVS 3.3.4).
/// </remarks>
/// <param name="AccessToken">JWT, który trzeba dołączać do następnych żądań.</param>
/// <param name="ExpiresInSeconds">Za ile sekund JWT straci ważność.</param>
public record TokenResponse(string AccessToken, int ExpiresInSeconds);
