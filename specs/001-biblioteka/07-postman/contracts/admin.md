# Kolekcja „Biblioteka: admin” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa kolekcji i skrypty](format.md)

Plik `postman/Admin.postman_collection.json`, żądań: 16. Numer kolekcji (`_postman_id`): `3d0f6a52-8f0e-4f0a-9c55-0b6f5f2c1a03`.

Opis kolekcji zaczyna się zdaniem: „Żądania admina: logowanie, dodawanie i kasowanie pracowników, hasła i statusy.”. Dalej jest [część wspólna](format.md#opis-kolekcji).

## Zmienne

| Nazwa | Wartość na początku | Opis |
|---|---|---|
| `baseUrl` | `https://localhost:7443` | Adres web service. |
| `autoRefresh` | `tak` | tak: kolekcja sama odświeża JWT, nie: po 15 sekundach zobaczysz błąd 401. |
| `login` | `admin` | Login pierwszego admina. |
| `password` | `admin` | Hasło pierwszego admina. Działa tylko w trybie Development. |
| `newPassword` | `czerwona-latarnia-8` | Hasło, które admin ustawia innym. |
| `accountId` | pusta | Numer konta pracownika. Wpisuje go tu skrypt po dodaniu konta. |
| `clientId` | pusta | Numer konta klienta. Wpisuje go tu skrypt. |
| `accessToken` | pusta | JWT. Wpisują go tu skrypty po zalogowaniu i po odświeżeniu. |

## 1. Logowanie i tokeny

Pierwszy admin istnieje od początku, więc od razu można się zalogować.

### Zaloguj się

Endpoint logowania adminów. W odpowiedzi jest JWT, a w ciasteczku `__Host-refresh-admin` refresh token.

- Żądanie: `POST /api/auth/admin/login`, JWT: bez, oczekiwany kod: 200
- Treść: `{ "login": "{{login}}", "password": "{{password}}" }`
- Testy: „Logowanie się udało”, „Refresh token jest w ciasteczku”
- Zapamiętuje: `accessToken`

### Odśwież JWT

Wymienia refresh token z ciasteczka na nowy JWT i nowy refresh token. Stary refresh token przestaje działać.

- Żądanie: `POST /api/auth/admin/refresh`, JWT: bez, oczekiwany kod: 200
- Testy: „JWT odświeżony”, „Nowy JWT różni się od starego”
- Zapamiętuje: `accessToken`

## 2. Bibliotekarze

Admin dodaje bibliotekarza, zmienia mu hasło i go kasuje.

### Dodaj bibliotekarza

Login kończy się numerem, żeby za każdym razem był inny.

- Żądanie: `POST /api/admin/librarians`, JWT: własny, oczekiwany kod: 201
- Treść: `{ "login": "pracownik-{{$timestamp}}-{{$randomInt}}", "password": "zielony-parasol-7" }`
- Testy: „Bibliotekarz dodany”
- Zapamiętuje: `accountId`

### Ustaw bibliotekarzowi nowe hasło

Po tej zmianie bibliotekarz musi zalogować się od nowa.

- Żądanie: `PUT /api/admin/accounts/{{accountId}}/password`, JWT: własny, oczekiwany kod: 204
- Treść: `{ "password": "{{newPassword}}" }`
- Testy: „Hasło ustawione”

### Skasuj bibliotekarza

Jego JWT przestaje działać od razu.

- Żądanie: `DELETE /api/admin/accounts/{{accountId}}`, JWT: własny, oczekiwany kod: 204
- Testy: „Konto skasowane”

## 3. Admini

To samo, ale z drugim adminem. Ostatniego admina nie da się skasować.

### Dodaj admina

Login kończy się numerem, żeby za każdym razem był inny.

- Żądanie: `POST /api/admin/admins`, JWT: własny, oczekiwany kod: 201
- Treść: `{ "login": "admin-{{$timestamp}}-{{$randomInt}}", "password": "zielony-parasol-7" }`
- Testy: „Admin dodany”
- Zapamiętuje: `accountId`

### Ustaw adminowi nowe hasło

Własnego hasła nie zmienia się tutaj, tylko pod adresem `/api/account/password`.

- Żądanie: `PUT /api/admin/accounts/{{accountId}}/password`, JWT: własny, oczekiwany kod: 204
- Treść: `{ "password": "{{newPassword}}" }`
- Testy: „Hasło ustawione”

### Skasuj admina

Zostaje pierwszy admin.

- Żądanie: `DELETE /api/admin/accounts/{{accountId}}`, JWT: własny, oczekiwany kod: 204
- Testy: „Konto skasowane”

## 4. Klienci

Admin zmienia klientowi status i hasło, ale nie kasuje kont klientów.

### Klient zakłada konto

Dzięki temu jest komu zmienić status.

- Żądanie: `POST /api/auth/client/register`, JWT: bez, oczekiwany kod: 201
- Treść: `{ "login": "ewa-{{$timestamp}}-{{$randomInt}}", "password": "zielony-parasol-7" }`
- Testy: „Klient ma konto”
- Zapamiętuje: `clientId`

### Zmień status klienta

Możliwe statusy: bronze, silver, gold, platinum.

- Żądanie: `PUT /api/clients/{{clientId}}/status`, JWT: własny, oczekiwany kod: 204
- Treść: `{ "status": "platinum" }`
- Testy: „Status zmieniony”

### Ustaw klientowi nowe hasło

Przydaje się, gdy klient zapomni hasła.

- Żądanie: `PUT /api/admin/accounts/{{clientId}}/password`, JWT: własny, oczekiwany kod: 204
- Treść: `{ "password": "{{newPassword}}" }`
- Testy: „Hasło ustawione”

### Lista kont

Wszystkie konta. Haseł ani ich skrótów tu nie ma.

- Żądanie: `GET /api/admin/accounts`, JWT: własny, oczekiwany kod: 200
- Testy: „Lista kont przyszła”, „Klient ma status platinum”

### Próba skasowania klienta

Specyfikacja pozwala kasować tylko adminów i bibliotekarzy.

- Żądanie: `DELETE /api/admin/accounts/{{clientId}}`, JWT: własny, oczekiwany kod: 409
- Testy: „Konta klienta nie da się skasować”

## 5. Czego adminowi nie wolno i wylogowanie

Różnica między błędami 403 i 401.

### Admin próbuje wypożyczać

Książki wypożyczają tylko klienci.

- Żądanie: `GET /api/loans`, JWT: własny, oczekiwany kod: 403
- Testy: „Admin nie ma wypożyczeń”

### Wyloguj się

Kończy sesję. Od tej chwili nie działa ani JWT, ani refresh token.

- Żądanie: `POST /api/auth/admin/logout`, JWT: bez, oczekiwany kod: 204
- Testy: „Wylogowano”

### Po wylogowaniu

Ten sam JWT, który przed chwilą działał, teraz jest odrzucany.

- Żądanie: `GET /api/admin/accounts`, JWT: własny, oczekiwany kod: 401
- Testy: „Po wylogowaniu JWT nie działa”
- Zapamiętuje: `accessToken` (czyści)
