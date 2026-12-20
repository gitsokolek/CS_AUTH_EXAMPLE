# Model danych modułu 06 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md) · [Funkcje i metody](contracts/code.md)

Strona niczego nie zapisuje na dysku: ani w `localStorage`, ani w zwykłych ciasteczkach. Wszystko poniżej znika po zamknięciu karty.

## Strony ról (`PAGES` w `app.js`)

| `role` | `address` | `title` | `heading` |
|---|---|---|---|
| `client` | `klient` | Klient | Logowanie klienta |
| `librarian` | `bibliotekarz` | Bibliotekarz | Logowanie bibliotekarza |
| `admin` | `admin` | Admin | Logowanie admina |

`role` to nazwa w API, `address` to wartość `?rola=` i polska nazwa roli w tabelach, `title` to nazwa na karcie przeglądarki i w rogu, a `heading` to nagłówek formularza. Gdy `?rola=` jest inna albo jej brak, obowiązuje pierwszy wiersz.

## Stan strony (obiekt z `createLibrary`)

| Pole | Na początku | Co w nim jest |
|---|---|---|
| `page` | wiersz z `PAGES` | która to strona |
| `tokenParts` | `[]` | trzy części JWT |
| `claims` | `null` | napisy z JWT. `null` znaczy „nikt nie jest zalogowany”. |
| `lifetime` | `0` | ile sekund dostał JWT |
| `secondsLeft` | `0` | ile sekund zostało |
| `expiresAt` | `0` | chwila końca ważności, w milisekundach |
| `autoRefresh` | `true` | czy odświeżać samemu |
| `renewing` | `false` | czy odświeżanie właśnie trwa |
| `loaded` | `false` | czy listy już przyszły z serwera |
| `message` | `''` | wiadomość na górze strony |
| `failed` | `false` | czy wiadomość mówi o błędzie |
| `events`, `eventNumber` | `[]`, `0` | dziennik i numer ostatniego zdarzenia |
| `books`, `loans`, `limit` | `[]`, `[]`, `0` | książki, moje wypożyczenia i limit |
| `clients`, `accounts` | `[]`, `[]` | klienci (bibliotekarz) i konta (admin) |
| `statuses` | `['bronze', 'silver', 'gold', 'platinum']` | wybór na liście statusów |
| `deletingId` | `null` | numer konta, które czeka na drugie kliknięcie „Usuń” |

JWT w całości trzyma prywatne pole `#token` w klasie `Session`. Zmienna `session` jest poza obiektem strony, żeby JWT nie trafił przypadkiem do HTML-a. Poza tym Alpine owija swoje dane pośrednikiem, przez którego prywatne pola by nie działały.

## Stałe

| Stała | Wartość | Po co |
|---|---|---|
| `TICK_MS` | 250 | co ile milisekund odliczać |
| `MAX_EVENTS` | 30 | ile zdarzeń pamięta dziennik |
| `TIMEOUT_MS` | 10 000 | ile milisekund czekać na serwer |
| `TIME_CLAIMS` | `iat`, `nbf`, `exp` | napisy, które trzeba pokazać jako godzinę |

## Objaśnienia napisów (`CLAIM_MEANINGS`)

Tabela na stronie pokazuje je w tej kolejności i pomija te, których w JWT nie ma:

| Napis | Objaśnienie |
|---|---|
| `sub` | numer konta |
| `name` | login |
| `role` | rola: od niej zależy, co wolno |
| `status` | status: od niego zależy limit książek |
| `iat` | kiedy bilet wydano |
| `nbf` | od kiedy działa |
| `exp` | do kiedy działa |
| `iss` | kto wydał bilet |
| `aud` | dla kogo jest bilet |
| `sid` | numer sesji, czyli jednego zalogowania |
| `jti` | numer tego jednego biletu |
