# Treść lekcji 3 „Wydawanie, odświeżanie i unieważnianie” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Wstecz: [lekcja 2](lekcja-2.md) · Dalej: [lekcja 4](lekcja-4.md)

Pod kreską jest cała treść strony `docs/lekcja_3_życie_tokenów.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md). Rysunki opisuje [kontrakt rysunków](rysunki.md).

---

Ta lekcja opisuje całe życie tokenów: jak powstają, jak się je odświeża i jak przestają działać. Przy każdym kroku podaje miejsce w kodzie. Co dokładnie dzieje się na ekranie, pokazują lekcje od 4 do 6.

**W tej lekcji:**

1. [Kto jest kim w kodzie](#mapa)
2. [Wydawanie tokenów](#wydawanie)
3. [Odświeżanie tokenów](#odswiezanie)
4. [Unieważnianie tokenów](#uniewaznianie)
5. [Gdzie przeczytać więcej](#wiecej)

<a id="mapa"></a>
## Kto jest kim w kodzie

[<img src="rysunki/mapa_klas.svg" alt="Mapa klas: po lewej przeglądarka z plikami app.js, session.js i jwt.js, po prawej serwer z klasami z folderów Auth, Accounts i Data. Strzałki pokazują, kto kogo woła." />](../../../../docs/rysunki/mapa_klas.svg)

*Rysunek 1.* Klasy, które zajmują się tokenami. Strzałka znaczy „woła” albo „wysyła żądanie”. Kliknij rysunek, żeby zobaczyć go w pełnym rozmiarze.

| Klasa | Plik | Co robi |
|---|---|---|
| `Session` | [`wwwroot/js/session.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/session.js) | w przeglądarce trzyma JWT w pamięci, dołącza go do żądań, odświeża go i wylogowuje |
| `createLibrary` | [`wwwroot/js/app.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/app.js) | funkcja, a nie klasa: w przeglądarce odlicza czas JWT, pokazuje jego napisy i uruchamia odświeżanie |
| `AuthEndpoints` | [`Auth/AuthEndpoints.cs`](../../../../docs/../src/Biblioteka.Api/Auth/AuthEndpoints.cs) | adresy logowania, odświeżania i wylogowania |
| `AccountService` | [`Accounts/AccountService.cs`](../../../../docs/../src/Biblioteka.Api/Accounts/AccountService.cs) | szuka konta i sprawdza hasło, a przy zmianie hasła i kasowaniu konta kończy sesje |
| `PasswordService` | [`Auth/PasswordService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/PasswordService.cs) | liczy i porównuje skróty haseł |
| `SessionService` | [`Auth/SessionService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SessionService.cs) | zaczyna, odświeża i kończy sesje oraz robi refresh tokeny |
| `JwtIssuer` | [`Auth/JwtIssuer.cs`](../../../../docs/../src/Biblioteka.Api/Auth/JwtIssuer.cs) | robi i podpisuje JWT |
| `RefreshCookie` | [`Auth/RefreshCookie.cs`](../../../../docs/../src/Biblioteka.Api/Auth/RefreshCookie.cs) | zapisuje, czyta i kasuje ciasteczko z refresh tokenem |
| `TokensSetup` | [`Auth/TokensSetup.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokensSetup.cs) | losuje klucz i mówi strażnikowi, jaki JWT jest ważny |
| `EndedSessions` | [`Auth/EndedSessions.cs`](../../../../docs/../src/Biblioteka.Api/Auth/EndedSessions.cs) | lista zakończonych sesji, przy której strażnik sprawdza każdy JWT |
| `SameOriginFilter` | [`Auth/SameOriginFilter.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SameOriginFilter.cs) | odrzuca odświeżanie i wylogowanie wysłane z cudzej strony |
| `CurrentUser` | [`Auth/CurrentUser.cs`](../../../../docs/../src/Biblioteka.Api/Auth/CurrentUser.cs) | odczytuje z JWT numer konta, status i numer sesji |
| `Session` | [`Data/Session.cs`](../../../../docs/../src/Biblioteka.Api/Data/Session.cs) | jeden wiersz tabeli `Sessions` w bazie, czyli jedna sesja |

> Uwaga: są dwie klasy o nazwie `Session`. Ta z pliku `js/session.js` działa w przeglądarce i pilnuje JWT. Ta z pliku `Data/Session.cs` działa na serwerze i jest wierszem w bazie danych. W lekcjach zawsze podaję plik, żeby ich nie pomylić.

Strażnik to część programu, która przy każdym żądaniu sprawdza bilet i rolę. W naszym kodzie nie ma go jako osobnej klasy, bo to gotowa część ASP.NET Core z pakietu `Microsoft.AspNetCore.Authentication.JwtBearer`. Nasz kod mówi mu tylko, co ma sprawdzać (`TokensSetup`, metoda `ConfigureJwt`), a plik [`Program.cs`](../../../../docs/../src/Biblioteka.Api/Program.cs) włącza go poleceniami `UseAuthentication` i `UseAuthorization`.

<a id="wydawanie"></a>
## Wydawanie tokenów

Tokeny dostaje tylko ktoś, o kim serwer wie na pewno, kim jest, czyli po dobrym loginie i haśle. Wydawanie ma pięć kroków:

1. **Sprawdzenie hasła.** `AccountService`, metoda `FindByPasswordAsync`, szuka konta po loginie i roli, a `PasswordService`, metoda `IsCorrect`, porównuje hasło ze skrótem z bazy. W bazie nie ma haseł, tylko ich skróty z solą, czyli z losowym dodatkiem. Skrót liczy się przepisem PBKDF2-HMAC-SHA512 powtórzonym 220 000 razy. Powtórzenia celowo spowalniają liczenie, żeby złodziej bazy nie mógł szybko sprawdzać milionów haseł.
2. **Początek sesji.** `SessionService`, metoda `StartAsync`, losuje numer sesji i robi refresh token (metoda `CreateRefreshToken`): numer sesji, kropka i 32 bajty z bezpiecznego losowania, czyli z klasy `RandomNumberGenerator`. Potem zapisuje w tabeli `Sessions` wiersz: numer sesji, numer konta, skrót refresh tokena (SHA-256, metoda `Hash`) i koniec sesji, czyli teraz plus 30 minut. Samego refresh tokena serwer nie zapisuje nigdzie. Skrót wystarczy, żeby poznać prawdziwy kwit, ale złodziej bazy nie zrobi z niego kwitu.
3. **Zrobienie JWT.** `JwtIssuer`, metoda `Create`, wpisuje napisy z konta i numer sesji, ustawia czas (od teraz do teraz plus 15 sekund) i podpisuje bilet kluczem. Gotowy tekst składa klasa `JsonWebTokenHandler` z biblioteki Microsoftu.
4. **Wysłanie.** `AuthEndpoints`, metoda `Send`, wkłada refresh token do ciasteczka (`RefreshCookie`, metoda `Write`), a JWT do treści odpowiedzi. Treść to rekord `TokenResponse` z pliku [`Auth/AuthContracts.cs`](../../../../docs/../src/Biblioteka.Api/Auth/AuthContracts.cs): pola `accessToken` i `expiresInSeconds`.
5. **Przechowanie.** Klasa `Session` z pliku `js/session.js`, metoda `#remember`, zapisuje JWT w prywatnym polu `#token`, czyli tylko w pamięci strony. Nie w `localStorage`, czyli w pamięci przeglądarki dla stron, bo stamtąd odczyta go każdy skrypt. Ciasteczko z refresh tokenem przeglądarka chowa sama, a strona nigdy go nie widzi.

<a id="odswiezanie"></a>
## Odświeżanie tokenów

Gdy JWT przestaje działać, strona wymienia kwit na nowy bilet. Odświeżanie ma sześć kroków:

1. **Kiedy.** Strona liczy czas od dostania JWT i po 15 sekundach prosi o nowy. Prosi też wtedy, gdy serwer odpowie na zwykłe żądanie kodem 401, a po odświeżeniu powtarza to żądanie jeden raz.
2. **Jak.** Strona wysyła `POST /api/auth/{rola}/refresh` bez treści, a w miejscu `{rola}` stoi `client`, `librarian` albo `admin`. Przeglądarka sama dołącza ciasteczko z kwitem.
3. **Sprawdzenie.** `SessionService`, metoda `RefreshAsync`, czyta numer sesji z kwitu i szuka w bazie sesji o tym numerze, należącej do konta tej roli. Gdy sesji nie ma albo minęło już 30 minut, odmawia.
4. **Rotacja.** Serwer robi nowy kwit i jednym poleceniem bazy danych wpisuje jego skrót w miejsce starego, ale tylko wtedy, gdy w wierszu wciąż jest skrót kwitu, który właśnie przyszedł. Gdy dwa żądania przyjdą z tym samym kwitem w tej samej chwili, uda się tylko jedno.
5. **Wykrycie kopii.** Jeśli podmiana się nie udała, kwit był już zużyty, więc ktoś ma jego kopię. Serwer kończy wtedy całą sesję. Dokładniej opisuje to lekcja 6.
6. **Nowy JWT.** Bilet powstaje z danych konta świeżo przeczytanych z bazy, więc ma aktualną rolę i status. Dlatego nowy status, który nadał admin albo bibliotekarz, klient widzi najpóźniej po 15 sekundach. Koniec sesji się nie zmienia.

[<img src="rysunki/os_czasu_sesji.svg" alt="Oś czasu jednej sesji: logowanie, potem co 15 sekund nowy JWT i nowy refresh token, a po 30 minutach koniec sesji i ponowne logowanie." />](../../../../docs/rysunki/os_czasu_sesji.svg)

*Rysunek 2.* Oś czasu jednej sesji. Każdy kwit działa raz, a każdy bilet 15 sekund. Sesja kończy się najpóźniej 30 minut po zalogowaniu.

<a id="uniewaznianie"></a>
## Unieważnianie tokenów

Kwit łatwo unieważnić, bo serwer ma go zapisanego w bazie. Z biletem jest trudniej: raz podpisany JWT zostaje prawdziwy aż do godziny `exp`. Dlatego aplikacja używa czterech sposobów naraz:

1. **Krótkie życie JWT.** Bilet sam przestaje działać po 15 sekundach.
2. **Skasowanie wiersza sesji.** `SessionService` ma dwie metody `EndAsync`. Publiczna odczytuje numer sesji z kwitu i woła prywatną, a ta kasuje wiersz z tabeli `Sessions` poleceniem `ExecuteDeleteAsync`. Od tej chwili kwit nic nie znaczy.
3. **Lista zakończonych sesji.** Ta sama prywatna metoda wpisuje numer sesji do `EndedSessions` na 15 sekund, czyli dokładnie na tyle, ile może jeszcze żyć wydany wcześniej JWT. Strażnik po sprawdzeniu podpisu patrzy na tę listę (`TokensSetup`, zdarzenie `OnTokenValidated`, czyli miejsce, w którym strażnik woła nasz kod) i odrzuca bilet zakończonej sesji. Lista leży w pamięci serwera, więc to sprawdzenie jest bardzo szybkie.
4. **Wyrzucenie tokenów z przeglądarki.** Serwer każe skasować ciasteczko (`RefreshCookie`, metoda `Delete`), a strona zapomina JWT (`Session`, metoda `#forget`).

### Kiedy sesja się kończy

| Zdarzenie | Co robi kod |
|---|---|
| wylogowanie | `AuthEndpoints.LogoutAsync` woła `SessionService.EndAsync` i `RefreshCookie.Delete` |
| ponowne logowanie w tej samej przeglądarce i roli | `AuthEndpoints.LoginAsync` kończy starszą sesję, której kwit był w ciasteczku |
| zmiana hasła, własna albo przez admina | `AccountService.SetPasswordAsync` woła `SessionService.EndAllAsync`, która kończy wszystkie sesje konta |
| skasowanie konta | `AccountService.DeleteAsync` woła `SessionService.EndAllAsync` |
| drugie użycie tego samego kwitu | `SessionService.RefreshAsync` woła `EndAsync` |
| minęło 30 minut | przeglądarka wyrzuca ciasteczko, a `SessionService.RefreshAsync` odrzuca kwity tej sesji. Gdy ktoś pokaże zachowaną kopię kwitu, kasuje też wiersz sesji. Ostatni JWT działa do swojego `exp` |
| ponowne uruchomienie serwera | nowy klucz psuje podpisy starych JWT, a baza w pamięci jest pusta, więc stare kwity nie mają sesji |

Zmiana statusu klienta sesji nie kończy, i to celowo. Nowy status przychodzi z następnym biletem, bo właśnie to ma pokazać ta aplikacja (wymaganie 4.5).

[<img src="rysunki/stany_sesji.svg" alt="Diagram stanów UML sesji: po zalogowaniu sesja jest aktywna, a każde odświeżenie zostawia ją aktywną z nowym kwitem. Pięć zdarzeń kończy ją od razu. Po 30 minutach sesja jest przeterminowana, a ponowne uruchomienie serwera usuwa wszystko." />](../../../../docs/rysunki/stany_sesji.svg)

*Rysunek 3.* Stany sesji w języku UML, czyli w umownym języku rysunków, którego używają programiści. Zaokrąglony prostokąt to stan, czarne kółko to początek, a kółko z obwódką to koniec.

<a id="wiecej"></a>
## Gdzie przeczytać więcej

Strony są po angielsku, chyba że przy odnośniku jest napisane inaczej.

- [RFC 9700, część 4.14](https://www.rfc-editor.org/rfc/rfc9700.html#section-4.14): jak chronić refresh tokeny, w tym rotacja i wykrywanie kopii.
- [Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html) i [Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html) od OWASP, czyli organizacji, która spisuje zasady bezpiecznego programowania.
- [Uwierzytelnianie tokenem JWT w ASP.NET Core](https://learn.microsoft.com/pl-pl/aspnet/core/security/authentication/configure-jwt-bearer-authentication) w dokumentacji Microsoftu, po polsku.
- [Bezpieczne losowanie](https://learn.microsoft.com/pl-pl/dotnet/api/system.security.cryptography.randomnumbergenerator) i [zmiany w bazie jednym poleceniem](https://learn.microsoft.com/pl-pl/ef/core/saving/execute-insert-update-delete) w dokumentacji Microsoftu, po polsku.

[← Lekcja 2](../../../../docs/lekcja_2_po_co_tokeny.html) · Dalej: [Lekcja 4. Wejście na stronę i logowanie →](../../../../docs/lekcja_4_logowanie.html)
