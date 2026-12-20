// Typ Role, czyli rola użytkownika.
using Biblioteka.Api.Data;
// Metoda ToApiName, która zamienia na przykład Role.Client na tekst „client”.
using Biblioteka.Api.Hosting;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: przechowuje refresh token w ciasteczku, do którego nie ma dostępu żaden skrypt na stronie.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: <see cref="AuthEndpoints"/> zapisuje ciasteczko przy logowaniu i odświeżaniu, a kasuje przy wylogowaniu.
/// Każda rola ma własne ciasteczko, więc w jednej przeglądarce można być naraz adminem, bibliotekarzem i klientem.
/// </remarks>
public static class RefreshCookie
{
    /// <summary>
    /// Po co: odczytuje refresh token z ciasteczka.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: odświeżanie i wylogowanie muszą wiedzieć, o którą sesję chodzi.</remarks>
    /// <param name="http">Żądanie, które przyszło z przeglądarki albo Postmana.</param>
    /// <param name="role">Rola, której ciasteczka szukamy.</param>
    /// <returns>Refresh token albo null, gdy ciasteczka nie ma.</returns>
    public static string? Read(HttpContext http, Role role) =>
        // Szukamy ciasteczka po nazwie.
        http.Request.Cookies[NameFor(role)];

    /// <summary>
    /// Po co: zapisuje refresh token w ciasteczku.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: po zalogowaniu i po każdym odświeżeniu przeglądarka musi dostać nowy kwit.</remarks>
    /// <param name="http">Odpowiedź, do której dołączamy ciasteczko.</param>
    /// <param name="role">Rola, dla której jest ciasteczko.</param>
    /// <param name="refreshToken">Treść ciasteczka.</param>
    /// <param name="expires">Kiedy przeglądarka ma wyrzucić ciasteczko.</param>
    public static void Write(HttpContext http, Role role, string refreshToken, DateTimeOffset expires) =>
        // Dołączamy ciasteczko do odpowiedzi.
        http.Response.Cookies.Append(NameFor(role), refreshToken, CreateOptions(expires));

    /// <summary>
    /// Po co: każe przeglądarce wyrzucić ciasteczko.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: przy wylogowaniu i wtedy, gdy refresh token okazał się nieważny.</remarks>
    /// <param name="http">Odpowiedź, w której wysyłamy polecenie.</param>
    /// <param name="role">Rola, której ciasteczko kasujemy.</param>
    public static void Delete(HttpContext http, Role role) =>
        // Przeglądarka skasuje ciasteczko tylko wtedy, gdy zgadzają się jego cechy, dlatego podajemy te same.
        http.Response.Cookies.Delete(NameFor(role), CreateOptions(expires: null));

    /// <summary>
    /// Po co: tworzy nazwę ciasteczka dla roli.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: pomocnik trzech metod powyżej.</remarks>
    /// <param name="role">Rola użytkownika.</param>
    /// <returns>Nazwa, na przykład __Host-refresh-client.</returns>
    private static string NameFor(Role role) =>
        // Początek __Host- to umowa z przeglądarką: przyjmie takie ciasteczko tylko od tego serwera i tylko bezpiecznie.
        $"__Host-refresh-{role.ToApiName()}";

    /// <summary>
    /// Po co: ustala cechy ciasteczka, które chronią refresh token.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: pomocnik zapisywania i kasowania ciasteczka (OWASP ASVS 3.3).</remarks>
    /// <param name="expires">Kiedy ciasteczko ma zniknąć albo null, gdy to nieważne.</param>
    /// <returns>Opis ciasteczka.</returns>
    private static CookieOptions CreateOptions(DateTimeOffset? expires) => new()
    {
        // Skrypty na stronie nie mogą odczytać ciasteczka, więc złośliwy skrypt go nie ukradnie.
        HttpOnly = true,
        // Ciasteczko podróżuje tylko szyfrowanym połączeniem https.
        Secure = true,
        // Przeglądarka nie dołączy ciasteczka do żądań wysyłanych z cudzych stron.
        SameSite = SameSiteMode.Strict,
        // Tego wymaga początek nazwy __Host-.
        Path = "/",
        // Data, po której przeglądarka wyrzuci ciasteczko.
        Expires = expires
    };
}
