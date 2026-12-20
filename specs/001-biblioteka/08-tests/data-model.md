# Model danych modułu 08 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

## Dane, od których zaczyna test

| Co | Wartość |
|---|---|
| zegar szybkich testów | 1 stycznia 2030, godzina 12:00 czasu uniwersalnego |
| hasło kont zakładanych w testach | `zielony-parasol-7` |
| pierwszy admin | login `admin`, hasło `admin`, z pliku `appsettings.Development.json` |
| książki | 20 książek, które są w bibliotece na start |

Loginy wybiera test. Każdy test ma własną bazę, więc te same loginy w różnych testach sobie nie przeszkadzają.

## Co testy zamieniają w programie

Wszystko poza tą tabelą to prawdziwy kod i prawdziwe ustawienia.

| Co | Naprawdę | Szybkie testy | Testy strony |
|---|---|---|---|
| zegar | zegar komputera | `FakeTimeProvider`, który przesuwa test | zegar komputera |
| ważność JWT | 15 s | 15 s | 3 s, żeby krócej czekać |
| liczba powtórzeń przy skrócie hasła | 220 000 | 1000, żeby było szybciej | 220 000 |
| limit prób logowania | 10 albo 30 na minutę | 100 000 | 100 000 |
| dziennik | konsola | pamięć (`MemoryLog`) | wyłączony |
| połączenie | HTTPS na porcie 7443 | w pamięci, z adresem `https://localhost` | `http://localhost` na wolnym porcie |
| odczyty z bazy | bez przerw | z przerwą `Reads.Delay`, na początku zerową | bez przerw |

Prawdziwą liczbę powtórzeń i prawdziwy limit prób sprawdzają osobne testy: `PasswordHashFollowsOwaspAdvice` i `TooManyAttemptsAreStopped`.

## Zapis w dokumentach, który czytają testy

Testy zgodności rozpoznają dane w dokumentach po zapisie. Kto zmienia dokument, musi go zachować.

| Co | Gdzie | Zapis |
|---|---|---|
| wymaganie użytkownika | [requirements.md](../../requirements.md) | kotwica `<a id="p4-3"></a>` przed punktem 4.3 |
| jego wiersz | [traceability.md](../../traceability.md) | pierwsza kolumna to odnośnik do tej kotwicy, w drugiej jest odnośnik do opisu, trzecia mówi, jak sprawdzić, a wiersze są w kolejności wymagań |
| wymaganie szczegółowe | `spec.md` modułu | lista z pogrubionym numerem: `- **FR-203**: treść` |
| jego wiersz | [traceability.md](../traceability.md) całej aplikacji | pierwsza kolumna to ten numer |
| plik projektu | `plan.md` modułu | nazwa w odwróconych apostrofach |
| klasa, metoda, funkcja | pliki `contracts/code….md` | dokładna sygnatura w odwróconych apostrofach, bez zasad zapisanych przy polach |
| test | pliki `contracts/tests-….md` | pierwsza kolumna tabeli to nazwa metody |
| adres API | [contracts/README.md](../contracts/README.md) | metoda, adres i kto może wejść |
| reguła CSS | [styles.md](../06-web-page/contracts/styles.md) | selektor i właściwości, w kolejności z pliku |
| ustawienie | [configuration.md](../05-hosting/contracts/configuration.md) | nazwa, wartość dla każdego trybu i wartość dla Development |
| pakiet | [plan całości](../plan.md#pakiety-i-ich-wersje) | nazwa i wersja |
| książka na start | [model danych 01](../01-data/data-model.md) | numer, tytuł i autor |
| wiadomość dla użytkownika | dowolny dokument | dokładnie ten sam tekst |
| żądanie Postmana | [07-postman](../07-postman/spec.md), folder `contracts` | nazwa jako nagłówek, a pod nim opis, adres i testy |
| skill | [contracts/skills.md](../09-skills/contracts/skills.md) | nagłówek pliku skilla przepisany słowo w słowo |
| strona z folderu `docs` | [contracts/pages.md](../10-docs/contracts/pages.md) | wiersz z plikiem, tytułem, podtytułem i dokumentem, a pod nagłówkami szkielet i strona główna w blokach `html` |
| treść takiej strony | [requirements.md](../../requirements.md) i pliki z [tabeli stron](../10-docs/contracts/pages.md#strony) | wszystko pod poziomą kreską, każdy akapit w jednej linijce |
| jej wygląd | [contracts/styles.md](../10-docs/contracts/styles.md) | nagłówek z nazwą pliku, a pod nim blok `css` |
| numer linii w kodzie | [contracts/opis-plikow.md](../10-docs/contracts/opis-plikow.md#numery-linii) | plik, numer i początek linii |
