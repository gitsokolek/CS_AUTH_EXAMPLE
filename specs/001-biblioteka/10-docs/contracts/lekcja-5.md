# Treść lekcji 5 „Gdy JWT wygasa: odświeżanie” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Wstecz: [lekcja 4](lekcja-4.md) · Dalej: [lekcja 6](lekcja-6.md)

Pod kreską jest cała treść strony `docs/lekcja_5_odświeżanie.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md). Rysunek opisuje [kontrakt rysunków](rysunki.md).

---

Jesteś zalogowany, a JWT działa 15 sekund. Ta lekcja pokazuje, co dzieje się, gdy ten czas mija: jak strona i serwer zauważają koniec biletu i gdzie, kiedy i jak powstaje nowy.

**W tej lekcji:**

1. [Wygasanie JWT na stronie](#strona)
2. [Wygasanie JWT na serwerze](#serwer)
3. [Kiedy strona prosi o nowy JWT](#kiedy)
4. [Odświeżanie w przeglądarce](#przegladarka)
5. [Odświeżanie na serwerze](#odswiezanie)
6. [Wypróbuj sam](#sprobuj)
7. [Gdzie przeczytać więcej](#wiecej)

<a id="strona"></a>
## Wygasanie JWT na stronie

Gdy strona dostaje JWT, metoda `receive` w pliku [`js/app.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/app.js) zapisuje, o której godzinie bilet się skończy: teraz plus tyle sekund, ile podał serwer w polu `expiresInSeconds`. Strona liczy czas od chwili, w której dostała bilet, a nie z napisu `exp`. Zegar w komputerze użytkownika może się trochę spieszyć albo spóźniać względem zegara serwera, a tak ta różnica nie ma znaczenia.

Zegar ustawiony w metodzie `init` woła cztery razy na sekundę metodę `tick`. Ta liczy, ile sekund zostało, zaokrąglając w górę, i pokazuje je w ramce „Twój JWT” razem z paskiem postępu. Gdy zostaje zero sekund, zapisuje w dzienniku „JWT stracił ważność.”. Jeśli zaznaczone jest pole „Odświeżaj sam, gdy straci ważność”, woła metodę `renew`.

<a id="serwer"></a>
## Wygasanie JWT na serwerze

Strona tylko pomaga. Naprawdę o ważności biletu decyduje serwer, przy każdym żądaniu. Strażnik porównuje czas z napisami `nbf` i `exp` w metodzie `IsWithin` z pliku [`Auth/TokensSetup.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokensSetup.cs). Bilet jest ważny, gdy `nbf` ≤ teraz < `exp`. Brak któregoś z tych napisów też oznacza odmowę.

Gotowy strażnik ASP.NET Core dodaje 5 minut tolerancji na różnice zegarów. Bilet na 15 sekund działałby wtedy 5 minut i 15 sekund. Dlatego `TokensSetup`, metoda `ConfigureJwt`, podmienia gotowe sprawdzanie czasu na własne (`LifetimeValidator`). Czas w JWT jest zapisany w pełnych sekundach, zaokrąglony w dół, więc bilet żyje naprawdę od 14 do 15 sekund. Test `JwtWorksForFifteenSeconds` z pliku [`JwtTests.cs`](../../../../docs/../tests/Biblioteka.Tests/Auth/JwtTests.cs) sprawdza, że w 14. sekundzie bilet działa, a w 15. już nie.

Po czasie serwer odpowiada kodem 401, wyjaśnieniem „Brakuje ważnego JWT. Zaloguj się albo odśwież token.” i nagłówkiem `WWW-Authenticate`, który zaczyna się od `Bearer error="invalid_token"`, a dalej po angielsku podaje powód. To koniec tylko biletu. Sesja trwa dalej, więc kwit nadal działa.

<a id="kiedy"></a>
## Kiedy strona prosi o nowy JWT

| Kiedy | Co woła | Gdzie |
|---|---|---|
| po otwarciu strony | `refresh` | `init` w `js/app.js` |
| gdy minie 15 sekund, a pole „Odświeżaj sam” jest zaznaczone | `renew`, a ona `refresh` | `tick` w `js/app.js` |
| po kliknięciu „Odśwież teraz” | `renew`, a ona `refresh` | `js/app.js` |
| gdy serwer odpowie kodem 401 na zwykłe żądanie | `refresh`, a potem to samo żądanie jeszcze raz | `call` w `js/session.js` |

Ostatni wiersz jest siatką bezpieczeństwa. Żądanie wysłane w ostatniej chwili życia biletu może dotrzeć do serwera, gdy bilet już nie działa. Wtedy metoda `call` zapisuje w dzienniku „Serwer nie przyjął JWT. Proszę o nowy i spróbuję jeszcze raz.”, odświeża bilet i powtarza żądanie jeden raz. Gdy odświeżenie się nie uda, zgłasza błąd „Sesja się skończyła. Zaloguj się ponownie.”.

<a id="przegladarka"></a>
## Odświeżanie w przeglądarce

Wymianą kwitu zajmuje się klasa `Session` z pliku [`js/session.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/session.js), metoda `refresh`:

