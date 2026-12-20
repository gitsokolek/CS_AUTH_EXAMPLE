// Klasa ValidationAttribute, czyli podstawa własnych zasad sprawdzania danych.
using System.ComponentModel.DataAnnotations;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: zasada „to hasło musi być trudne do zgadnięcia”.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: stoi nad polami z nowym hasłem w <see cref="NewAccount"/>, <see cref="NewPassword"/>
/// i <see cref="OwnPasswordChange"/>. ASP.NET Core sprawdza ją sam, zanim uruchomi nasz kod.
/// Zgodnie z OWASP ASVS 6.2 liczy się długość i to, czy hasło nie jest popularne.
/// Nie wymagamy wielkich liter ani znaków specjalnych, bo to tylko utrudnia życie ludziom.
/// </remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class StrongPasswordAttribute : ValidationAttribute
{
    /// <summary>Najkrótsze dozwolone hasło.</summary>
    public const int MinLength = 8;

    /// <summary>Najdłuższe dozwolone hasło. Granica chroni serwer przed liczeniem skrótu z całej książki.</summary>
    public const int MaxLength = 128;

    /// <summary>Ile pierwszych znaków oceniamy. Ocena bardzo długiego hasła mogłaby zająć serwer na kilka sekund (OWASP ASVS 15.2.2).</summary>
    private const int CheckedLength = 32;

    /// <summary>Najniższa przyjmowana ocena w skali od 0 do 4. Ocena 2 oznacza co najmniej milion prób zgadywania.</summary>
    private const int MinScore = 2;

    /// <summary>Słowa związane z tym programem. Złodziej spróbowałby ich na początku (OWASP ASVS 6.2.11).</summary>
    private static readonly string[] EasyWords =
    [
        // Nazwy ról i rzeczy z naszej biblioteki, po polsku i po angielsku.
        "biblioteka", "bibliotekarz", "klient", "admin", "administrator", "ksiazka", "ksiazki", "haslo",
        "library", "librarian", "client", "book", "books"
    ];

    /// <summary>
    /// Po co: ocenia jedno hasło.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją ASP.NET Core dla każdego pola oznaczonego tą zasadą.</remarks>
    /// <param name="value">Hasło do sprawdzenia.</param>
    /// <param name="validationContext">Informacje o tym, skąd pochodzi hasło.</param>
    /// <returns>Sukces albo opis problemu, który zobaczy użytkownik.</returns>
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Brak hasła traktujemy jak hasło puste.
        var password = value as string ?? "";

        // Najpierw długość.
        if (password.Length is < MinLength or > MaxLength)
        {
            // Mówimy dokładnie, jaka ma być długość.
            return new ValidationResult($"Hasło musi mieć od {MinLength} do {MaxLength} znaków.", [validationContext.MemberName!]);
        }

        // Przy zakładaniu konta znamy też login. Hasło nie może być do niego podobne.
        var login = (validationContext.ObjectInstance as NewAccount)?.Login ?? "";

        // Do oceny wystarczy początek hasła. Do skrótu i tak trafi całe.
        var beginning = password[..Math.Min(password.Length, CheckedLength)];

        // Biblioteka zxcvbn ocenia, jak szybko da się zgadnąć hasło. Zna 30 tysięcy najpopularniejszych haseł.
        var score = Zxcvbn.Core.EvaluatePassword(beginning, [.. EasyWords, login]).Score;

        // Zbyt łatwe hasło odrzucamy z wyjaśnieniem, a dobre przyjmujemy.
        return score < MinScore
            // Podpowiadamy, jak wymyślić lepsze.
            ? new ValidationResult("To hasło łatwo zgadnąć. Wymyśl dłuższe, na przykład z trzech przypadkowych słów.", [validationContext.MemberName!])
            // Wszystko w porządku.
            : ValidationResult.Success;
    }
}
