# Decyzje modułu 01: dane (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-101 SQLite w pamięci zamiast dostawcy „InMemory” z EF Core

- **Decyzja**: pakiet `Microsoft.EntityFrameworkCore.Sqlite` i adres z `Mode=Memory;Cache=Shared`.
- **Dlaczego**: dostawca „InMemory” nie jest bazą SQL. Nie pilnuje unikalności, nie zna transakcji i nie obsługuje poleceń `ExecuteUpdateAsync` i `ExecuteDeleteAsync`, na których opiera się jednorazowość refresh tokena.
- **Odrzucone**: SQLite w pliku (zostawałby na dysku), LocalDB (trzeba ją instalować).

## R-102 Jedno połączenie otwarte przez cały czas

- **Decyzja**: singleton `SqliteConnection` otwierany przy starcie.
- **Dlaczego**: baza w pamięci istnieje tak długo, jak długo jest otwarte choć jedno połączenie. Bez niego zniknęłaby między żądaniami.

## R-103 Tabele bez migracji

- **Decyzja**: `EnsureCreatedAsync` przy każdym starcie.
- **Dlaczego**: migracje służą do zmieniania istniejącej bazy. Nasza zawsze powstaje od nowa.

## R-104 Wielkość liter w loginie

- **Decyzja**: kolumna `Login` porównuje tekst sposobem `NOCASE`.
- **Dlaczego**: inaczej ktoś mógłby założyć konto „Admin” i udawać admina. Login ma tylko litery od a do z, cyfry i trzy znaki, a właśnie te litery `NOCASE` porównuje poprawnie.
- **Odrzucone**: zapisywanie loginu małymi literami (użytkownik zobaczyłby inny login, niż wpisał).

## R-105 Transakcje zamiast własnych blokad

- **Decyzja**: „sprawdź, a potem zapisz” zawsze w `BeginTransactionAsync`.
- **Dlaczego**: w SQLite taka transakcja od razu zajmuje bazę do zapisu (`BEGIN IMMEDIATE`). Drugie żądanie czeka, aż pierwsze skończy, więc nie zobaczy nieaktualnych danych. Nie trzeba pisać własnych blokad.
- **Odrzucone**: sam unikalny indeks (dla loginu by wystarczył, ale zgłaszałby błąd bazy zamiast zwykłej odpowiedzi, a limitu książek i ostatniego admina by nie upilnował).

## R-106 Moduł danych zna klasę haseł

- **Decyzja**: `DatabaseSetup` używa `PasswordService` z modułu 02.
- **Dlaczego**: pierwszy admin musi mieć prawdziwy skrót hasła. To jedyny taki wyjątek od kolejności modułów.
