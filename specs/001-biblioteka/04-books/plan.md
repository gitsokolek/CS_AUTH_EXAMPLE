# Plan modułu 04: książki i wypożyczenia (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Klasy i metody](contracts/code.md)

## Streszczenie (Summary)

Dwa małe zestawy adresów i jedna klasa z limitami. Numer klienta i jego status pochodzą z JWT, a lista wypożyczeń z bazy.

## Pliki (Project Structure)

Folder `src/Biblioteka.Api/Books`, przestrzeń nazw `Biblioteka.Api.Books`.

| Plik | Co w nim jest |
|---|---|
| `BookEndpoints.cs` | lista i dodawanie książek |
| `LoanEndpoints.cs` | moje książki, wypożyczanie, oddawanie |
| `LoanLimits.cs` | ile książek wolno mieć przy danym statusie |
| `BookContracts.cs` | dane wchodzące i wychodzące |

## Jak to działa krok po kroku

**Wypożyczanie** (`BorrowAsync`):

1. Z JWT odczytaj numer konta i status, a z `LoanLimits` limit.
2. Otwórz transakcję. Od tej chwili drugie żądanie czeka.
3. Nie ma książki: 404.
4. Pobierz numery książek, które klient już ma.
5. Ma tę książkę: 409. Ma ich tyle, ile wynosi limit, albo więcej: 409 z wyjaśnieniem.
6. Zapisz wypożyczenie i zatwierdź transakcję. Odpowiedz kodem 201.

**Oddawanie** (`ReturnAsync`): jedno polecenie SQL kasuje wypożyczenie o podanym numerze, ale tylko wtedy, gdy należy do konta z JWT. Zero skasowanych wierszy to 404.

**Moje książki** (`ListAsync`): wypożyczenia konta z JWT w kolejności wypożyczenia i limit policzony ze statusu z JWT.

**Dodawanie książki** (`AddAsync`): ASP.NET Core sprawdza długość pól, zanim metoda ruszy. Metoda obcina spacje z brzegów i zapisuje.

**Limit** (`LoanLimits.For`): zwykłe `switch`. Status spoza listy to błąd w programie, więc rzucamy wyjątek „Nieznany status klienta.”, zamiast zgadywać.

## Zgodność z konstytucją (Constitution Check)

Zasada II: bez osobnych usług, bo każdego kodu używa tylko jeden adres. Zasada III: numer konta nigdy nie pochodzi z danych użytkownika (OWASP API1). Zasada VII: limit z JWT, a nie z bazy. Odstępstw nie ma.
