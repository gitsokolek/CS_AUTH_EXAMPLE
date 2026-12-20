# Model danych modułu 02 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

Tabelę `Sessions` opisuje [moduł 01](../01-data/data-model.md#tabela-sessions-klasa-session).

## JWT

Nagłówek: `alg` = `HS256`, `typ` = `at+jwt`. Podpis: HMAC-SHA256.

| Napis | Przykład | Co znaczy |
|---|---|---|
| `sub` | `"2"` | numer konta, zapisany jako tekst |
| `name` | `"ola"` | login |
| `role` | `"client"` | rola: `admin`, `librarian` albo `client` |
| `status` | `"bronze"` | status klienta. Adminowi i bibliotekarzowi tego napisu nie dajemy. |
| `sid` | `"5f0c…"` | numer sesji |
| `jti` | `"a71e…"` | losowy numer tego jednego biletu |
| `iat` | `1893499200` | kiedy wydany (sekundy od początku 1970 roku) |
| `nbf` | `1893499200` | od kiedy działa, czyli od razu |
| `exp` | `1893499215` | do kiedy działa, czyli 15 sekund później |
| `iss` | `"biblioteka"` | kto wydał (ustawienie `Tokens:Issuer`) |
| `aud` | `"biblioteka-api"` | dla kogo (ustawienie `Tokens:Audience`) |

## Refresh token

Budowa: `{numer sesji}.{tajna część}`, na przykład `5f0c1e…9a.Qm3x…`.

- Numer sesji to `Guid` zapisany jako 32 znaki bez myślników. Mówi, gdzie szukać w bazie.
- Tajna część to 32 losowe bajty (256 bitów) w zapisie base64url. Udowadnia, że token jest prawdziwy.
- W bazie leży tylko skrót SHA-256 całego tekstu, zapisany szesnastkowo.

## Ciasteczko

| Cecha | Wartość | Po co |
|---|---|---|
| nazwa | `__Host-refresh-admin`, `__Host-refresh-librarian`, `__Host-refresh-client` | początek `__Host-` to umowa z przeglądarką: tylko ten serwer i tylko https |
| `HttpOnly` | tak | nie odczyta go żaden skrypt |
| `Secure` | tak | podróżuje tylko szyfrowanym połączeniem |
| `SameSite` | `Strict` | nie jedzie z żądaniami z cudzych stron |
| `Path` | `/` | wymaga tego początek `__Host-` |
| `Expires` | koniec sesji | potem przeglądarka sama je wyrzuca |

## Lista zakończonych sesji

`EndedSessions` trzyma w pamięci programu numery sesji. Każdy wpis znika sam po tylu sekundach, ile żyje JWT, bo wtedy wszystkie bilety tej sesji są już przeterminowane.

## Hasło

| Zasada | Wartość |
|---|---|
| długość | od 8 do 128 znaków, każdy znak dozwolony |
| siła | ocena biblioteki zxcvbn co najmniej 2 w skali od 0 do 4, czyli co najmniej milion prób zgadywania |
| część, którą oceniamy | 32 pierwsze znaki. Do skrótu trafia zawsze całe hasło. |
| słowa, które nic nie dają | biblioteka, bibliotekarz, klient, admin, administrator, ksiazka, ksiazki, haslo, library, librarian, client, book, books oraz login zakładanego konta |
| zapis | PBKDF2-HMAC-SHA512, 220 000 powtórzeń, losowa sól |

Przykłady odrzucone: `password`, `12345678`, `qwertyuiop`, `biblioteka`, `bibliotekarz1`, a także 32 litery „a” z dobrym hasłem na końcu. Przykłady dobre: `zielony-parasol-7`, `żółta łódka śpi`.

## Klucze i algorytmy

| Co | Algorytm i długość | Skąd i na jak długo |
|---|---|---|
| podpis JWT | HMAC-SHA256, klucz 32 bajty | losowany przy każdym starcie, tylko w pamięci, znika po wyłączeniu |
| skrót refresh tokena | SHA-256 | bez klucza. Wystarcza, bo token jest losowy i długi. |
| skrót hasła | PBKDF2-HMAC-SHA512 | osobna losowa sól przy każdym haśle |
| losowanie | `RandomNumberGenerator` i `Guid.NewGuid` | generator systemowy |
| https | TLS 1.2 i 1.3 | lokalny certyfikat .NET |

Wymiana klucza JWT to ponowne uruchomienie programu. Wszystkie stare bilety przestają wtedy działać.

## Ustawienia (klasa `TokenSettings`)

| Pole | Granice | Wiadomość o błędzie |
|---|---|---|
| `Issuer` | niepuste | „Ustaw Tokens:Issuer.” |
| `Audience` | niepuste | „Ustaw Tokens:Audience.” |
| `AccessTokenLifetime` | od 1 sekundy do 5 minut | „Tokens:AccessTokenLifetime musi trwać od 1 sekundy do 5 minut.” |
| `RefreshTokenLifetime` | od 1 sekundy do 1 doby | „Tokens:RefreshTokenLifetime musi trwać od 1 sekundy do 1 doby.” |

Wartości są w [module 05](../05-hosting/contracts/configuration.md).
