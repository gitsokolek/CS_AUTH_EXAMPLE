# Odpowiedzi serwera: błędy i nagłówki (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Ustawienia i dziennik](configuration.md) · [Wszystkie adresy](../../contracts/README.md)

## Format błędu

Każdy błąd API to `application/problem+json` (RFC 9457):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "W przysłanych danych jest błąd. Popraw je i spróbuj ponownie.",
  "errors": { "Login": ["Podaj login."], "Password": ["Podaj hasło."] },
  "traceId": "00-9a10f8b0ab9a58435c0d0ac3d88568b5-33402476ce132696-02"
}
```

| Pole | Co w nim jest |
|---|---|
| `type`, `title` | standardowy opis kodu po angielsku, ustawia go ASP.NET Core |
| `status` | kod odpowiedzi |
| `detail` | wyjaśnienie po polsku. To ono jest dla człowieka. |
| `errors` | tylko przy błędach pól: nazwa pola (tak jak w C#, od wielkiej litery) i lista wiadomości |
| `traceId` | numer żądania, po którym znajdzie się je w dzienniku |

Gdy JSON jest zepsuty albo pole ma zły typ, nazwa pola w `errors` zaczyna się od `$`, na przykład `$.login`, a wiadomość brzmi zawsze „Nie da się odczytać tej wartości. Sprawdź, czy JSON jest dobrze zapisany.”. Oryginalna wiadomość platformy zdradzałaby nazwy klas.

## Zwykłe wyjaśnienia

Gdy adres nie poda własnego wyjaśnienia, serwer wpisuje w `detail`:

| Kod | Tekst |
|---|---|
| 400 | „W przysłanych danych jest błąd. Popraw je i spróbuj ponownie.” |
| 401 | „Brakuje ważnego JWT. Zaloguj się albo odśwież token.” |
| 403 | „Twoja rola na to nie pozwala.” |
| 404 | „Pod tym adresem nic nie ma.” |
| 405 | „Ten adres nie obsługuje takiej metody HTTP.” |
| 413 | „Żądanie jest za duże.” |
| 415 | „Wyślij dane w formacie JSON.” |
| 429 | „Za dużo prób. Odczekaj chwilę i spróbuj ponownie.” |
| inne | „Coś poszło nie tak. Spróbuj ponownie.” |

Uwagi:

- Niezalogowany dostaje 401 zamiast 404, 405 i 415, bo serwer najpierw pyta o JWT, a dopiero potem patrzy na resztę.
- Odpowiedź 401 ma nagłówek `WWW-Authenticate: Bearer`, odpowiedź 405 nagłówek `Allow`, a 429 nagłówek `Retry-After`.
- Wyjątek od formatu: żądanie z obcą nazwą serwera w nagłówku `Host` odrzuca sama platforma. To odpowiedź 400 z krótką stroną po angielsku, bez naszych nagłówków.

## Nagłówki

Są w każdej odpowiedzi programu, także przy błędach:

| Nagłówek | Wartość | Po co |
|---|---|---|
| `Content-Security-Policy` | `default-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'; form-action 'self'` | skrypty, style i dane tylko z naszego serwera, nikt nie wstawi strony w ramkę |
| `X-Content-Type-Options` | `nosniff` | przeglądarka nie zgaduje rodzaju pliku |
| `Referrer-Policy` | `no-referrer` | inne strony nie dowiedzą się, skąd przychodzisz |
| `Cross-Origin-Opener-Policy` | `same-origin` | inna karta nie ma dostępu do naszego okna |
| `Cross-Origin-Resource-Policy` | `same-origin` | inna strona nie wczyta naszych plików |
| `Cache-Control` | `no-store` dla adresów od `/api`, `no-cache` dla plików strony | odpowiedzi API nie zostają na dysku, a pliki strony są zawsze aktualne |
| `Strict-Transport-Security` | `max-age=31536000; includeSubDomains` | tylko poza trybem Development i nigdy dla `localhost`: przeglądarka przez rok używa tylko https |

Nagłówka `Server` nie ma. Nagłówków CORS też nie ma, więc skrypty z innych stron nie odczytają odpowiedzi.

## Pliki strony

| Rozszerzenie | `Content-Type` |
|---|---|
| `.html` | `text/html; charset=utf-8` |
| `.css` | `text/css; charset=utf-8` |
| `.js` | `text/javascript; charset=utf-8` |
| `.svg` | `image/svg+xml; charset=utf-8` |

Adres `/` wydaje `index.html`. Pytanie o plik innego rodzaju kończy się tak jak pytanie o nieistniejący adres.
