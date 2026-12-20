// CultureInfo.InvariantCulture, czyli zapis liczb taki sam na każdym komputerze.
using System.Globalization;
// Klasa Account, czyli konto użytkownika.
using Biblioteka.Api.Data;
// Metoda ToApiName, która zamienia na przykład Role.Client na tekst „client”.
using Biblioteka.Api.Hosting;
// IOptions, czyli gotowy sposób odczytywania ustawień.
using Microsoft.Extensions.Options;
// Gotowa klasa od Microsoftu, która składa i podpisuje JWT.
using Microsoft.IdentityModel.JsonWebTokens;
// Klucz i opis podpisu.
using Microsoft.IdentityModel.Tokens;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: drukarka biletów, czyli klasa, która wystawia JWT.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: <see cref="SessionService"/> prosi o nowy JWT przy logowaniu i przy każdym odświeżeniu.
/// JWT to bilet z napisami (kto, jaka rola, do kiedy ważny) i z podpisem. Napisy może przeczytać każdy,
/// ale bez tajnego klucza nikt nie podrobi podpisu, więc nikt nie zmieni napisów.
/// </remarks>
/// <param name="key">Tajny klucz do podpisywania. Zna go tylko ten serwer.</param>
/// <param name="settings">Ustawienia tokenów, na przykład czas ważności.</param>
/// <param name="clock">Zegar. W testach podstawiamy zegar, który można przesuwać.</param>
public class JwtIssuer(SymmetricSecurityKey key, IOptions<TokenSettings> settings, TimeProvider clock)
{
    /// <summary>Rodzaj tokena wpisany w nagłówku JWT. Oznacza „bilet wstępu do API” (standard RFC 9068).</summary>
    public const string TokenType = "at+jwt";

    /// <summary>
    /// Po co: wystawia nowy JWT dla podanego konta.
    /// </summary>
    /// <remarks>
    /// Gdzie i w jakim celu: woła ją <see cref="SessionService"/>. Rola i status są przepisywane z konta
    /// właśnie w tej chwili. Dlatego zmiana statusu przez admina jest widoczna dopiero w następnym bilecie.
    /// </remarks>
    /// <param name="account">Konto, dla którego wystawiamy bilet.</param>
    /// <param name="sessionId">Numer sesji, do której należy bilet.</param>
    /// <returns>Gotowy, podpisany JWT w postaci tekstu.</returns>
    public string Create(Account account, Guid sessionId)
    {
        // Która jest teraz godzina (w czasie uniwersalnym).
        var now = clock.GetUtcNow().UtcDateTime;

        // Napisy na bilecie. Fachowo nazywają się „claims”.
        var claims = new Dictionary<string, object>
        {
            // sub (subject): numer konta, czyli o kim jest ten bilet.
            [JwtRegisteredClaimNames.Sub] = account.Id.ToString(CultureInfo.InvariantCulture),
            // name: login, żeby strona mogła go wyświetlić.
            [CurrentUser.NameClaim] = account.Login,
            // role: admin, librarian albo client. Od tego zależy, które adresy API wpuszczą użytkownika.
            [CurrentUser.RoleClaim] = account.Role.ToApiName(),
            // sid (session id): numer sesji, potrzebny przy wylogowaniu.
            [JwtRegisteredClaimNames.Sid] = sessionId.ToString(),
            // jti (JWT id): losowy numer biletu. Dzięki niemu każdy bilet jest inny.
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
        };

        // Status ma tylko klient, więc tylko jemu go dopisujemy.
        if (account.Status is { } status)
        {
            // status: bronze, silver, gold albo platinum. Od tego zależy limit książek.
            claims[CurrentUser.StatusClaim] = status.ToApiName();
        }

        // Pełny przepis na bilet.
        var recipe = new SecurityTokenDescriptor
        {
            // Rodzaj tokena w nagłówku.
            TokenType = TokenType,
            // Kto wystawił bilet.
            Issuer = settings.Value.Issuer,
            // Dla kogo jest bilet.
            Audience = settings.Value.Audience,
            // Kiedy bilet powstał.
            IssuedAt = now,
            // Od kiedy działa, czyli od razu.
            NotBefore = now,
            // Do kiedy działa, czyli 15 sekund od teraz.
            Expires = now + settings.Value.AccessTokenLifetime,
            // Napisy przygotowane wyżej.
            Claims = claims,
            // Podpis metodą HMAC-SHA256 z użyciem tajnego klucza.
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        // Gotowa klasa składa trzy części biletu: nagłówek, napisy i podpis.
        return new JsonWebTokenHandler().CreateToken(recipe);
    }
}
