# Kolekcja „Biblioteka: bibliotekarz” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa kolekcji i skrypty](format.md)

Plik `postman/Bibliotekarz.postman_collection.json`, żądań: 14. Numer kolekcji (`_postman_id`): `3d0f6a52-8f0e-4f0a-9c55-0b6f5f2c1a02`.

Opis kolekcji zaczyna się zdaniem: „Żądania bibliotekarza: logowanie, lista klientów, zmiana statusu, dodawanie książek i zmiana własnego hasła.”. Dalej jest [część wspólna](format.md#opis-kolekcji).

## Zmienne

| Nazwa | Wartość na początku | Opis |
|---|---|---|
| `baseUrl` | `https://localhost:7443` | Adres web service. |
| `autoRefresh` | `tak` | tak: kolekcja sama odświeża JWT, nie: po 15 sekundach zobaczysz błąd 401. |
| `login` | pusta | Login bibliotekarza. Wpisuje go tu żądanie „Admin dodaje bibliotekarza”. |
| `password` | `zielony-parasol-7` | Hasło bibliotekarza. |
| `newPassword` | `czerwona-latarnia-8` | Nowe hasło. Po zmianie hasła skrypt zamienia te dwie zmienne miejscami. |
| `clientId` | pusta | Numer konta klienta. Wpisuje go tu skrypt. |
| `adminLogin` | `admin` | Login pierwszego admina. |
| `adminPassword` | `admin` | Hasło pierwszego admina. Działa tylko w trybie Development. |
| `adminToken` | pusta | JWT admina. Wpisuje go tu skrypt. |
| `accessToken` | pusta | JWT. Wpisują go tu skrypty po zalogowaniu i po odświeżeniu. |

## 1. Przygotowanie

Bibliotekarz nie może sam założyć sobie konta. Robi to admin. Potrzebny jest też jakiś klient.

### Admin loguje się

Tę część robi admin, dlatego jego JWT trafia do osobnej zmiennej `adminToken`.

- Żądanie: `POST /api/auth/admin/login`, JWT: bez, oczekiwany kod: 200
- Treść: `{ "login": "{{adminLogin}}", "password": "{{adminPassword}}" }`
- Testy: „Admin zalogowany”
- Zapamiętuje: `adminToken`

### Admin dodaje bibliotekarza

Login kończy się numerem, żeby za każdym razem był inny.

- Żądanie: `POST /api/admin/librarians`, JWT: admina, oczekiwany kod: 201
- Treść: `{ "login": "bibliotekarz-{{$timestamp}}-{{$randomInt}}", "password": "{{password}}" }`
- Testy: „Bibliotekarz dodany”
- Zapamiętuje: `login`

### Klient zakłada konto

Dzięki temu lista klientów nie będzie pusta.

- Żądanie: `POST /api/auth/client/register`, JWT: bez, oczekiwany kod: 201
- Treść: `{ "login": "adam-{{$timestamp}}-{{$randomInt}}", "password": "zielony-parasol-7" }`
- Testy: „Klient ma konto”
- Zapamiętuje: `clientId`

## 2. Logowanie i tokeny

Bibliotekarz loguje się i odświeża JWT.

### Zaloguj się

Endpoint logowania bibliotekarzy. W odpowiedzi jest JWT, a w ciasteczku `__Host-refresh-librarian` refresh token.

- Żądanie: `POST /api/auth/librarian/login`, JWT: bez, oczekiwany kod: 200
- Treść: `{ "login": "{{login}}", "password": "{{password}}" }`
- Testy: „Logowanie się udało”, „Refresh token jest w ciasteczku”
- Zapamiętuje: `accessToken`

### Odśwież JWT

Wymienia refresh token z ciasteczka na nowy JWT i nowy refresh token. Stary refresh token przestaje działać.

- Żądanie: `POST /api/auth/librarian/refresh`, JWT: bez, oczekiwany kod: 200
- Testy: „JWT odświeżony”, „Nowy JWT różni się od starego”
- Zapamiętuje: `accessToken`

## 3. Klienci

Bibliotekarz ogląda klientów i zmienia im status.

### Zmień status klienta

Możliwe statusy: bronze, silver, gold, platinum.

- Żądanie: `PUT /api/clients/{{clientId}}/status`, JWT: własny, oczekiwany kod: 204
- Treść: `{ "status": "silver" }`
- Testy: „Status zmieniony”

### Lista klientów i ich książek

Każdy klient ma status i listę wypożyczonych książek.

- Żądanie: `GET /api/clients`, JWT: własny, oczekiwany kod: 200
- Testy: „Lista klientów przyszła”, „Klient ma status silver”

## 4. Książki

Bibliotekarz dodaje książkę do kolekcji.

### Dodaj książkę

Liczby egzemplarzy się nie podaje.

- Żądanie: `POST /api/books`, JWT: własny, oczekiwany kod: 201
- Treść: `{ "title": "Książka dodana z Postmana", "author": "Anna Przykładowa" }`
- Testy: „Książka dodana”

### Lista książek

Cała kolekcja razem z nową książką.

- Żądanie: `GET /api/books`, JWT: własny, oczekiwany kod: 200
- Testy: „Lista książek przyszła”, „Jest co najmniej 20 książek”

## 5. Hasło i wylogowanie

Zmiana hasła kończy wszystkie sesje, więc trzeba zalogować się od nowa.

### Bibliotekarz próbuje obejrzeć konta

Lista kont jest tylko dla admina.

- Żądanie: `GET /api/admin/accounts`, JWT: własny, oczekiwany kod: 403
- Testy: „Bibliotekarzowi nie wolno oglądać kont”

### Zmień swoje hasło

Trzeba podać dotychczasowe hasło. Ten adres działa tak samo dla każdej roli.

- Żądanie: `PUT /api/account/password`, JWT: własny, oczekiwany kod: 204
- Treść: `{ "currentPassword": "{{password}}", "password": "{{newPassword}}" }`
- Testy: „Hasło zmienione”
- Zapamiętuje: `password`, `newPassword`

### Zaloguj się nowym hasłem

Endpoint logowania bibliotekarzy. W odpowiedzi jest JWT, a w ciasteczku `__Host-refresh-librarian` refresh token.

- Żądanie: `POST /api/auth/librarian/login`, JWT: bez, oczekiwany kod: 200
- Treść: `{ "login": "{{login}}", "password": "{{password}}" }`
- Testy: „Logowanie się udało”, „Refresh token jest w ciasteczku”
- Zapamiętuje: `accessToken`

### Wyloguj się

Kończy sesję. Od tej chwili nie działa ani JWT, ani refresh token.

- Żądanie: `POST /api/auth/librarian/logout`, JWT: bez, oczekiwany kod: 204
- Testy: „Wylogowano”

### Po wylogowaniu

Ten sam JWT, który przed chwilą działał, teraz jest odrzucany.

- Żądanie: `GET /api/clients`, JWT: własny, oczekiwany kod: 401
- Testy: „Po wylogowaniu JWT nie działa”
- Zapamiętuje: `accessToken` (czyści)