1. **Kolejka.** Metoda zajmuje zamek o nazwie `refresh-client` (albo innej roli) przez `navigator.locks`, czyli przez wbudowany w przeglądarkę mechanizm, który pozwala tylko jednej karcie naraz zrobić daną rzecz. Kwit działa tylko raz. Gdyby dwie karty oddały ten sam kwit w tej samej chwili, serwer uznałby drugą za złodzieja i zakończył sesję. Z zamkiem druga karta czeka, a potem oddaje już nowy kwit, bo ciasteczko jest wspólne dla wszystkich kart.
2. **Sprawdzenie.** Po wejściu do kolejki metoda patrzy, czy w tej karcie bilet nie zmienił się w czasie czekania. Jeśli zmienił, nie wymienia kwitu drugi raz.
3. **Żądanie.** Strona wysyła `POST /api/auth/client/refresh` bez treści i bez JWT. Kwit w ciasteczku dołącza sama przeglądarka. Skrypt strony nie może go nawet przeczytać, bo ciasteczko ma cechę `HttpOnly`.
4. **Sukces.** Dziennik dostaje wpis „Refresh token wymieniony na nowy JWT i nowy refresh token.”, a metoda `#remember` chowa nowy JWT. Metoda `receive` w `js/app.js` porównuje stary i nowy status. Gdy się różnią, pokazuje na przykład „Nowy JWT przyniósł zmianę statusu: bronze → gold.”. Gdy odświeżenie uruchomił zegar, przycisk albo otwarcie strony, strona pobiera potem listy od nowa (metoda `load`), bo z nowym statusem może się zmienić limit książek.
5. **Porażka.** Dziennik dostaje wpis „Nie ma ważnego refresh tokena, więc trzeba podać hasło.”, metoda `#forget` zapomina JWT, a strona pokazuje formularz logowania.

<a id="odswiezanie"></a>
## Odświeżanie na serwerze

[<img src="rysunki/odswiezanie.svg" alt="Diagram sekwencji UML odświeżania: strona wysyła kwit w ciasteczku, SameOriginFilter sprawdza pochodzenie żądania, SessionService szuka sesji i jednym poleceniem podmienia skrót kwitu. Gdy kwit był aktualny, powstaje nowy JWT i nowy kwit. Gdy był już zużyty, sesja się kończy." />](../../../../docs/rysunki/odswiezanie.svg)

*Rysunek 1.* Odświeżanie w języku UML. Ramka „alt” pokazuje dwie możliwości: górna część dzieje się, gdy warunek w nawiasie jest spełniony, a dolna w przeciwnym razie. Kliknij rysunek, żeby zobaczyć go w pełnym rozmiarze.

