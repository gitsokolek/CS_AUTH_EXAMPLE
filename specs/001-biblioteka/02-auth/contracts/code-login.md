# Klasy i metody: logowanie i hasła

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu: wszystkie klasy, pola i metody tego modułu. Nazwy i sygnatury muszą zostać takie same, bo korzystają z nich inne moduły i testy. Reszta modułu: [tokeny](code-tokens.md).

## `AuthContracts.cs`

`public record Credentials(string Login, string Password)`

Login i hasło wpisane przy logowaniu. Przyjmują je trzy adresy logowania w `AuthEndpoints`. Siły hasła tu nie sprawdzamy, bo liczy się tylko to, czy jest prawdziwe.

`public record NewAccount(string Login, string Password)`

Dane nowego konta. Klient wysyła je przy zakładaniu konta, a admin przy dodawaniu pracownika. Celowo nie ma tu pola z rolą. Rolę wybiera serwer na podstawie adresu, więc nikt nie wpisze sobie „admin” (OWASP API3).

| Element | Po co |
|---|---|
| `public const int MaxLoginLength = 30` | Najdłuższy dozwolony login. Ta sama liczba stoi we wzorze powyżej. |

`public record NewPassword(string Password)`

Nowe hasło, które admin ustawia komuś innemu. Przyjmuje je adres zmiany hasła w `AdminEndpoints`.

`public record OwnPasswordChange(string CurrentPassword, string Password)`

Zmiana własnego hasła. Trzeba znać stare, żeby ktoś obcy przy odblokowanym komputerze nie przejął konta. Przyjmuje je adres zmiany własnego hasła w `AuthEndpoints` (OWASP ASVS 6.2.3).

`public record TokenResponse(string AccessToken, int ExpiresInSeconds)`

Odpowiedź po zalogowaniu i po odświeżeniu. Odsyła ją `AuthEndpoints`. Nie ma w niej refresh tokena, bo ten podróżuje tylko w ciasteczku niewidocznym dla skryptów (OWASP ASVS 3.3.4).

## `AuthEndpoints.cs`

`public static class AuthEndpoints`

Adresy API do logowania, odświeżania JWT, wylogowania, zakładania konta i zmiany własnego hasła. Program.cs woła `MapAuthEndpoints`, a z adresów korzystają strona (plik wwwroot/js/session.js) i Postman.

| Element | Po co |
|---|---|
| `public static void MapAuthEndpoints(this IEndpointRouteBuilder app)` | Wypisuje adresy i mówi, która metoda obsługuje który adres. |
| `private static async Task<IResult> LoginAsync(Role role, Credentials credentials, AccountService accounts, SessionService sessions, HttpContext http)` | Loguje użytkownika i wydaje mu tokeny. |
| `private static async Task<IResult> RefreshAsync(Role role, SessionService sessions, HttpContext http)` | Wymienia refresh token z ciasteczka na nowy JWT. |
| `private static async Task<IResult> LogoutAsync(Role role, SessionService sessions, HttpContext http)` | Kończy sesję. |
| `private static async Task<IResult> RegisterAsync(NewAccount request, AccountService accounts)` | Zakłada konto nowemu klientowi. |
| `private static async Task<IResult> ChangePasswordAsync(OwnPasswordChange request, ClaimsPrincipal user, AccountService accounts)` | Zmienia hasło zalogowanemu użytkownikowi. |
| `private static Ok<TokenResponse> Send(HttpContext http, Role role, IssuedTokens tokens)` | Odsyła komplet tokenów: JWT w treści, a refresh token w ciasteczku. |

## `PasswordService.cs`

`public class PasswordService(IPasswordHasher<Account> hasher)`

Zamienia hasła na skróty i sprawdza, czy wpisane hasło pasuje do skrótu. Używa jej `AccountService` oraz `DatabaseSetup`. Skrót liczy się celowo wolno (PBKDF2-HMAC-SHA512, 220 000 powtórzeń, tyle zaleca OWASP). Człowiek tego nie zauważy, a złodziejowi bazy zgadywanie haseł zajęłoby całe lata.

| Element | Po co |
|---|---|
| `private static readonly Account Nobody` | Konto na niby. Gotowe narzędzie wymaga jakiegoś konta, choć wcale z niego nie korzysta. |
| `private readonly string fakeHash = hasher.HashPassword(Nobody, Guid.NewGuid().ToString())` | Skrót losowego tekstu. Porównujemy z nim hasło, gdy ktoś poda login, którego nie ma. |
| `public string Hash(string password)` | Zamienia hasło na skrót, który wolno zapisać w bazie. |
| `public bool IsCorrect(Account? account, string password)` | Sprawdza, czy hasło pasuje do konta. |

## `SameOriginFilter.cs`

`public class SameOriginFilter(ICsrfProtection protection) : IEndpointFilter`

Wpuszcza tylko żądania wysłane z naszej strony albo z programu takiego jak Postman. Stoi przed odświeżaniem i wylogowaniem w `AuthEndpoints`. Tylko te adresy korzystają z ciasteczka, a przeglądarka dołącza ciasteczka sama. Bez filtra cudza strona mogłaby po cichu wysłać takie żądanie w imieniu użytkownika. Ten atak nazywa się CSRF (OWASP ASVS 3.5.1).

| Element | Po co |
|---|---|
| `public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)` | Decyduje, czy żądanie może iść dalej. |

## `StrongPasswordAttribute.cs`

`public sealed class StrongPasswordAttribute : ValidationAttribute`

Zasada „to hasło musi być trudne do zgadnięcia”. Stoi nad polami z nowym hasłem w `NewAccount`, `NewPassword` i `OwnPasswordChange`. ASP.NET Core sprawdza ją sam, zanim uruchomi nasz kod. Zgodnie z OWASP ASVS 6.2 liczy się długość i to, czy hasło nie jest popularne. Nie wymagamy wielkich liter ani znaków specjalnych, bo to tylko utrudnia życie ludziom.

| Element | Po co |
|---|---|
| `public const int MinLength = 8` | Najkrótsze dozwolone hasło. |
| `public const int MaxLength = 128` | Najdłuższe dozwolone hasło. Granica chroni serwer przed liczeniem skrótu z całej książki. |
| `private const int CheckedLength = 32` | Ile pierwszych znaków oceniamy. Ocena bardzo długiego hasła mogłaby zająć serwer na kilka sekund (OWASP ASVS 15.2.2). |
| `private const int MinScore = 2` | Najniższa przyjmowana ocena w skali od 0 do 4. Ocena 2 oznacza co najmniej milion prób zgadywania. |
| `private static readonly string[] EasyWords` | Słowa związane z tym programem. Złodziej spróbowałby ich na początku (OWASP ASVS 6.2.11). |
| `protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)` | Ocenia jedno hasło. |
