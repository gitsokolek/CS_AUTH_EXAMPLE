# Model danych: cała aplikacja (Data Model)

↑ [Specyfikacja](spec.md) · [Mapa dokumentów](../README.md)

Ten dokument pokazuje, jakie dane są w programie i gdzie mieszkają. Dokładny opis pól jest w modułach.

## Gdzie co mieszka

| Dane | Gdzie | Jak długo | Dokładny opis |
|---|---|---|---|
| konto, sesja, książka, wypożyczenie | baza SQLite w pamięci | do wyłączenia programu | [01-data](01-data/data-model.md) |
| lista zakończonych sesji | pamięć programu | tyle, ile żyje JWT | [02-auth](02-auth/data-model.md) |
| tajny klucz do podpisywania JWT | pamięć programu | do wyłączenia programu | [02-auth](02-auth/data-model.md) |
| JWT | pamięć strony albo zmienna w Postmanie | 15 sekund | [02-auth](02-auth/data-model.md) |
| refresh token | ciasteczko przeglądarki, a w bazie tylko jego skrót | do 30 minut od zalogowania | [02-auth](02-auth/data-model.md) |
| ustawienia | pliki `appsettings*.json` | stale | [05-hosting](05-hosting/contracts/configuration.md) |
| listy pokazywane na stronie | pamięć strony | do wylogowania | [06-web-page](06-web-page/data-model.md) |

## Jak dane są ze sobą powiązane

```text
Account (konto) ──1:N── Session (sesja)        kto jest zalogowany i jaki refresh token jest teraz ważny
       │
       └───────1:N── Loan (wypożyczenie) ──N:1── Book (książka)

JWT = odpis z Account i Session: numer konta, login, rola, status, numer sesji, czas ważności
```

## Najważniejsza zasada

JWT to **odpis** danych z chwili wydania. Gdy admin zmieni status w bazie, odpis pozostaje stary aż do następnego odświeżenia. Dlatego:

- limit książek liczymy ze statusu zapisanego w JWT, a nie z bazy ([FR-406](04-books/spec.md));
- przy odświeżaniu czytamy konto z bazy od nowa ([FR-209](02-auth/spec.md));
- zmiana hasła ([FR-307](03-accounts/spec.md)) i skasowanie konta ([FR-304](03-accounts/spec.md)) nie czekają na koniec biletu, bo kończą sesję od razu.

## Które dane są wrażliwe

| Dane | Ochrona |
|---|---|
| hasło | Nigdzie nie jest zapisane. W bazie jest tylko skrót, w dzienniku nie ma go wcale. |
| refresh token | W przeglądarce leży w ciasteczku `HttpOnly`. W bazie jest tylko skrót. |
| JWT | Istnieje tylko w pamięci strony. Nie trafia do adresu, do dziennika ani na dysk. |
| tajny klucz | Losowany przy starcie. Nie ma go w żadnym pliku. |
| login i lista książek klienta | Widzi je sam klient, bibliotekarz, a login także admin. |
