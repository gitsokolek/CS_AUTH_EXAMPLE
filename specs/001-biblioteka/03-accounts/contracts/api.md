# Adresy API: konta (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Wszystkie adresy i zasady wspólne](../../contracts/README.md)

Wszystkie adresy wymagają JWT. Bez niego odpowiedzią jest 401, a ze złą rolą 403 ([teksty](../../05-hosting/contracts/responses.md)).

## GET `/api/admin/accounts`

Rola: admin. Odpowiedź 200:

```json
[
  { "id": 1, "login": "admin", "role": "admin", "status": null },
  { "id": 3, "login": "basia", "role": "librarian", "status": null },
  { "id": 2, "login": "ola", "role": "client", "status": "bronze" }
]
```

## POST `/api/admin/admins` i POST `/api/admin/librarians`

Rola: admin. Rolę nowego konta wybiera adres. Wejście:

```json
{ "login": "basia", "password": "zielony-parasol-7" }
```

| Odpowiedź | Treść |
|---|---|
| 201 | `{"id": 3, "login": "basia", "role": "librarian", "status": null}` |
| 400 | błędy pól, [takie same jak przy zakładaniu konta](../../02-auth/contracts/api.md#post-apiauthclientregister) |
| 409 | „Ten login jest już zajęty. Wybierz inny.” |

## DELETE `/api/admin/accounts/{id}`

Rola: admin.

| Odpowiedź | Treść |
|---|---|
| 204 | skasowane, a wszystkie sesje tego konta zakończone |
| 404 | „Nie ma takiego konta.” |
| 409 | „Admin kasuje tylko konta adminów i bibliotekarzy, a to jest konto klienta.” |
| 409 | „To ostatni admin. Najpierw dodaj innego, bo inaczej nikt nie będzie zarządzał kontami.” |

## PUT `/api/admin/accounts/{id}/password`

Rola: admin. Wejście: `{"password": "srebrny-rower-9"}`.

| Odpowiedź | Treść |
|---|---|
| 204 | zmienione, a wszystkie sesje tego konta zakończone |
| 400 | błędy nowego hasła, takie same jak przy zakładaniu konta |
| 404 | „Nie ma takiego konta.” |
| 409 | „Swoje hasło zmień w formularzu „Moje hasło” (PUT /api/account/password), bo trzeba tam podać też dotychczasowe.” |

## GET `/api/clients`

Rola: bibliotekarz. Odpowiedź 200:

```json
[
  {
    "id": 2,
    "login": "ola",
    "status": "bronze",
    "books": [{ "id": 7, "title": "Hobbit, czyli tam i z powrotem", "author": "J.R.R. Tolkien" }]
  }
]
```

## PUT `/api/clients/{id}/status`

Rola: admin albo bibliotekarz. Wejście: `{"status": "gold"}`.

| Odpowiedź | Treść |
|---|---|
| 204 | zmienione. Klient zobaczy to z następnym JWT. |
| 400 | „Podaj status: bronze, silver, gold albo platinum.”, gdy pola brakuje. Przy nieznanym słowie lub liczbie: „Nie da się odczytać tej wartości. Sprawdź, czy JSON jest dobrze zapisany.” |
| 404 | „Nie ma takiego klienta.” |
