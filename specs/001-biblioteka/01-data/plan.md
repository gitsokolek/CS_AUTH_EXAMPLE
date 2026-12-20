# Plan modułu 01: dane (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Klasy i metody](contracts/code.md)

## Streszczenie (Summary)

EF Core opisuje tabele klasami C#. Baza to SQLite w pamięci ze wspólnym dostępem. Jedno otwarte połączenie utrzymuje ją przy życiu.

## Pliki (Project Structure)

Folder `src/Biblioteka.Api/Data`, przestrzeń nazw `Biblioteka.Api.Data`.

| Plik | Co w nim jest |
|---|---|
| `Role.cs` | wyliczenie ról |
| `ClientStatus.cs` | wyliczenie statusów klienta |
| `Account.cs` | tabela kont |
| `Session.cs` | tabela sesji |
| `Book.cs` | tabela książek |
| `Loan.cs` | tabela wypożyczeń |
| `LibraryDb.cs` | drzwi do bazy i zasady unikalności |
| `FirstAdminSettings.cs` | ustawienia pierwszego admina |
| `StartingBooks.cs` | lista 20 książek |
| `DatabaseSetup.cs` | podłączenie bazy i wypełnienie jej na start |

## Jak to działa

**`AddDatabase`** (woła ją `Program.cs` przed zbudowaniem aplikacji):

1. Składa adres bazy: `Data Source=biblioteka-{losowy Guid};Mode=Memory;Cache=Shared`.
2. Rejestruje jedno połączenie `SqliteConnection` na cały program (singleton).
3. Rejestruje `LibraryDb` z tym samym adresem, osobny egzemplarz dla każdego żądania.
4. Wiąże klasę `FirstAdminSettings` z sekcją `FirstAdmin`, sprawdza ją (`ValidateDataAnnotations`) i robi to już przy starcie (`ValidateOnStart`).

**`FillDatabaseAsync`** (woła ją `Program.cs` tuż przed uruchomieniem serwera):

1. Otwiera połączenie z punktu 2 i nigdy go nie zamyka. Baza w pamięci znika, gdy zamknie się ostatnie połączenie.
2. Tworzy zakres usług i bierze z niego `LibraryDb`, `PasswordService` i ustawienia pierwszego admina.
3. Tworzy tabele przez `EnsureCreatedAsync`.
4. Dodaje 20 książek i konto admina ze skrótem hasła. Zapisuje wszystko jednym `SaveChangesAsync`.

**`OnModelCreating`** w `LibraryDb` dopisuje trzy zasady: porównywanie loginów bez względu na wielkość liter (`NOCASE`), unikalny login i unikalną parę „konto i książka” w wypożyczeniach. Resztę EF Core odgaduje z nazw pól.

## Zasady

- Przed sprawdzeniem i zapisem, które muszą iść razem, otwórz transakcję przez `BeginTransactionAsync`. W SQLite zajmuje ona bazę od razu, więc drugie żądanie czeka.
- Terminu ważności sesji nie porównuj w zapytaniu SQL, tylko w C#. EF Core nie umie przetłumaczyć dla SQLite porównania pól typu `DateTimeOffset`.
- Do czytania na zewnątrz wybieraj tylko potrzebne pola (`Select`), a nie całe konto.

## Zgodność z konstytucją (Constitution Check)

Zasady II i III: bez instalowania, bez własnego SQL-a, bez haseł w bazie. Odstępstw nie ma.
