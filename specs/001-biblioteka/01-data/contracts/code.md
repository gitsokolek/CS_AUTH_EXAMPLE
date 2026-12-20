# Klasy i metody: Data

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu: wszystkie klasy, pola i metody tego modułu. Nazwy i sygnatury muszą zostać takie same, bo korzystają z nich inne moduły i testy.

## `Account.cs`

`public class Account`

Jedno konto użytkownika. Każdy obiekt tej klasy to jeden wiersz tabeli Accounts w bazie. Czyta je logowanie (`AuthEndpoints`), a zmienia admin (`AdminEndpoints`) i bibliotekarz (`ClientEndpoints`).

| Element | Po co |
|---|---|
| `public int Id { get; set; }` | Numer konta. Baza nadaje go sama: 1, 2, 3 i tak dalej. |
| `public required string Login { get; set; }` | Nazwa, którą wpisuje się przy logowaniu. Dwa konta nie mogą mieć tej samej. |
| `public required string PasswordHash { get; set; }` | Skrót hasła. Samego hasła nie zapisujemy nigdzie, więc złodziej bazy go nie pozna. |
| `public required Role Role { get; set; }` | Kim jest właściciel konta: adminem, bibliotekarzem czy klientem. |
| `public ClientStatus? Status { get; set; }` | Status klienta. Admin i bibliotekarz nic nie wypożyczają, więc mają tu pustą wartość (null). |
| `public List<Loan> Loans { get; } = []` | Książki, które klient ma teraz wypożyczone. Na początku lista jest pusta. |

## `Book.cs`

`public class Book`

Jedna książka z kolekcji. To jeden wiersz tabeli Books. Listę książek pokazuje i uzupełnia `BookEndpoints`, a wypożycza je `LoanEndpoints`. Nie liczymy egzemplarzy (wymaganie 5.2).

| Element | Po co |
|---|---|
| `public int Id { get; set; }` | Numer książki nadawany przez bazę. |
| `public required string Title { get; set; }` | Tytuł książki. |
| `public required string Author { get; set; }` | Autor książki. |

## `ClientStatus.cs`

`public enum ClientStatus`

Status klienta. Im lepszy status, tym więcej książek można mieć wypożyczonych naraz. Zapisany przy koncie klienta (`Status`) i wypisany w JWT. Liczbę książek dla każdego statusu podaje `LoanLimits`.

| Element | Po co |
|---|---|
| `Bronze` | Brązowy. Dostaje go każdy nowy klient. |
| `Silver` | Srebrny. |
| `Gold` | Złoty. |
| `Platinum` | Platynowy, najlepszy. |

## `DatabaseSetup.cs`

`public static class DatabaseSetup`

Przygotowuje bazę danych. Baza mieszka w pamięci komputera, więc niczego nie trzeba instalować. Obie metody woła Program.cs przy starcie. Po wyłączeniu programu baza znika, a przy następnym uruchomieniu powstaje od nowa.

| Element | Po co |
|---|---|
| `public static void AddDatabase(this WebApplicationBuilder builder)` | Mówi programowi, jak łączyć się z bazą. |
| `public static async Task FillDatabaseAsync(this WebApplication app)` | Tworzy tabele i wkłada do nich pierwszego admina oraz 20 książek. |

## `FirstAdminSettings.cs`

`public class FirstAdminSettings`

Login i hasło pierwszego admina odczytane z ustawień (sekcja FirstAdmin). `DatabaseSetup` tworzy z nich pierwsze konto przy starcie programu. Gdy brakuje tych ustawień, program nie wystartuje. To celowe: lepszy brak startu niż serwer ze znanym hasłem.

| Element | Po co |
|---|---|
| `public string Login { get; init; } = ""` | Login pierwszego admina. |
| `public string Password { get; init; } = ""` | Hasło pierwszego admina. |

## `LibraryDb.cs`

`public class LibraryDb(DbContextOptions<LibraryDb> options) : DbContext(options)`

Drzwi do bazy danych. Przez ten obiekt reszta programu czyta i zapisuje tabele. ASP.NET Core tworzy nowy obiekt dla każdego żądania i podaje go metodom, które mają parametr typu LibraryDb. EF Core sam wstawia wartości do zapytań jako parametry, więc nikt nie przemyci własnego kodu SQL (OWASP A05, wstrzykiwanie).

| Element | Po co |
|---|---|
| `public DbSet<Account> Accounts => Set<Account>()` | Tabela kont. |
| `public DbSet<Session> Sessions => Set<Session>()` | Tabela trwających sesji, czyli ważnych refresh tokenów. |
| `public DbSet<Book> Books => Set<Book>()` | Tabela książek. |
| `public DbSet<Loan> Loans => Set<Loan>()` | Tabela wypożyczeń. |
| `protected override void OnModelCreating(ModelBuilder modelBuilder)` | Dopisuje zasady, których nie widać w samych klasach. |

## `Loan.cs`

`public class Loan`

Jedno wypożyczenie, czyli informacja „ten klient ma teraz tę książkę”. To jeden wiersz tabeli Loans. `LoanEndpoints` dodaje wiersz przy wypożyczeniu i kasuje przy oddaniu, a `ClientEndpoints` pokazuje te wiersze bibliotekarzowi.

| Element | Po co |
|---|---|
| `public int Id { get; set; }` | Numer wypożyczenia nadawany przez bazę. |
| `public int AccountId { get; set; }` | Numer konta klienta, który wypożyczył książkę. |
| `public int BookId { get; set; }` | Numer wypożyczonej książki. |
| `public Book Book { get; set; }` | Sama książka. EF Core wypełnia to pole, gdy go o to poprosimy. |

## `Role.cs`

`public enum Role`

Mówi, kim jest właściciel konta. Od roli zależy, co wolno mu robić. Konto (`Account`) pamięta swoją rolę, JWT ma ją wypisaną w środku, a każdy adres API sprawdza, czy rola pasuje. Z nazw ról powstają też trzy adresy logowania.

| Element | Po co |
|---|---|
| `Admin` | Szef biblioteki. Zarządza kontami i hasłami. |
| `Librarian` | Pracownik biblioteki. Widzi klientów i dodaje książki. |
| `Client` | Zwykły użytkownik. Wypożycza i oddaje książki. |

## `Session.cs`

`public class Session`

Jedna „wizyta” użytkownika, od zalogowania do wylogowania. To jeden wiersz tabeli Sessions. `SessionService` zakłada sesję przy logowaniu, sprawdza ją przy każdym odświeżaniu JWT i kasuje przy wylogowaniu. Skasowanie wiersza sprawia, że refresh token przestaje działać.

| Element | Po co |
|---|---|
| `public Guid Id { get; set; }` | Numer sesji. Jest długi i losowy, więc nikt go nie zgadnie. |
| `public int AccountId { get; set; }` | Numer konta, do którego należy sesja. |
| `public Account Account { get; set; }` | Samo konto. EF Core wypełnia to pole, gdy go o to poprosimy. |
| `public required string RefreshTokenHash { get; set; }` | Skrót refresh tokena, który teraz jest ważny. Po każdym odświeżeniu wpisujemy tu nowy. |
| `public required DateTimeOffset ExpiresAt { get; set; }` | Do kiedy sesja jest ważna. Potem trzeba zalogować się hasłem. |

## `StartingBooks.cs`

`public static class StartingBooks`

20 książek, które są w bibliotece od samego początku (wymaganie 5.1). `DatabaseSetup` wkłada je do pustej bazy przy starcie programu.

| Element | Po co |
|---|---|
| `public static List<Book> Create()` | Tworzy świeżą listę książek. |
