# Klasy i metody: tokeny

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu: wszystkie klasy, pola i metody tego modułu. Nazwy i sygnatury muszą zostać takie same, bo korzystają z nich inne moduły i testy. Reszta modułu: [logowanie i hasła](code-login.md).

## `SessionService.cs`

`public record IssuedTokens(string AccessToken, int ExpiresInSeconds, string RefreshToken, DateTimeOffset SessionEndsAt)`

Komplet tokenów wydany przy logowaniu albo odświeżaniu. `SessionService` go tworzy, a `AuthEndpoints` odsyła użytkownikowi.

`public class SessionService(LibraryDb db, JwtIssuer jwt, EndedSessions endedSessions, IOptions<TokenSettings> settings, TimeProvider clock, ILogger<SessionService> logger)`

Pilnuje sesji i refresh tokenów. To najważniejsza klasa tego projektu. Używa jej `AuthEndpoints` (logowanie, odświeżanie, wylogowanie) oraz `AccountService` (zmiana hasła i kasowanie konta kończą sesje). Refresh token to kwit na nowy bilet. Każdy kwit działa tylko raz, a w zamian dostaje się nowy bilet i nowy kwit. Gdy ktoś pokaże zużyty kwit, znaczy to, że istnieje kopia, więc kończymy całą sesję (OWASP ASVS 10.4.5).

| Element | Po co |
|---|---|
| `private const int SecretBytes = 32` | Ile losowych bajtów ma tajna część refresh tokena. 32 bajty to 256 bitów, nie do zgadnięcia. |
| `public async Task<IssuedTokens?> StartAsync(Account account)` | Zaczyna nową sesję i wydaje pierwszy komplet tokenów. |
| `public async Task<IssuedTokens?> RefreshAsync(Role role, string? refreshToken)` | Wymienia refresh token na nowy JWT i nowy refresh token. |
| `public async Task EndAsync(string? refreshToken)` | Kończy jedną sesję, rozpoznaną po refresh tokenie. |
| `public async Task EndAllAsync(int accountId)` | Kończy wszystkie sesje jednego konta. |
| `private async Task EndAsync(Guid sessionId)` | Kończy sesję o podanym numerze. |
| `private IssuedTokens Issue(Account account, Session session, string refreshToken)` | Składa komplet tokenów w jedną paczkę. |
| `private static string CreateRefreshToken(Guid sessionId)` | Tworzy nowy, losowy refresh token. |
| `private static bool TryReadSessionId(string refreshToken, out Guid sessionId)` | Odczytuje numer sesji z początku refresh tokena. |
| `private static string Hash(string text)` | Liczy skrót, czyli „odcisk palca” tekstu. Z odcisku nie da się odtworzyć tekstu. |

## `JwtIssuer.cs`

`public class JwtIssuer(SymmetricSecurityKey key, IOptions<TokenSettings> settings, TimeProvider clock)`

Drukarka biletów, czyli klasa, która wystawia JWT. `SessionService` prosi o nowy JWT przy logowaniu i przy każdym odświeżeniu. JWT to bilet z napisami (kto, jaka rola, do kiedy ważny) i z podpisem. Napisy może przeczytać każdy, ale bez tajnego klucza nikt nie podrobi podpisu, więc nikt nie zmieni napisów.

| Element | Po co |
|---|---|
| `public const string TokenType = "at+jwt"` | Rodzaj tokena wpisany w nagłówku JWT. Oznacza „bilet wstępu do API” (standard RFC 9068). |
| `public string Create(Account account, Guid sessionId)` | Wystawia nowy JWT dla podanego konta. |

## `EndedSessions.cs`

`public class EndedSessions(IMemoryCache cache, IOptions<TokenSettings> settings)`

Krótka lista zakończonych sesji. Bez niej JWT działałby jeszcze do 15 sekund po wylogowaniu. `SessionService` dopisuje tu kończone sesje, a `TokensSetup` sprawdza listę przy każdym żądaniu. Wydanego biletu nie da się „oddrukować”, dlatego strażnik przy wejściu ma listę unieważnionych biletów (OWASP ASVS 7.4.1).

| Element | Po co |
|---|---|
| `public void Add(Guid sessionId)` | Dopisuje sesję do listy zakończonych. |
| `public bool Contains(Guid sessionId)` | Sprawdza, czy sesja jest na liście zakończonych. |

## `RefreshCookie.cs`

`public static class RefreshCookie`

