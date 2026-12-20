# Plan modułu 03: konta (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Klasy i metody](contracts/code.md)

## Streszczenie (Summary)

`AccountService` robi wszystko, co dotyczy kont. Używają go adresy admina, adresy klientów, a także logowanie i zakładanie konta z modułu 02. Dzięki temu każda zasada jest zapisana w jednym miejscu.

## Pliki (Project Structure)

Folder `src/Biblioteka.Api/Accounts`, przestrzeń nazw `Biblioteka.Api.Accounts`.

| Plik | Co w nim jest |
|---|---|
| `AccountService.cs` | szukanie po haśle, dodawanie, kasowanie, hasła, statusy, a także wyliczenie `DeleteResult` |
| `AdminEndpoints.cs` | adresy `/api/admin/…` |
| `ClientEndpoints.cs` | adresy `/api/clients/…` |
| `AccountContracts.cs` | dane wchodzące i wychodzące |

## Jak to działa krok po kroku

**Dodawanie konta** (`CreateAsync`):

1. Policz skrót hasła. To trwa długo, więc robimy to przed zajęciem bazy.
2. Otwórz transakcję. Od tej chwili inni czekają.
3. Jeśli login jest zajęty, zwróć `null`.
4. Zapisz konto. Klient dostaje `Bronze`, a pracownik nie ma statusu.
5. Zatwierdź transakcję.

**Kasowanie konta** (`DeleteAsync`) w jednej transakcji:

1. Nie ma konta: `NotFound`. Konto klienta: `IsClient`. Jedyny admin: `IsLastAdmin`.
2. Zakończ wszystkie sesje konta. Dzięki temu jego JWT od razu przestaje działać.
3. Skasuj konto i zatwierdź transakcję.

`AdminEndpoints` zamienia wynik na odpowiedź: 204, 404 albo 409 z wyjaśnieniem.

**Ustawianie hasła** (`SetPasswordAsync`): policz skrót, zapisz go jednym poleceniem SQL, a potem zakończ wszystkie sesje konta. `ChangeOwnPasswordAsync` przedtem sprawdza stare hasło.

**Zmiana statusu** (`ChangeStatusAsync`): jedno polecenie SQL z warunkiem „to konto jest klientem”. Zero zmienionych wierszy oznacza, że takiego klienta nie ma.

**Lista klientów**: jedno zapytanie, które wybiera tylko numer, login, status i książki.

## Co rejestruje ten moduł

`Program.cs` rejestruje `AccountService` jako usługę „jedna na żądanie”, bo korzysta ona z `LibraryDb`.

## Zgodność z konstytucją (Constitution Check)

Zasada III: skrót hasła nigdy nie opuszcza serwera, bo odpowiedzi to osobne rekordy. Zasada VII: zmiana statusu celowo nie kończy sesji. Odstępstw nie ma.
