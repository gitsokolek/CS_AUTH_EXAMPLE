# Treść lekcji 4 „Wejście na stronę i logowanie” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Wstecz: [lekcja 3](lekcja-3.md) · Dalej: [lekcja 5](lekcja-5.md)

Pod kreską jest cała treść strony `docs/lekcja_4_logowanie.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md). Rysunki opisuje [kontrakt rysunków](rysunki.md).

---

Od tej lekcji oglądamy aplikację w działaniu. Najlepiej uruchom serwer według strony [Uruchamianie i wyłączanie](../../../../docs/uruchamianie_i_wyłączanie.html) i otwórz stronę klienta `https://localhost:7443`. Na stronie są dwie ramki, które pomogą ci w tych lekcjach. „Twój JWT” pokazuje bilet i odlicza jego czas. „Co się dzieje” to dziennik każdego żądania i każdej zmiany tokenów. Dzięki nim sprawdzisz, czy lekcja mówi prawdę.

**W tej lekcji:**

1. [Kto co robi z tokenami](#przypadki)
2. [Wejście na stronę](#wejscie)
3. [Udane logowanie](#udane)
4. [Nieudane logowanie](#nieudane)
5. [Gdzie przeczytać więcej](#wiecej)

<a id="przypadki"></a>
## Kto co robi z tokenami

[<img src="rysunki/przypadki_uzycia.svg" alt="Diagram przypadków użycia UML: klient, bibliotekarz i admin logują się, korzystają z API z JWT, odświeżają JWT i wylogowują się. Oszust próbuje zgadnąć hasło, podrobić JWT, użyć skradzionego kwitu i wysłać żądanie z cudzej strony." />](../../../../docs/rysunki/przypadki_uzycia.svg)

*Rysunek 1.* Przypadki użycia w języku UML. Ludzik to aktor, czyli ktoś, kto korzysta z aplikacji. Owal to przypadek użycia, czyli jedna rzecz, którą aktor chce zrobić. Czerwone owale to próby oszustwa, a przerywane strzałki mówią, który mechanizm je zatrzymuje. Kliknij rysunek, żeby zobaczyć go w pełnym rozmiarze.

Klient, bibliotekarz i admin robią z tokenami to samo. Różnią się tylko adresem logowania i tym, co wolno im potem zrobić z JWT. Każda rola ma własny adres logowania, na przykład `/api/auth/client/login`, i własne ciasteczko, na przykład `__Host-refresh-client`. Dlatego w jednej przeglądarce, w trzech kartach, możesz być naraz klientem, bibliotekarzem i adminem.

<a id="wejscie"></a>
## Wejście na stronę

[<img src="rysunki/wejscie_na_strone.svg" alt="Diagram BPMN w trzech torach: użytkownik, strona w przeglądarce i serwer. Strona najpierw próbuje odświeżyć JWT. Gdy się nie uda, pokazuje formularz logowania, a po złym haśle pokazuje błąd i czeka na nową próbę." />](../../../../docs/rysunki/wejscie_na_strone.svg)

*Rysunek 2.* Wejście na stronę i logowanie w języku BPMN, czyli w umownym języku rysunków, które pokazują kolejne czynności. Każdy tor to jeden uczestnik. Prostokąt to czynność, romb to pytanie z dwoma wyjściami, cienkie kółko to początek, a grube kółko to koniec.

1. **Pobranie strony.** Przeglądarka wysyła `GET /` i dostaje plik `index.html`, a potem style i skrypty. Wydaje je [`Hosting/ServerPipeline.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/ServerPipeline.cs), klasa `ServerPipeline`, metoda `UseWebPage`. Do tych plików nie trzeba JWT, bo serwer wydaje je, zanim strażnik zacznie sprawdzać bilety.
2. **Start strony.** Plik [`js/app.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/app.js), funkcja `createLibrary`, metoda `init`, odczytuje rolę z adresu: `?rola=klient`, `?rola=bibliotekarz` albo `?rola=admin`, a bez dopisku wybiera klienta. Tworzy obiekt klasy `Session` z pliku [`js/session.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/session.js) i włącza zegar, który cztery razy na sekundę woła metodę `tick`.
3. **Próba powrotu do sesji.** Ta sama metoda `init` woła `session.refresh()`. JWT leżał tylko w pamięci strony, więc znika przy każdym jej odświeżeniu, na przykład klawiszem F5. Kwit w ciasteczku zostaje. Jeśli więc sesja jeszcze trwa, strona dostanie nowy JWT bez pytania o hasło.
4. **Odpowiedź serwera.** Przy pierwszej wizycie ciasteczka nie ma. `AuthEndpoints`, metoda `RefreshAsync`, dostaje od `SessionService.RefreshAsync` odmowę, każe przeglądarce wyrzucić ciasteczko i odpowiada kodem 401 z wyjaśnieniem: „Nie da się odświeżyć JWT: refresh tokena brak, wygasł, był już użyty albo sesję zakończono. Zaloguj się ponownie.”.
5. **Formularz.** Klasa `Session` z pliku `js/session.js` zapisuje w dzienniku „Nie ma ważnego refresh tokena, więc trzeba podać hasło.” i woła swoją metodę `#forget`. Strona widzi, że nie ma JWT, więc pokazuje formularz logowania.

W narzędziach dla programisty, które otwiera klawisz F12, zobaczysz przy tym czerwony wpis z kodem 401. To nie błąd programu, tylko zwykła odpowiedź „nie znam cię”.

<a id="udane"></a>
## Udane logowanie

[<img src="rysunki/logowanie.svg" alt="Diagram sekwencji UML logowania: strona wysyła login i hasło, AuthEndpoints woła AccountService, PasswordService, SessionService i JwtIssuer, a odpowiedź niesie JWT w treści i refresh token w ciasteczku." />](../../../../docs/rysunki/logowanie.svg)

*Rysunek 3.* Udane logowanie w języku UML. Każda pionowa linia to jeden uczestnik, a czas płynie z góry na dół. Ciągła strzałka to wywołanie albo żądanie, a przerywana to odpowiedź.

1. **Wysłanie.** Formularz woła metodę `logIn` w `js/app.js`, a ta metodę `login` klasy `Session` z pliku `js/session.js`. Strona wysyła `POST /api/auth/client/login` z treścią `{"login": "…", "password": "…"}`. Połączenie jest szyfrowane, więc hasła nikt po drodze nie odczyta.
2. **Licznik prób.** Zanim serwer sprawdzi hasło, liczy próby z tego komputera ([`Hosting/LoginRateLimit.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/LoginRateLimit.cs), klasa `LoginRateLimit`). Opisuje go następna część lekcji.
3. **Sprawdzenie danych.** Rekord `Credentials` z pliku [`Auth/AuthContracts.cs`](../../../../docs/../src/Biblioteka.Api/Auth/AuthContracts.cs) wymaga loginu i hasła oraz ogranicza ich długość. Za długie albo puste pole daje kod 400, czyli „źle zbudowane żądanie”.
4. **Sprawdzenie hasła.** [`Auth/AuthEndpoints.cs`](../../../../docs/../src/Biblioteka.Api/Auth/AuthEndpoints.cs), metoda `LoginAsync`, woła [`Accounts/AccountService.cs`](../../../../docs/../src/Biblioteka.Api/Accounts/AccountService.cs), metodę `FindByPasswordAsync`. Ta szuka konta o tym loginie i tej roli, a [`Auth/PasswordService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/PasswordService.cs), metoda `IsCorrect`, porównuje hasło ze skrótem.
5. **Tokeny.** [`Auth/SessionService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SessionService.cs), metoda `StartAsync`, zapisuje nową sesję i robi kwit, a [`Auth/JwtIssuer.cs`](../../../../docs/../src/Biblioteka.Api/Auth/JwtIssuer.cs), metoda `Create`, robi bilet. `StartAsync` sprawdza jeszcze, czy w ułamku sekundy od sprawdzenia hasła nikt go nie zmienił. Jeśli zmienił, stare hasło sesji nie otworzy.
6. **Koniec starej sesji.** Jeśli w tej przeglądarce był już kwit tej roli, `LoginAsync` kończy jego sesję. Nowe ciasteczko i tak zastąpi stare, więc stara sesja tylko leżałaby w bazie.
7. **Odpowiedź.** Metoda `Send` odsyła kod 200, JWT w treści i kwit w nagłówku `Set-Cookie`, na przykład: `__Host-refresh-client=…; expires=…; path=/; secure; samesite=strict; httponly`. Odpowiedzi API mają nagłówek `Cache-Control: no-store`, więc przeglądarka nie zachowa ich kopii na dysku.
8. **Zapamiętanie.** Klasa `Session`, metoda `#remember`, chowa JWT w pamięci i przekazuje go metodzie `receive` w `js/app.js`. Ta rozcina JWT na trzy kolorowe części, odczytuje jego napisy funkcją `readClaims` z pliku [`js/jwt.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/jwt.js) i zaczyna odliczać 15 sekund. W lewym górnym rogu pojawia się status z biletu.
9. **Pierwsze dane.** Metoda `load` pobiera listy, na przykład `GET /api/books`. Każde żądanie idzie przez metodę `call` klasy `Session`, która dokłada nagłówek `Authorization: Bearer` z JWT. Serwer sprawdza bilet, a potem bierze z niego numer konta i status: [`Auth/CurrentUser.cs`](../../../../docs/../src/Biblioteka.Api/Auth/CurrentUser.cs), metody `GetAccountId` i `GetStatus`. Limit książek wynika więc ze statusu na bilecie, a nie z bazy.

<a id="nieudane"></a>
## Nieudane logowanie

Logowanie się nie udaje, gdy login nie istnieje, gdy hasło jest złe albo gdy dobre konto loguje się pod adresem innej roli, na przykład admin na stronie klienta. We wszystkich trzech przypadkach serwer odpowiada tak samo: kodem 401 i słowami „Zły login lub hasło.”.

- **Dlaczego tak samo?** Gdyby serwer mówił „nie ma takiego loginu”, zgadujący dowiedziałby się, jakie loginy istnieją, i zgadywałby już tylko hasła do nich.
- **Dlaczego tak samo długo?** Gdy konta nie ma, `PasswordService.IsCorrect` i tak liczy skrót, tylko z udawanym hasłem. Odpowiedź trwa wtedy tyle samo, więc nie zdradzi jej szybkość.
- **Co powstaje?** Nic: ani sesja, ani kwit, ani JWT. Starsza sesja z tej przeglądarki też zostaje, bo kończy ją dopiero udane logowanie.
- **Co zapisuje serwer?** Dziennik serwera, czyli napisy w oknie CMD z serwerem, dostaje wpis „Logowanie: rola Client, konto 7, udane: False”. Gdy loginu nie ma, zamiast numeru konta stoi „(null)”. Nigdy nie ma w nim hasła ani loginu, bo ktoś mógł wpisać hasło w złe pole.
- **Co robi strona?** Metoda `attempt` w `js/app.js` łapie błąd i pokazuje te słowa na czerwono. Pól nie czyści, więc łatwo poprawić literówkę.

### Za dużo prób

Z jednego komputera, rozpoznanego po adresie IP, czyli po numerze komputera w sieci, można zrobić w ciągu minuty tylko 10 prób, a na komputerze programisty 30. Liczą się razem: logowanie we wszystkich trzech rolach, zakładanie konta i zmiana własnego hasła. Następna próba dostaje kod 429 i słowa „Za dużo prób. Odczekaj chwilę i spróbuj ponownie.”, a nagłówek `Retry-After` podaje, ile sekund trzeba czekać. To jak bankomat, który po kilku złych kodach każe poczekać. Licznik dotyczy komputera, a nie konta, bo inaczej każdy mógłby zablokować cudze konto samymi pomyłkami. Liczbę prób ustawia `LoginAttemptsPerMinute` w pliku [`appsettings.json`](../../../../docs/../src/Biblioteka.Api/appsettings.json).

<a id="wiecej"></a>
## Gdzie przeczytać więcej

Strony są po angielsku, chyba że przy odnośniku jest napisane inaczej.

- [Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html) od OWASP: między innymi ta sama odpowiedź na zły login i złe hasło.
- [Ograniczanie liczby żądań w ASP.NET Core](https://learn.microsoft.com/pl-pl/aspnet/core/performance/rate-limit) w dokumentacji Microsoftu, po polsku.
- [Nagłówek Authorization](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Authorization) i [kod 401](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status/401) w MDN.

[← Lekcja 3](../../../../docs/lekcja_3_życie_tokenów.html) · Dalej: [Lekcja 5. Gdy JWT wygasa: odświeżanie →](../../../../docs/lekcja_5_odświeżanie.html)
