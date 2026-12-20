// CultureInfo.InvariantCulture, czyli zapis liczb taki sam na każdym komputerze.
using System.Globalization;
// ClaimsPrincipal, czyli „użytkownik odczytany z JWT”.
using System.Security.Claims;
// Typ ClientStatus, czyli status klienta.
using Biblioteka.Api.Data;
// Standardowe nazwy napisów na bilecie: sub, sid i inne.
using Microsoft.IdentityModel.JsonWebTokens;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: odczytuje z JWT, kto właśnie korzysta z programu.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: używają jej adresy API, na przykład <see cref="Books.LoanEndpoints"/>. Serwer bierze numer konta
/// z podpisanego biletu, a nie z danych wpisanych przez użytkownika. Dzięki temu nikt nie poda się za kogoś innego (OWASP A01).
/// </remarks>
public static class CurrentUser
{
    /// <summary>Nazwa napisu z loginem.</summary>
    public const string NameClaim = "name";

    /// <summary>Nazwa napisu z rolą.</summary>
    public const string RoleClaim = "role";

    /// <summary>Nazwa napisu ze statusem klienta.</summary>
    public const string StatusClaim = "status";

    /// <summary>
    /// Po co: podaje numer konta zalogowanego użytkownika.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wypożyczanie, oddawanie i zmiana hasła muszą wiedzieć, czyje to konto.</remarks>
    /// <param name="user">Użytkownik odczytany z JWT.</param>
    /// <returns>Numer konta.</returns>
    public static int GetAccountId(this ClaimsPrincipal user) =>
        // Na bilecie numer jest tekstem, więc zamieniamy go na liczbę.
        int.Parse(user.Read(JwtRegisteredClaimNames.Sub), CultureInfo.InvariantCulture);

    /// <summary>
    /// Po co: podaje status klienta zapisany na bilecie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: <see cref="Books.LoanEndpoints"/> ustala z niego limit książek.</remarks>
    /// <param name="user">Użytkownik odczytany z JWT.</param>
    /// <returns>Status klienta.</returns>
    public static ClientStatus GetStatus(this ClaimsPrincipal user) =>
        // Tekst „gold” zamieniamy na wartość ClientStatus.Gold. Wielkość liter nie ma znaczenia.
        Enum.Parse<ClientStatus>(user.Read(StatusClaim), ignoreCase: true);

    /// <summary>
    /// Po co: podaje numer sesji zapisany na bilecie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: <see cref="TokensSetup"/> sprawdza, czy ta sesja nie została już zakończona.</remarks>
    /// <param name="user">Użytkownik odczytany z JWT.</param>
    /// <returns>Numer sesji.</returns>
    public static Guid GetSessionId(this ClaimsPrincipal user) =>
        // Tekst zamieniamy na typ Guid, czyli długi losowy numer.
        Guid.Parse(user.Read(JwtRegisteredClaimNames.Sid));

    /// <summary>
    /// Po co: odczytuje jeden napis z biletu.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: pomocnik trzech metod powyżej, żeby nie powtarzać tego samego kodu.</remarks>
    /// <param name="user">Użytkownik odczytany z JWT.</param>
    /// <param name="claim">Nazwa napisu.</param>
    /// <returns>Treść napisu.</returns>
    private static string Read(this ClaimsPrincipal user, string claim) =>
        // Nasz serwer wpisuje te napisy na każdy bilet. Gdyby któregoś brakło, zgłaszamy błąd zamiast zgadywać.
        user.FindFirst(claim)?.Value ?? throw new InvalidOperationException($"W JWT brakuje napisu {claim}.");
}
