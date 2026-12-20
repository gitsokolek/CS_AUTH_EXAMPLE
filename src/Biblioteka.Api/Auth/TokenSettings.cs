// Atrybuty Required i Range, czyli proste zasady sprawdzania wartości.
using System.ComponentModel.DataAnnotations;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: ustawienia tokenów odczytane z pliku appsettings.json (sekcja Tokens).
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: <see cref="JwtIssuer"/> i <see cref="SessionService"/> biorą stąd czasy ważności,
/// a <see cref="TokensSetup"/> bierze stąd zasady sprawdzania JWT. Czasy zmienia się w pliku, bez ruszania kodu.
/// </remarks>
public class TokenSettings
{
    /// <summary>Kto wystawia JWT. Wpisujemy to do każdego biletu i sprawdzamy przy wejściu.</summary>
    [Required(ErrorMessage = "Ustaw Tokens:Issuer.")]
    public string Issuer { get; init; } = "";

    /// <summary>Dla kogo jest JWT. Bilet do innego programu tutaj nie zadziała.</summary>
    [Required(ErrorMessage = "Ustaw Tokens:Audience.")]
    public string Audience { get; init; } = "";

    /// <summary>Jak długo działa JWT (wymaganie 4.3: 15 sekund). Nie pozwalamy na więcej niż 5 minut.</summary>
    [Range(typeof(TimeSpan), "00:00:01", "00:05:00", ErrorMessage = "Tokens:AccessTokenLifetime musi trwać od 1 sekundy do 5 minut.")]
    public TimeSpan AccessTokenLifetime { get; init; }

    /// <summary>Jak długo od zalogowania można odświeżać JWT bez podawania hasła. Najwyżej dobę.</summary>
    [Range(typeof(TimeSpan), "00:00:01", "1.00:00:00", ErrorMessage = "Tokens:RefreshTokenLifetime musi trwać od 1 sekundy do 1 doby.")]
    public TimeSpan RefreshTokenLifetime { get; init; }
}
