# Plan modułu 06: strona (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Funkcje i metody](contracts/code.md)

## Streszczenie (Summary)

Jeden plik HTML dla wszystkich trzech ról, trzy małe moduły JavaScript i jeden plik CSS. Alpine.js łączy dane ze stroną: gdy zmieni się dana, zmieni się napis. Nie ma Node.js, kompilacji ani paczkowania.

## Pliki (Project Structure)

Folder `src/Biblioteka.Api/wwwroot`. Serwer wydaje go takim, jaki jest.

| Plik | Co w nim jest |
|---|---|
| `index.html` | cała strona według [kontraktu](contracts/ui.md) |
| `css/site.css` | wygląd według [kontraktu stylów](contracts/styles.md) |
| `js/app.js` | dane i zachowanie strony |
| `js/session.js` | rozmowa z serwerem, trzymanie i odświeżanie JWT |
| `js/jwt.js` | odczytanie napisów z JWT |
| `favicon.svg` | ikona |
| `lib/alpinejs-csp-3.17.6/module.esm.min.js` | biblioteka Alpine.js |
| `lib/alpinejs-csp-3.17.6/LICENSE.md` | jej licencja (MIT) |

### Skąd jest Alpine.js

Pakiet npm `@alpinejs/csp` w wersji 3.17.6, plik `dist/module.esm.min.js`, bez żadnych zmian.

- Suma całego pakietu w rejestrze npm: `sha512-QK16UCE0RKyjeq2adGJkXsnDJ86hMensjw93+BybnEgcUz4dMy+e0lhucWjCZpNoKqfiyUBqYHckwVMOCanNuQ==`
- SHA-256 samego pliku: `35d45e9a249d9514489e0a8c198dbc2a0a26302e09f511a05bae2757032c865d`

Nowa wersja to nowy folder z numerem w nazwie, zmiana adresu w `app.js` i nowe sumy tutaj.

## Jak działa `Session`

**Żądanie** (`call`):

1. Wyślij żądanie z JWT.
2. Kod inny niż 401: oddaj dane albo zgłoś błąd z wyjaśnieniem serwera.
3. Kod 401: odśwież JWT i wyślij jeszcze raz. Druga odmowa to już zwykły błąd.

**Odświeżanie** (`refresh`):

1. Zapamiętaj obecny JWT i poczekaj na blokadę Web Locks o nazwie `refresh-{rola}`. Blokada jest wspólna dla wszystkich kart.
2. Jeśli w czasie czekania JWT już się zmienił, ktoś na tej stronie zrobił to za nas. Nic nie rób.
3. Poproś serwer o nowy JWT. Ciasteczko z refresh tokenem dołączy przeglądarka.
4. Odmowa: zapomnij JWT i powiedz stronie, że sesji już nie ma. Zgoda: zapamiętaj nowy JWT.

**Każde żądanie** (`#send`) ma limit 10 sekund i trafia do dziennika na stronie.

## Jak działa strona

**Start** (`init`): ustaw tytuł, stwórz `Session`, uruchom odliczanie i spróbuj odświeżyć JWT. Jeśli w przeglądarce jest ciasteczko z poprzedniej wizyty, użytkownik od razu jest zalogowany.

**Nowy JWT** (`receive`): podziel go na trzy części, odczytaj napisy, ustaw koniec ważności. Jeśli zmienił się status, powiedz o tym. Pusty JWT czyści wszystkie listy.

**Odliczanie** (`tick`), cztery razy na sekundę: przelicz sekundy z zegara, a nie przez odejmowanie, bo przeglądarka usypia ukryte karty. Przy zerze zapisz zdarzenie i, jeśli wolno, odśwież JWT.

**Każda czynność** (`attempt`): wykonaj ją, pobierz listy od nowa i pokaż wiadomość. Błąd pokaż na czerwono.

**Listy** (`load`): admin pobiera konta, bibliotekarz książki i klientów, a klient książki i wypożyczenia. Książki układamy według tytułu, po polsku.

**Kasowanie konta** (`deleteAccount`): pierwsze kliknięcie tylko zapamiętuje numer i zmienia napis na przycisku, a drugie kasuje.

## Zasady

- Dane wstawiaj przez `x-text` albo `x-bind`. Nigdy przez `x-html` ani `innerHTML`.
- Nie pisz skryptów ani stylów w HTML-u. CSP i tak by ich nie wpuścił.
- W atrybutach Alpine używaj tylko prostych wyrażeń, bo wersja CSP nie wykonuje dowolnego JavaScriptu.
- Pole formularza ma zawsze `label`, a tabela nagłówki z `scope` i podpis przez `aria-labelledby`.

## Zgodność z konstytucją (Constitution Check)

Zasada II: bez Node.js i budowania. Zasada III: CSP bez wyjątków, JWT tylko w pamięci. Zasada VII: odliczanie, treść biletu i dziennik. Odstępstw nie ma.
