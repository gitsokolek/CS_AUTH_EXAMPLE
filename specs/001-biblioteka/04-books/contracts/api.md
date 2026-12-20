# Adresy API: książki i wypożyczenia (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Wszystkie adresy i zasady wspólne](../../contracts/README.md)

Wszystkie adresy wymagają JWT. Bez niego odpowiedzią jest 401, a ze złą rolą 403 ([teksty](../../05-hosting/contracts/responses.md)).

## GET `/api/books`

Rola: klient albo bibliotekarz. Odpowiedź 200:

```json
[{ "id": 1, "title": "Akademia pana Kleksa", "author": "Jan Brzechwa" }]
```

## POST `/api/books`

Rola: bibliotekarz. Wejście:

```json
{ "title": "Pippi Pończoszanka", "author": "Astrid Lindgren" }
```

| Odpowiedź | Treść |
|---|---|
| 201 | `{"id": 21, "title": "Pippi Pończoszanka", "author": "Astrid Lindgren"}` |
| 400 | błędy pól: „Podaj tytuł.”, „Tytuł może mieć najwyżej 200 znaków.”, „Podaj autora.”, „Autor może mieć najwyżej 200 znaków.” |

## GET `/api/loans`

Rola: klient. Odpowiedź 200:

```json
{
  "limit": 3,
  "items": [{ "id": 1, "bookId": 7, "title": "Hobbit, czyli tam i z powrotem", "author": "J.R.R. Tolkien" }]
}
```

## POST `/api/loans`

Rola: klient. Wejście: `{"bookId": 7}`.

| Odpowiedź | Treść |
|---|---|
| 201 | `{"id": 1, "bookId": 7, "title": "Hobbit, czyli tam i z powrotem", "author": "J.R.R. Tolkien"}` |
| 400 | `bookId` nie jest liczbą: „Nie da się odczytać tej wartości. Sprawdź, czy JSON jest dobrze zapisany.” |
| 404 | „Nie ma takiej książki.” |
| 409 | „Masz już tę książkę.” |
| 409 | „Limit książek dla statusu bronze to 3. Oddaj jakąś książkę albo poproś o wyższy status.” (status i liczba zależą od JWT) |

## DELETE `/api/loans/{id}`

Rola: klient. `{id}` to numer wypożyczenia, a nie książki.

| Odpowiedź | Treść |
|---|---|
| 204 | oddane |
| 404 | „Nie masz takiego wypożyczenia.” Ta sama odpowiedź dla cudzego i dla nieistniejącego. |
