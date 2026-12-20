// Zasady zapisywania nazw w formacie JSON.
using System.Text.Json;

// Szufladka na ustawienia serwera.
namespace Biblioteka.Api.Hosting;

/// <summary>
/// Po co: zamienia nazwy z C# na nazwy używane w API, na przykład Role.Client na „client”.
/// </summary>
/// <remarks>Gdzie i w jakim celu: nazwy w JWT, adresach, ciasteczkach i JSON-ie muszą być zapisane tak samo.</remarks>
public static class ApiNames
{
    /// <summary>
    /// Po co: podaje nazwę wartości pisaną od małej litery.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: używają jej <see cref="Auth.JwtIssuer"/>, <see cref="Auth.RefreshCookie"/> i adresy logowania.</remarks>
    /// <param name="value">Rola albo status.</param>
    /// <returns>Nazwa dla API.</returns>
    public static string ToApiName(this Enum value) =>
        // Ta sama zasada, według której ServerSetup zapisuje nazwy w JSON-ie.
        JsonNamingPolicy.CamelCase.ConvertName(value.ToString());
}
