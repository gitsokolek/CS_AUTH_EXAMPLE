// Atrybut Required, czyli „to pole musi być wypełnione”.
using System.ComponentModel.DataAnnotations;

// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: login i hasło pierwszego admina odczytane z ustawień (sekcja FirstAdmin).
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: <see cref="DatabaseSetup"/> tworzy z nich pierwsze konto przy starcie programu.
/// Gdy brakuje tych ustawień, program nie wystartuje. To celowe: lepszy brak startu niż serwer ze znanym hasłem.
/// </remarks>
public class FirstAdminSettings
{
    /// <summary>Login pierwszego admina.</summary>
    [Required(ErrorMessage = "Ustaw FirstAdmin:Login, czyli login pierwszego admina.")]
    public string Login { get; init; } = "";

    /// <summary>Hasło pierwszego admina.</summary>
    [Required(ErrorMessage = "Ustaw FirstAdmin:Password, czyli hasło pierwszego admina.")]
    public string Password { get; init; } = "";
}
