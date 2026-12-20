// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: jedna „wizyta” użytkownika, od zalogowania do wylogowania. To jeden wiersz tabeli Sessions.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: <see cref="Auth.SessionService"/> zakłada sesję przy logowaniu, sprawdza ją przy każdym
/// odświeżaniu JWT i kasuje przy wylogowaniu. Skasowanie wiersza sprawia, że refresh token przestaje działać.
/// </remarks>
public class Session
{
    /// <summary>Numer sesji. Jest długi i losowy, więc nikt go nie zgadnie.</summary>
    public Guid Id { get; set; }

    /// <summary>Numer konta, do którego należy sesja.</summary>
    public int AccountId { get; set; }

    /// <summary>Samo konto. EF Core wypełnia to pole, gdy go o to poprosimy.</summary>
    public Account Account { get; set; } = null!;

    /// <summary>Skrót refresh tokena, który teraz jest ważny. Po każdym odświeżeniu wpisujemy tu nowy.</summary>
    public required string RefreshTokenHash { get; set; }

    /// <summary>Do kiedy sesja jest ważna. Potem trzeba zalogować się hasłem.</summary>
    public required DateTimeOffset ExpiresAt { get; set; }
}
