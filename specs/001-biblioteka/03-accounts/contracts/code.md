# Klasy i metody: Accounts

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu: wszystkie klasy, pola i metody tego modułu. Nazwy i sygnatury muszą zostać takie same, bo korzystają z nich inne moduły i testy.

## `AccountContracts.cs`

`public record AccountResponse(int Id, string Login, Role Role, ClientStatus? Status)`

Opis konta, który wolno pokazać na zewnątrz. Odsyłają go `AdminEndpoints` i zakładanie konta w `AuthEndpoints`. Nie wysyłamy całej klasy `Account`, bo jest w niej skrót hasła (OWASP ASVS 15.3.1).

| Element | Po co |
|---|---|
| `public static AccountResponse From(Account account)` | Przepisuje z konta tylko te dane, które wolno pokazać. |

`public record ClientResponse(int Id, string Login, ClientStatus Status, List<BookResponse> Books)`

Opis klienta dla bibliotekarza, razem z wypożyczonymi książkami. Odsyła go lista klientów w `ClientEndpoints` (wymaganie 3.10).

`public record StatusChange(ClientStatus? Status)`

Nowy status dla klienta. Wysyła go admin albo bibliotekarz, a przyjmuje `ClientEndpoints`.

## `AccountService.cs`

`public enum DeleteResult`

Mówi, jak skończyła się próba skasowania konta. Zwraca to `DeleteAsync`, a `AdminEndpoints` zamienia na odpowiedź.

| Element | Po co |
|---|---|
| `Deleted` | Konto skasowano. |
| `NotFound` | Nie ma konta o takim numerze. |
| `IsClient` | To konto klienta, a takich admin nie kasuje. |
| `IsLastAdmin` | To ostatni admin. Bez niego nikt nie mógłby zarządzać kontami. |

`public class AccountService(LibraryDb db, PasswordService passwords, SessionService sessions, ILogger<AccountService> logger)`

Zakłada, sprawdza, zmienia i kasuje konta. Używają jej `AuthEndpoints` (logowanie, zakładanie konta, własne hasło) i `AdminEndpoints` (praca admina). Zasady dotyczące kont są dzięki temu w jednym miejscu.

| Element | Po co |
|---|---|
| `public const string LoginTaken = "Ten login jest już zajęty. Wybierz inny."` | Wiadomość dla kogoś, kto wybrał zajęty login. |
| `public async Task<Account?> FindByPasswordAsync(Role role, string login, string password)` | Znajduje konto, gdy zgadzają się login, hasło i rola. |
| `public async Task<Account?> CreateAsync(NewAccount request, Role role)` | Zakłada nowe konto. |
| `public async Task<bool> ChangeOwnPasswordAsync(int accountId, string currentPassword, string newPassword)` | Zmienia hasło właścicielowi konta, jeśli zna stare. |
| `public async Task<bool> SetPasswordAsync(int accountId, string newPassword)` | Ustawia kontu nowe hasło i wylogowuje je ze wszystkich urządzeń. |
| `public async Task<bool> ChangeStatusAsync(int accountId, ClientStatus status)` | Zmienia status klienta. |
| `public async Task<DeleteResult> DeleteAsync(int accountId)` | Kasuje konto admina albo bibliotekarza. |

## `AdminEndpoints.cs`

`public static class AdminEndpoints`

Adresy API tylko dla admina: lista kont, dodawanie, kasowanie i zmiana haseł. Program.cs woła `MapAdminEndpoints`, a z adresów korzystają panel admina na stronie i Postman.

| Element | Po co |
|---|---|
| `public static void MapAdminEndpoints(this IEndpointRouteBuilder app)` | Wypisuje adresy admina i mówi, która metoda obsługuje który adres. |
| `private static Task<List<AccountResponse>> ListAsync(LibraryDb db)` | Podaje listę wszystkich kont. |
| `private static async Task<IResult> CreateAsync(NewAccount request, Role role, AccountService accounts)` | Dodaje konto pracownika. |
| `private static async Task<IResult> DeleteAsync(int id, AccountService accounts)` | Kasuje konto admina albo bibliotekarza. |
| `private static async Task<IResult> SetPasswordAsync(int id, NewPassword request, ClaimsPrincipal user, AccountService accounts)` | Ustawia innemu użytkownikowi nowe hasło. |

## `ClientEndpoints.cs`

`public static class ClientEndpoints`

Adresy API do pracy z klientami biblioteki: lista klientów i zmiana statusu. Program.cs woła `MapClientEndpoints`, a z adresów korzystają panele bibliotekarza i admina oraz Postman.

| Element | Po co |
|---|---|
| `public static void MapClientEndpoints(this IEndpointRouteBuilder app)` | Wypisuje adresy i mówi, kto może pod nie wejść. |
| `private static Task<List<ClientResponse>> ListAsync(LibraryDb db)` | Podaje listę klientów i ich wypożyczonych książek. |
| `private static async Task<IResult> ChangeStatusAsync(int id, StatusChange change, AccountService accounts)` | Zmienia status klienta. |
