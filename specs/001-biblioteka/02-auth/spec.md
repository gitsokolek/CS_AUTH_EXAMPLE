# Moduł 02: logowanie i tokeny (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Kod: `src/Biblioteka.Api/Auth`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [adresy API](contracts/api.md), [klasy i metody logowania](contracts/code-login.md), [klasy i metody tokenów](contracts/code-tokens.md)

Najważniejszy moduł. Sprawdza hasła, wydaje JWT na 15 sekund, wymienia refresh tokeny na nowe JWT i pilnuje, kto może wejść pod który adres. Opisuje [historie 1 i 2](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Życie jednej sesji

```text
logowanie ──► JWT nr 1 (15 s) + refresh token nr 1
                 │ JWT traci ważność
                 ▼
refresh token nr 1 ──► JWT nr 2 (15 s) + refresh token nr 2      (nr 1 już nie działa)
                 │
                 ▼
refresh token nr 2 ──► JWT nr 3 (15 s) + refresh token nr 3      … i tak najwyżej 30 minut od logowania

wylogowanie, zmiana hasła, skasowanie konta albo drugie użycie starego refresh tokena ──► koniec sesji od razu
```

## Wymagania (Requirements)

### Logowanie

- **FR-201**: Każda rola ma osobny adres logowania. Konto wpuszcza tylko adres jego roli.
- **FR-202**: Zły login, złe hasło i zła rola dają tę samą odpowiedź: kod 401 i „Zły login lub hasło.”. Odpowiedź trwa tyle samo, więc nie da się odgadnąć, jakie loginy istnieją.
- **FR-213**: Ponowne logowanie w tej samej przeglądarce kończy poprzednią sesję tej roli.
- **FR-218**: Z jednego komputera można w ciągu minuty zrobić tylko tyle prób, ile mówi ustawienie `LoginAttemptsPerMinute`. Wspólnie liczą się: trzy logowania, zakładanie konta i zmiana własnego hasła. Potem serwer odpowiada kodem 429 i mówi, ile sekund poczekać.

### JWT

- **FR-203**: JWT działa 15 sekund i ani chwili dłużej. Treść opisuje [model danych](data-model.md#jwt).
- **FR-204**: JWT wraca w treści odpowiedzi, a do następnych żądań dołącza się go w nagłówku `Authorization: Bearer`.
- **FR-205**: Serwer przyjmuje tylko JWT, w którym zgadzają się: podpis, metoda podpisu, rodzaj, wystawca, odbiorca, początek i koniec ważności, i którego sesja nadal trwa.
- **FR-219**: Każdy adres, który nie jest wyraźnie otwarty, wymaga ważnego JWT. Adresy z listą ról wymagają też właściwej roli.

### Refresh token

- **FR-206**: Refresh token wymienia się na nowy JWT i nowy refresh token. Każdy działa tylko raz.
- **FR-207**: Drugie użycie tego samego refresh tokena oznacza kopię, czyli możliwą kradzież. Serwer kończy całą sesję i zapisuje ostrzeżenie w dzienniku.
- **FR-208**: Sesja trwa najwyżej 30 minut od logowania. Odświeżanie jej nie przedłuża.
- **FR-209**: Przy odświeżaniu serwer czyta konto z bazy od nowa, więc nowy JWT ma aktualny status.
- **FR-210**: Refresh token podróżuje tylko w ciasteczku, którego nie widzą skrypty. Każda rola ma własne ciasteczko, więc w jednej przeglądarce mogą być zalogowane wszystkie trzy role naraz.
- **FR-211**: Odświeżyć JWT i wylogować można tylko z naszej strony albo z programu takiego jak Postman. Żądanie z cudzej strony dostaje kod 403.

### Koniec sesji

- **FR-212**: Po wylogowaniu od razu przestają działać i JWT, i refresh token. Wylogowanie kogoś, kto nie jest zalogowany, nie jest błędem.
- **FR-220**: Gdy ktoś loguje się starym hasłem dokładnie w chwili, w której hasło się zmienia albo konto znika, sesja nie powstaje. Odpowiedź jest taka jak przy złym haśle.

### Konto i hasło

- **FR-214**: Klient może sam założyć konto. Zawsze dostaje rolę `client` i status `bronze`, nawet gdy dopisze sobie coś innego. Login ma od 3 do 30 znaków: litery od a do z, cyfry, kropka, myślnik lub podkreślenie. Zajęty login daje kod 409.
- **FR-215**: Nowe hasło ma od 8 do 128 znaków i nie może być łatwe do zgadnięcia. Nie wymagamy wielkich liter, cyfr ani znaków specjalnych.
- **FR-216**: Każdy zalogowany może zmienić własne hasło, jeśli poda dotychczasowe. Zmiana kończy wszystkie jego sesje.
- **FR-217**: Hasła zapisujemy jako skróty PBKDF2-HMAC-SHA512 z losową solą i 220 000 powtórzeń.

## Przypadki brzegowe (Edge Cases)

- Kilka żądań przychodzi naraz z tym samym refresh tokenem: udaje się jednemu, a reszta kończy sesję, bo nie da się odróżnić jej od złodzieja. Strona zapobiega temu, ustawiając odświeżanie w kolejkę ([FR-608](../06-web-page/spec.md)).
- Refresh token jest zepsuty albo pochodzi od innej roli: zwykła odmowa 401, bez awarii.
- Program został uruchomiony od nowa: ma nowy klucz i pustą bazę, więc stare JWT i refresh tokeny nie działają.

## Po czym poznać sukces (Success Criteria)

- **SC-201**: JWT przyjęty w 14. sekundzie jest odrzucany w 15.
- **SC-202**: Osiem sposobów podrobienia JWT kończy się odmową.
- **SC-203**: Ani w bazie, ani w dzienniku nie ma hasła, JWT ani refresh tokena.

## Założenia (Assumptions)

- Czas w JWT jest zapisany w pełnych sekundach i zaokrąglony w dół. Bilet żyje więc naprawdę od 14 do 15 sekund.