1. **Pochodzenie żądania.** [`Auth/SameOriginFilter.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SameOriginFilter.cs), klasa `SameOriginFilter`, sprawdza, czy żądanie przyszło z naszej strony. Żądanie z cudzej strony dostaje kod 403. Dlaczego, wyjaśnia lekcja 6.
2. **Odczytanie kwitu.** [`Auth/AuthEndpoints.cs`](../../../../docs/../src/Biblioteka.Api/Auth/AuthEndpoints.cs), metoda `RefreshAsync`, czyta kwit z ciasteczka (`RefreshCookie`, metoda `Read`) i przekazuje go do [`Auth/SessionService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SessionService.cs), metody `RefreshAsync`.
3. **Numer sesji.** Metoda `TryReadSessionId` bierze z kwitu to, co stoi przed kropką, i sprawdza, czy wygląda jak numer sesji.
4. **Sesja w bazie.** `RefreshAsync` szuka w tabeli `Sessions` sesji o tym numerze, należącej do konta tej roli. Od razu dołącza dane konta, bo z nich powstanie nowy bilet. Gdy sesji nie ma, odmawia. Gdy minęło 30 minut, kasuje ją i też odmawia.
5. **Podmiana kwitu.** Robi nowy kwit, liczy skróty starego i nowego, a potem jednym poleceniem bazy danych (`ExecuteUpdateAsync`) wpisuje nowy skrót, ale tylko tam, gdzie wciąż stoi skrót starego kwitu. Baza mówi, ile wierszy zmieniła.
6. **Zero zmienionych wierszy.** Kwit był już zużyty, więc ktoś ma jego kopię. Serwer zapisuje w dzienniku ostrzeżenie „Refresh token użyty drugi raz. Kończę sesję konta …” i kończy sesję.
7. **Jeden zmieniony wiersz.** Metoda `Issue` woła `JwtIssuer.Create` z danymi konta świeżo przeczytanymi z bazy. Nowy bilet ma ten sam `sid`, `sub` i `name`, nowy `jti`, nowy czas i aktualną rolę oraz status. Koniec sesji zostaje ten sam.
8. **Odpowiedź.** Przy sukcesie metoda `Send` odsyła kod 200, nowy JWT w treści i nowy kwit w ciasteczku z tą samą datą końca. Przy porażce `RefreshCookie.Delete` każe wyrzucić ciasteczko, a odpowiedź ma kod 401.

<a id="sprobuj"></a>
## Wypróbuj sam

1. Zaloguj się jako klient i patrz na dziennik. Co 15 sekund pojawiają się po kolei: „JWT stracił ważność.”, `POST /api/auth/client/refresh → 200`, „Refresh token wymieniony na nowy JWT i nowy refresh token.” i pobranie list.
2. Odznacz „Odświeżaj sam, gdy straci ważność”, poczekaj do zera i kliknij na przykład „Wypożycz”. W dzienniku zobaczysz kod 401, prośbę o nowy JWT i powtórzone żądanie.
3. W drugiej karcie otwórz `https://localhost:7443/?rola=admin`, zaloguj się jako admin i zmień klientowi status. W karcie klienta nowy status pojawi się w lewym górnym rogu najpóźniej po 15 sekundach, bez ponownego logowania.
4. Kolekcje Postmana robią to samo skryptem, który odświeża przeterminowany JWT przed każdym żądaniem. Opisuje to strona [Kolekcje Postmana](../../../../docs/kolekcje_postman.html).

<a id="wiecej"></a>
## Gdzie przeczytać więcej

Strony są po angielsku, chyba że przy odnośniku jest napisane inaczej.

- [TokenValidationParameters](https://learn.microsoft.com/pl-pl/dotnet/api/microsoft.identitymodel.tokens.tokenvalidationparameters), czyli ustawienia strażnika, w dokumentacji Microsoftu, po polsku.
- [Web Locks API](https://developer.mozilla.org/en-US/docs/Web/API/Web_Locks_API), czyli zamki w przeglądarce, i [Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API), czyli wysyłanie żądań ze skryptu, w MDN.
- [RFC 6750](https://www.rfc-editor.org/rfc/rfc6750.html): jak pokazuje się bilet na okaziciela w nagłówku `Authorization` i co znaczy `WWW-Authenticate`.

[← Lekcja 4](../../../../docs/lekcja_4_logowanie.html) · Dalej: [Lekcja 6. Podróbki, kradzieże i unieważnianie →](../../../../docs/lekcja_6_podróbki.html)
