# Wygląd i teksty strony (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Style](styles.md) · [Funkcje i metody](code.md) · [Stan strony](../data-model.md)

Kontrakt pliku `index.html`. Teksty w „cudzysłowach” muszą być dokładnie takie.

## Układ

```text
┌─────────────────────────────────────────────────────────────────────┐
│ [Status: gold]  Biblioteka   Klient Bibliotekarz Admin   ola Wyloguj │  nagłówek
├─────────────────────────────────────────────────────────────────────┤
│ wiadomość o tym, co się udało albo nie                              │
├──────────────────────────────────┬──────────────────────────────────┤
│ lewa kolumna:                    │ prawa kolumna:                   │
│ logowanie albo praca danej roli  │ Twój JWT, Co się dzieje          │
└──────────────────────────────────┴──────────────────────────────────┘
```

Na telefonie prawa kolumna jest pod lewą.

## Nagłówek

1. Napis w rogu (klasa `badge`, atrybut `data-status` wybiera kolor): „Nie zalogowano”, „Status: {status}” albo tytuł strony roli.
2. Tytuł „Biblioteka”. Nazwa na karcie przeglądarki: „Biblioteka: {tytuł strony roli}”.
3. Menu (`nav` z podpisem „Wybór roli”): „Klient”, „Bibliotekarz”, „Admin”. Wybrana rola ma `aria-current="page"`.
4. Tylko po zalogowaniu: login i przycisk „Wyloguj”.

Pod nagłówkiem jest element `output` z wiadomością. Czytnik ekranu czyta go sam. Przy błędzie ma `data-failed="true"` i jest czerwony.

## Pola formularzy

| Pole | Nazwa | Granice | Podpowiedź przeglądarki (`autocomplete`) |
|---|---|---|---|
| login przy logowaniu | `login` | do 30 znaków | `username` |
| hasło przy logowaniu | `password` | do 128 znaków | `current-password` |
| nowy login | `login` | od 3 do 30 znaków | `username`, a dla pracownika `off` |
| nowe hasło | `password` | od 8 do 128 znaków | `new-password` |
| dotychczasowe hasło | `currentPassword` | do 128 znaków | `current-password` |
| tytuł, autor | `title`, `author` | do 200 znaków | |

Wszystkie pola są wymagane, a hasła zasłonięte. Po udanej czynności formularz się czyści.

## Lewa kolumna

| Karta | Kto widzi | Co w niej jest |
|---|---|---|
| nagłówek z `PAGES`, na przykład „Logowanie klienta” | niezalogowany | pola „Login” i „Hasło”, przycisk „Zaloguj”. Dla bibliotekarza podpowiedź „Konto bibliotekarza zakłada admin.”, a dla admina „Login i hasło pierwszego admina są w pliku appsettings.Development.json.” |
| „Nie masz konta?” | niezalogowany na stronie klienta | pola „Nowy login” i „Nowe hasło”, przycisk „Załóż konto”, podpowiedź „Hasło: co najmniej 8 znaków. Najlepsze są trzy przypadkowe słowa.” |
| „Moje książki: {ile} z {limit}” | klient | tabela „Tytuł”, „Autor”, „Co zrobić?” z przyciskiem „Oddaj”. Pusta: „Nie masz teraz żadnej książki. Wybierz coś z listy poniżej.” Pełna: „Limit wyczerpany. Oddaj jakąś książkę albo poproś admina o wyższy status.” |
| „Klienci i ich książki” | bibliotekarz | tabela „Klient”, „Status” (lista wyboru z podpisem „Status: {login}”), „Wypożyczone książki” (tytuły albo „–”). Pusta: „Nie ma jeszcze żadnego klienta. Klienci sami zakładają sobie konta.” |
| „Dodaj książkę” | bibliotekarz | pola „Tytuł” i „Autor”, przycisk „Dodaj” |
| „Książki w bibliotece” | klient, bibliotekarz | tabela „Tytuł”, „Autor”, według tytułu. Klient ma też kolumnę „Co zrobić?” z przyciskiem „Wypożycz” albo napisem „masz ją”. |
| „Konta” | admin | tabela „Login”, „Rola i status” (nazwa roli, a przy kliencie także lista wyboru statusu), „Co zrobić?” z przyciskiem „Usuń” przy pracownikach. Po pierwszym kliknięciu przycisk pyta „Na pewno usunąć?” |
| „Dodaj pracownika” | admin | lista „Rola” (bibliotekarz, admin), pola „Login” i „Hasło”, przycisk „Dodaj” |
| „Ustaw komuś nowe hasło” | admin | lista „Konto” („wybierz konto”, potem „{login} ({rola})” bez własnego), pole „Nowe hasło”, przycisk „Ustaw hasło” |
| „Moje hasło” | każdy zalogowany | pola „Dotychczasowe” i „Nowe”, przycisk „Zmień hasło” |

