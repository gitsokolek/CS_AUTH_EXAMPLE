# Kontrakt API: wszystkie adresy (Contracts)

↑ [Specyfikacja](../spec.md) · [Mapa dokumentów](../../README.md) · [Bezpieczeństwo](security.md)

Z tych adresów korzystają strona, Postman i testy. Test `EndpointTableMatchesTheProgram` porównuje tabelę z działającym programem.

## Zasady wspólne

- Adres programu to `https://localhost:7443`. Zwykłe `http` nie działa.
- Dane wysyłamy i dostajemy w formacie JSON (`Content-Type: application/json`). Nazwy pól zaczynają się małą literą.
- Role i statusy to słowa: `admin`, `librarian`, `client` oraz `bronze`, `silver`, `gold`, `platinum`. Wielkość liter nie ma znaczenia. Liczb w ich miejscu serwer nie przyjmuje.
- JWT dołączamy w nagłówku `Authorization: Bearer <JWT>`.
- Refresh token podróżuje tylko w ciasteczku. Przeglądarka i Postman dołączają je same.
- Pole, którego serwer nie zna, jest pomijane. Nie da się nim niczego zmienić.

## Wszystkie adresy

W kolumnie „Kto” słowo „każdy” oznacza, że JWT nie jest potrzebny, a „zalogowany”, że wystarczy dowolna rola.

| Metoda | Adres | Kto | Co robi | Opis |
|---|---|---|---|---|
| POST | `/api/auth/admin/login` | każdy | loguje admina | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/admin/refresh` | każdy | wymienia refresh token admina na nowy JWT | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/admin/logout` | każdy | kończy sesję admina | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/librarian/login` | każdy | loguje bibliotekarza | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/librarian/refresh` | każdy | wymienia refresh token bibliotekarza na nowy JWT | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/librarian/logout` | każdy | kończy sesję bibliotekarza | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/client/login` | każdy | loguje klienta | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/client/refresh` | każdy | wymienia refresh token klienta na nowy JWT | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/client/logout` | każdy | kończy sesję klienta | [02-auth](../02-auth/contracts/api.md) |
| POST | `/api/auth/client/register` | każdy | zakłada konto klienta | [02-auth](../02-auth/contracts/api.md) |
| PUT | `/api/account/password` | zalogowany | zmienia własne hasło | [02-auth](../02-auth/contracts/api.md) |
| GET | `/api/admin/accounts` | admin | lista wszystkich kont | [03-accounts](../03-accounts/contracts/api.md) |
| POST | `/api/admin/admins` | admin | dodaje admina | [03-accounts](../03-accounts/contracts/api.md) |
| POST | `/api/admin/librarians` | admin | dodaje bibliotekarza | [03-accounts](../03-accounts/contracts/api.md) |
| DELETE | `/api/admin/accounts/{id:int}` | admin | kasuje admina albo bibliotekarza | [03-accounts](../03-accounts/contracts/api.md) |
| PUT | `/api/admin/accounts/{id:int}/password` | admin | ustawia komuś nowe hasło | [03-accounts](../03-accounts/contracts/api.md) |
| GET | `/api/clients` | librarian | lista klientów i ich książek | [03-accounts](../03-accounts/contracts/api.md) |
| PUT | `/api/clients/{id:int}/status` | admin, librarian | zmienia status klienta | [03-accounts](../03-accounts/contracts/api.md) |
| GET | `/api/books` | client, librarian | lista książek | [04-books](../04-books/contracts/api.md) |
| POST | `/api/books` | librarian | dodaje książkę | [04-books](../04-books/contracts/api.md) |
| GET | `/api/loans/` | client | moje wypożyczenia i limit | [04-books](../04-books/contracts/api.md) |
| POST | `/api/loans/` | client | wypożycza książkę | [04-books](../04-books/contracts/api.md) |
| DELETE | `/api/loans/{id:int}` | client | oddaje książkę | [04-books](../04-books/contracts/api.md) |

Adresy `/api/loans/` działają tak samo bez ukośnika na końcu. Każdy inny adres spoza tej listy odpowiada niezalogowanym kodem 401, a zalogowanym kodem 404. Wyjątkiem są pliki strony, które może pobrać każdy ([06-web-page](../06-web-page/spec.md)).

## Kto co może

| Czynność | admin | bibliotekarz | klient | gość |
|---|---|---|---|---|
| założyć sobie konto | nie | nie | nie | tak, konto klienta |
| zalogować się pod adresem swojej roli | tak | tak | tak | nie |
| zmienić własne hasło | tak | tak | tak | nie |
| zobaczyć wszystkie konta | tak | nie | nie | nie |
| dodać i skasować admina lub bibliotekarza | tak, ale nie ostatniego admina | nie | nie | nie |
| ustawić komuś innemu nowe hasło | tak | nie | nie | nie |
| zmienić status klienta | tak | tak | nie | nie |
| zobaczyć klientów i ich książki | nie | tak | tylko swoje książki | nie |
| zobaczyć książki w bibliotece | nie | tak | tak | nie |
| dodać książkę | nie | tak | nie | nie |
| wypożyczyć i oddać książkę | nie | nie | tak, tylko na własne konto | nie |

Nikt nie zmieni niczyjej roli, loginu ani numeru konta, bo żaden adres na to nie pozwala.

## Kody odpowiedzi

| Kod | Co znaczy |
|---|---|
| 200 | Udało się, w treści są dane. |
| 201 | Utworzono, w treści jest nowa rzecz. |
| 204 | Zrobione, treści nie ma. |
| 400 | W przysłanych danych jest błąd. |
| 401 | Brakuje ważnego JWT albo login i hasło są złe. |
| 403 | Wiadomo, kim jesteś, ale twoja rola na to nie pozwala. |
| 404 | Nie ma takiej rzeczy albo takiego adresu. |
| 405 | Dobry adres, ale zła metoda. |
| 409 | To się kłóci z zasadami albo z tym, co już jest. |
| 413 | Żądanie jest większe niż 16 KB. |
| 415 | Dane nie są w formacie JSON. |
| 429 | Za dużo prób. Nagłówek `Retry-After` mówi, ile sekund poczekać. |
| 500 | Niespodziewany błąd. Szczegóły są tylko w dzienniku. |

Każdy błąd ma treść w standardowym formacie `application/problem+json` (RFC 9457), a w polu `detail` stoi wyjaśnienie po polsku. Dokładne teksty i listę nagłówków opisuje [05-hosting](../05-hosting/contracts/responses.md).
