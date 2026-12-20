# Kolekcja „Biblioteka: klient” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa kolekcji i skrypty](format.md)

Plik `postman/Klient.postman_collection.json`, żądań: 14. Numer kolekcji (`_postman_id`): `3d0f6a52-8f0e-4f0a-9c55-0b6f5f2c1a01`.

Opis kolekcji zaczyna się zdaniem: „Żądania klienta biblioteki: zakładanie konta, logowanie, wypożyczanie i oddawanie książek.”. Dalej jest [część wspólna](format.md#opis-kolekcji).

## Zmienne

| Nazwa | Wartość na początku | Opis |
|---|---|---|
| `baseUrl` | `https://localhost:7443` | Adres web service. |
| `autoRefresh` | `tak` | tak: kolekcja sama odświeża JWT, nie: po 15 sekundach zobaczysz błąd 401. |
| `login` | pusta | Login klienta. Wpisuje go tu żądanie „Załóż konto”. Możesz wpisać własny. |
| `password` | `zielony-parasol-7` | Hasło klienta. |
| `clientId` | pusta | Numer konta klienta. Wpisuje go tu skrypt. |
| `bookId` | `1` | Numer książki do wypożyczenia. |
| `loanId` | pusta | Numer wypożyczenia. Wpisuje go tu skrypt. |
| `adminLogin` | `admin` | Login pierwszego admina. |
| `adminPassword` | `admin` | Hasło pierwszego admina. Działa tylko w trybie Development. |
| `adminToken` | pusta | JWT admina. Wpisuje go tu skrypt. |
| `accessToken` | pusta | JWT. Wpisują go tu skrypty po zalogowaniu i po odświeżeniu. |

## 1. Konto i tokeny

Klient zakłada konto, loguje się i odświeża JWT.

### Załóż konto

Klient sam zakłada sobie konto. Login kończy się numerem, żeby za każdym razem był inny.

- Żądanie: `POST /api/auth/client/register`, JWT: bez, oczekiwany kod: 201
- Treść: `{ "login": "ola-{{$timestamp}}-{{$randomInt}}", "password": "{{password}}" }`
- Testy: „Konto założone”, „Status na początek to bronze”
- Zapamiętuje: `login`, `clientId`

### Zaloguj się

Endpoint logowania klientów. W odpowiedzi jest JWT, a w ciasteczku `__Host-refresh-client` refresh token.

- Żądanie: `POST /api/auth/client/login`, JWT: bez, oczekiwany kod: 200
- Treść: `{ "login": "{{login}}", "password": "{{password}}" }`
- Testy: „Logowanie się udało”, „Refresh token jest w ciasteczku”
- Zapamiętuje: `accessToken`

### Odśwież JWT

Wymienia refresh token z ciasteczka na nowy JWT i nowy refresh token. Stary refresh token przestaje działać.

- Żądanie: `POST /api/auth/client/refresh`, JWT: bez, oczekiwany kod: 200
- Testy: „JWT odświeżony”, „Nowy JWT różni się od starego”
- Zapamiętuje: `accessToken`

## 2. Książki

Klient wypożycza książkę i ją oddaje.

### Lista książek

Książki, które można wypożyczyć.

- Żądanie: `GET /api/books`, JWT: własny, oczekiwany kod: 200
- Testy: „Lista książek przyszła”, „Jest co najmniej 20 książek”

### Wypożycz książkę

Wypożycza książkę o numerze ze zmiennej `bookId`.

- Żądanie: `POST /api/loans`, JWT: własny, oczekiwany kod: 201
- Treść: `{ "bookId": {{bookId}} }`
- Testy: „Książka wypożyczona”

### Moje książki

Wypożyczone książki i limit wynikający ze statusu zapisanego w JWT.

- Żądanie: `GET /api/loans`, JWT: własny, oczekiwany kod: 200
- Testy: „Lista moich książek przyszła”
- Zapamiętuje: `loanId`

### Oddaj książkę

Oddaje książkę. Numer wypożyczenia pochodzi z żądania „Moje książki”.

- Żądanie: `DELETE /api/loans/{{loanId}}`, JWT: własny, oczekiwany kod: 204
- Testy: „Książka oddana”

## 3. Zmiana statusu

Admin zmienia klientowi status, a klient widzi efekt dopiero w nowym JWT.

### Admin loguje się

Tę część robi admin, dlatego jego JWT trafia do osobnej zmiennej `adminToken`.

- Żądanie: `POST /api/auth/admin/login`, JWT: bez, oczekiwany kod: 200
- Treść: `{ "login": "{{adminLogin}}", "password": "{{adminPassword}}" }`
- Testy: „Admin zalogowany”
- Zapamiętuje: `adminToken`

### Admin daje klientowi status gold

Możliwe statusy: bronze, silver, gold, platinum. To żądanie wysyła admin.

- Żądanie: `PUT /api/clients/{{clientId}}/status`, JWT: admina, oczekiwany kod: 204
- Treść: `{ "status": "gold" }`
- Testy: „Status zmieniony”

### Klient odświeża JWT i widzi nowy status

Wymienia refresh token z ciasteczka na nowy JWT i nowy refresh token. Stary refresh token przestaje działać. Dane konta są przy tym czytane z bazy od nowa.

- Żądanie: `POST /api/auth/client/refresh`, JWT: bez, oczekiwany kod: 200
- Testy: „JWT odświeżony”, „W nowym JWT jest status gold”
- Zapamiętuje: `accessToken`

### Nowy limit książek

Limit zależy od statusu zapisanego w JWT.

- Żądanie: `GET /api/loans`, JWT: własny, oczekiwany kod: 200
- Testy: „Lista moich książek przyszła”, „Limit to teraz 10”

## 4. Czego klientowi nie wolno i wylogowanie

Różnica między błędami 403 i 401.

### Klient próbuje obejrzeć konta

Lista kont jest tylko dla admina.

- Żądanie: `GET /api/admin/accounts`, JWT: własny, oczekiwany kod: 403
- Testy: „Klientowi nie wolno oglądać kont”

### Wyloguj się

Kończy sesję. Od tej chwili nie działa ani JWT, ani refresh token.

- Żądanie: `POST /api/auth/client/logout`, JWT: bez, oczekiwany kod: 204
- Testy: „Wylogowano”

### Po wylogowaniu

Ten sam JWT, który przed chwilą działał, teraz jest odrzucany.

- Żądanie: `GET /api/loans`, JWT: własny, oczekiwany kod: 401
- Testy: „Po wylogowaniu JWT nie działa”
- Zapamiętuje: `accessToken` (czyści)