## Prawa kolumna

**„Twój JWT”** (tylko po zalogowaniu), po kolei:

1. „JWT to bilet wstępu. Strona pokazuje go serwerowi przy każdym żądaniu.”
2. „Ważny jeszcze: {sekundy} s” i pasek, który maleje.
3. Pole wyboru „Odświeżaj sam, gdy straci ważność”, na początku zaznaczone.
4. Przycisk „Odśwież teraz”.
5. „Wyłącz odświeżanie, poczekaj, aż JWT straci ważność, i kliknij cokolwiek. W dzienniku zobaczysz kod 401, potem odświeżenie i drugą próbę.”
6. Cały JWT. Trzy części mają trzy kolory.
7. „Co jest napisane na bilecie”: tabela „Nazwa”, „Wartość”, „Co znaczy” z [objaśnieniami](../data-model.md#objaśnienia-napisów-claim_meanings). Czas jest pokazany jako godzina.

**„Co się dzieje”** (zawsze): podpowiedź „Liczba po strzałce to odpowiedź serwera: 200, 201 i 204 znaczą „udało się”, 401 „pokaż ważny bilet”, 403 „twoja rola na to nie pozwala”, a 409 „to się kłóci z zasadami”.” i lista zdarzeń z godziną, najnowsze na górze.

## Wiadomości

| Po czym | Tekst |
|---|---|
| zalogowaniu | „Zalogowano.” |
| założeniu konta | „Konto założone. Zalogowano.” |
| wylogowaniu | „Wylogowano. Ani JWT, ani refresh token już nie działają.” |
| zmianie własnego hasła | „Hasło zmienione. Zaloguj się nowym hasłem.” |
| wypożyczeniu i oddaniu | „Wypożyczono: {tytuł}.” i „Oddano: {tytuł}.” |
| dodaniu książki | „Książka dodana.” |
| zmianie statusu | „{login}: nowy status to {status}. Klient zobaczy go, gdy odświeży się jego JWT.” |
| dodaniu i skasowaniu pracownika | „Konto pracownika dodane.” i „Konto {login} usunięte.” |
| ustawieniu komuś hasła | „Hasło zmienione. Ten użytkownik musi zalogować się od nowa.” |
| nowym JWT z innym statusem | „Nowy JWT przyniósł zmianę statusu: {stary} → {nowy}.” (także w dzienniku) |
| końcu sesji | „Sesja się skończyła. Zaloguj się ponownie.” |
| braku serwera | „Serwer nie odpowiada. Sprawdź, czy program działa.” |
| błędzie z serwera | tekst z pola `detail`, a przy błędach pól wszystkie ich teksty po kolei |

Bez JavaScriptu widać tylko: „Ta strona potrzebuje JavaScriptu. Włącz go w ustawieniach przeglądarki.”

## Zdarzenia w dzienniku

- „{metoda} {adres} → {kod}” po każdym żądaniu
- „JWT stracił ważność.”
- „Refresh token wymieniony na nowy JWT i nowy refresh token.”
- „Nie ma ważnego refresh tokena, więc trzeba podać hasło.”
- „Serwer nie przyjął JWT. Proszę o nowy i spróbuję jeszcze raz.”

## Ikona

`favicon.svg`: zielony kwadrat z zaokrąglonymi rogami (kolor `#1d5b4f`, pole 32 na 32) i biała otwarta książka.
