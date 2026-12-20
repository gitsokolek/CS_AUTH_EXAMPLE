# Adresy API: logowanie i tokeny (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Wszystkie adresy i zasady wspólne](../../contracts/README.md)

W adresach `{rola}` to `admin`, `librarian` albo `client`. Każdy błąd ma format opisany w [module 05](../../05-hosting/contracts/responses.md). Tutaj są tylko teksty z pola `detail` i z listy `errors`.

## POST `/api/auth/{rola}/login`

Wejście:

```json
{ "login": "ola", "password": "zielony-parasol-7" }
```

| Odpowiedź | Treść |
|---|---|
| 200 | `{"accessToken": "<JWT>", "expiresInSeconds": 15}` i ciasteczko z refresh tokenem |
| 400 | błędy pól: „Podaj login.”, „Login jest za długi.” (ponad 30 znaków), „Podaj hasło.”, „Hasło jest za długie.” (ponad 128 znaków) |
| 401 | „Zły login lub hasło.” |
| 429 | „Za dużo prób. Odczekaj chwilę i spróbuj ponownie.” i nagłówek `Retry-After` |

## POST `/api/auth/{rola}/refresh`

Wejście: tylko ciasteczko, bez treści.

| Odpowiedź | Treść |
|---|---|
| 200 | jak przy logowaniu: nowy JWT i nowe ciasteczko |
| 401 | „Nie da się odświeżyć JWT: refresh tokena brak, wygasł, był już użyty albo sesję zakończono. Zaloguj się ponownie.” Serwer kasuje też ciasteczko. |
| 403 | „To żądanie przyszło z innej strony, więc je odrzucam.” |

## POST `/api/auth/{rola}/logout`

Wejście: tylko ciasteczko, bez treści.

| Odpowiedź | Treść |
|---|---|
| 204 | zawsze, także wtedy, gdy nie było czego kończyć. Serwer kasuje ciasteczko. |
| 403 | „To żądanie przyszło z innej strony, więc je odrzucam.” |

## POST `/api/auth/client/register`

Wejście: `login` i `password`, tak jak przy logowaniu. Pól takich jak `role` i `status` serwer nie czyta.

| Odpowiedź | Treść |
|---|---|
| 201 | `{"id": 2, "login": "ola", "role": "client", "status": "bronze"}`. Logowanie to osobne żądanie. |
| 400 | błędy pól z tabeli poniżej |
| 409 | „Ten login jest już zajęty. Wybierz inny.” |
| 429 | „Za dużo prób. Odczekaj chwilę i spróbuj ponownie.” |

Zasady nowego loginu i nowego hasła. Obowiązują też konta dodawane przez admina:

| Pole | Zasada | Wiadomość |
|---|---|---|
| `login` | niepusty | „Podaj login.” |
| `login` | wzór `^[A-Za-z0-9._-]{3,30}$` | „Login musi mieć od 3 do 30 znaków: litery od a do z, cyfry, kropka, myślnik lub podkreślenie.” |
| `password` | od 8 do 128 znaków | „Hasło musi mieć od 8 do 128 znaków.” |
| `password` | trudne do zgadnięcia ([zasady](../data-model.md#hasło)) | „To hasło łatwo zgadnąć. Wymyśl dłuższe, na przykład z trzech przypadkowych słów.” |

## PUT `/api/account/password`

Dla każdego zalogowanego. Wejście:

```json
{ "currentPassword": "zielony-parasol-7", "password": "srebrny-rower-9" }
```

| Odpowiedź | Treść |
|---|---|
| 204 | zmienione. Wszystkie sesje konta są zakończone, więc trzeba się zalogować nowym hasłem. |
| 400 | „Dotychczasowe hasło się nie zgadza.” albo błędy pól: „Podaj dotychczasowe hasło.”, „Hasło jest za długie.” i zasady nowego hasła z tabeli powyżej |
| 401 | brak ważnego JWT |
| 429 | „Za dużo prób. Odczekaj chwilę i spróbuj ponownie.” |