Przechowuje refresh token w ciasteczku, do którego nie ma dostępu żaden skrypt na stronie. `AuthEndpoints` zapisuje ciasteczko przy logowaniu i odświeżaniu, a kasuje przy wylogowaniu. Każda rola ma własne ciasteczko, więc w jednej przeglądarce można być naraz adminem, bibliotekarzem i klientem.

| Element | Po co |
|---|---|
| `public static string? Read(HttpContext http, Role role)` | Odczytuje refresh token z ciasteczka. |
| `public static void Write(HttpContext http, Role role, string refreshToken, DateTimeOffset expires)` | Zapisuje refresh token w ciasteczku. |
| `public static void Delete(HttpContext http, Role role)` | Każe przeglądarce wyrzucić ciasteczko. |
| `private static string NameFor(Role role)` | Tworzy nazwę ciasteczka dla roli. |
| `private static CookieOptions CreateOptions(DateTimeOffset? expires)` | Ustala cechy ciasteczka, które chronią refresh token. |

## `CurrentUser.cs`

`public static class CurrentUser`

Odczytuje z JWT, kto właśnie korzysta z programu. Używają jej adresy API, na przykład `LoanEndpoints`. Serwer bierze numer konta z podpisanego biletu, a nie z danych wpisanych przez użytkownika. Dzięki temu nikt nie poda się za kogoś innego (OWASP A01).

| Element | Po co |
|---|---|
| `public const string NameClaim = "name"` | Nazwa napisu z loginem. |
| `public const string RoleClaim = "role"` | Nazwa napisu z rolą. |
| `public const string StatusClaim = "status"` | Nazwa napisu ze statusem klienta. |
| `public static int GetAccountId(this ClaimsPrincipal user)` | Podaje numer konta zalogowanego użytkownika. |
| `public static ClientStatus GetStatus(this ClaimsPrincipal user)` | Podaje status klienta zapisany na bilecie. |
| `public static Guid GetSessionId(this ClaimsPrincipal user)` | Podaje numer sesji zapisany na bilecie. |
| `private static string Read(this ClaimsPrincipal user, string claim)` | Odczytuje jeden napis z biletu. |

## `TokenSettings.cs`

`public class TokenSettings`

Ustawienia tokenów odczytane z pliku appsettings.json (sekcja Tokens). `JwtIssuer` i `SessionService` biorą stąd czasy ważności, a `TokensSetup` bierze stąd zasady sprawdzania JWT. Czasy zmienia się w pliku, bez ruszania kodu.

| Element | Po co |
|---|---|
| `public string Issuer { get; init; } = ""` | Kto wystawia JWT. Wpisujemy to do każdego biletu i sprawdzamy przy wejściu. |
| `public string Audience { get; init; } = ""` | Dla kogo jest JWT. Bilet do innego programu tutaj nie zadziała. |
| `public TimeSpan AccessTokenLifetime { get; init; }` | Jak długo działa JWT (wymaganie 4.3: 15 sekund). Nie pozwalamy na więcej niż 5 minut. |
| `public TimeSpan RefreshTokenLifetime { get; init; }` | Jak długo od zalogowania można odświeżać JWT bez podawania hasła. Najwyżej dobę. |

## `TokensSetup.cs`

`public static class TokensSetup`

Ustawia wszystko, co dotyczy haseł, JWT i uprawnień. Program.cs woła `AddTokens`, a pliki z adresami API wołają RequireRole.

| Element | Po co |
|---|---|
| `public const int PasswordHashIterations = 220_000` | Ile razy powtarzamy liczenie skrótu hasła. Tyle zaleca OWASP dla PBKDF2-HMAC-SHA512. |
| `private const int SigningKeyBytes = 32` | Długość tajnego klucza w bajtach. 32 bajty to 256 bitów, czyli tyle, ile wymaga HMAC-SHA256. |
| `public static void AddTokens(this WebApplicationBuilder builder)` | Dokłada do aplikacji hasła, tokeny i strażnika, który sprawdza JWT. |
| `public static TBuilder RequireRole<TBuilder>(this TBuilder endpoint, params Role[] roles)` | Wpuszcza pod dany adres tylko wybrane role. |
| `private static void ConfigureJwt(JwtBearerOptions options, IOptions<TokenSettings> settings, SymmetricSecurityKey key, TimeProvider clock, EndedSessions endedSessions)` | Opisuje, jaki JWT uznajemy za prawdziwy i ważny. |
| `private static bool IsWithin(DateTime? validFrom, DateTime? validTo, TimeProvider clock)` | Sprawdza, czy bilet jest ważny właśnie teraz. |
