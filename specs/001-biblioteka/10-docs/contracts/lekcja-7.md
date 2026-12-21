# Treść lekcji 7 „Zbuduj podobną aplikację” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Wstecz: [lekcja 6](lekcja-6.md) · Dalej: [lekcja 8](lekcja-8.md)

Pod kreską jest cała treść strony `docs/lekcja_7_zbuduj_sam.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md).

---

Znasz już tokeny od środka. Ta lekcja to przepis na własną aplikację w C# z logowaniem przez JWT i refresh tokeny, na przykład na wypożyczalnię kaset wideo albo sklep internetowy. Każdy krok mówi, co zrobić, po co i gdzie w Bibliotece jest gotowe rozwiązanie. Otwieraj podane pliki: każda linijka ma tam komentarz po polsku.

**W tej lekcji:**

1. [Co się zmienia, a co zostaje](#zamiana)
2. [Zacznij od listy wymagań](#wymagania)
3. [Serwer krok po kroku](#serwer)
4. [Strona krok po kroku](#strona)
5. [Jak sprawdzić, że działa](#sprawdz)
6. [Gdzie przeczytać więcej](#wiecej)

<a id="zamiana"></a>
## Co się zmienia, a co zostaje

| Biblioteka | Wypożyczalnia kaset albo sklep internetowy |
|---|---|
| książka | kaseta albo produkt |
| wypożyczenie | wypożyczenie kasety albo zamówienie |
| klient, bibliotekarz, admin | klient, pracownik, admin albo klient, sprzedawca, admin |
| status klienta i limit książek | status klienta i limit kaset albo status klienta i rabat |

Zmieniają się nazwy, role i to, co wolno każdej roli. Część o tokenach zostaje prawie taka sama: konta, hasła, sesje, JWT, kwity i strażnik działają w każdej z tych aplikacji tak samo. Zmieniasz tylko napisy `Issuer` i `Audience`, na przykład na `wypozyczalnia` i `wypozyczalnia-api`.

<a id="wymagania"></a>
## Zacznij od listy wymagań

Zanim napiszesz pierwszą linijkę kodu, zapisz, co aplikacja ma robić: jakie są role, co wolno każdej z nich, jak długo działa JWT, a jak długo sesja. Ta aplikacja powstała z takiej listy: [wymagań projektu](../../../../docs/tokeny_jwt_-wymagania_projektu.html). Lista pozwala potem sprawdzić, czy niczego nie pominąłeś i czy nie dodałeś niczego zbędnego.

<a id="serwer"></a>
## Serwer krok po kroku

1. **Projekt.** Załóż pusty projekt ASP.NET Core poleceniem `dotnet new web`. Dodaj pakiety `Microsoft.AspNetCore.Authentication.JwtBearer`, czyli strażnika JWT, i `Microsoft.EntityFrameworkCore.Sqlite`, czyli bazę danych. Wersje pakietów tej aplikacji są w pliku [`Directory.Packages.props`](../../../../docs/../Directory.Packages.props). Jak uruchomić serwer i sprawić, żeby przeglądarka ufała jego certyfikatowi, mówi strona [Uruchamianie i wyłączanie](../../../../docs/uruchamianie_i_wyłączanie.html).
2. **Ustawienia.** Dodaj sekcję `Tokens` w pliku `appsettings.json` i klasę, która sprawdzi jej wartości przy starcie, jak [`Auth/TokenSettings.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokenSettings.cs). W prawdziwej aplikacji JWT żyje zwykle kilka minut. 15 sekund ma sens tylko do nauki.
3. **Tabele.** Potrzebne są dwie: konta z loginem, skrótem hasła, rolą i statusem ([`Data/Account.cs`](../../../../docs/../src/Biblioteka.Api/Data/Account.cs)) oraz sesje z numerem, kontem, skrótem kwitu i końcem sesji ([`Data/Session.cs`](../../../../docs/../src/Biblioteka.Api/Data/Session.cs)). Do nich dochodzą twoje własne, na przykład kasety i wypożyczenia. Całą bazę opisuje [`Data/LibraryDb.cs`](../../../../docs/../src/Biblioteka.Api/Data/LibraryDb.cs). Tabele zakłada przy starcie [`Data/DatabaseSetup.cs`](../../../../docs/../src/Biblioteka.Api/Data/DatabaseSetup.cs). Wkłada też do bazy pierwsze konto admina z sekcji `FirstAdmin` w pliku `appsettings.json`, bo bez niego nikt nie założyłby kont pracowników.
4. **Hasła.** Zapisuj tylko skróty z solą, liczone celowo wolno. Robi to klasa `PasswordHasher` z ASP.NET Core, ustawiona w metodzie `AddTokens`. Porównywanie haseł i udawane liczenie przy nieznanym loginie pokazuje [`Auth/PasswordService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/PasswordService.cs).
5. **Klucz i strażnik.** Wylosuj klucz z 32 bajtów i ustaw strażnika tak jak [`Auth/TokensSetup.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokensSetup.cs), metody `AddTokens` i `ConfigureJwt`: tylko metoda `HS256`, tylko typ `at+jwt`, twój wystawca i odbiorca, czas bez tolerancji, lista zakończonych sesji w `OnTokenValidated` i zasada „każdy adres wymaga zalogowania, chyba że powiesz inaczej” (`SetFallbackPolicy`). Ustawienie `MapInboundClaims = false` zostawia nazwy napisów takie, jak w JWT, na przykład `role`.
6. **JWT.** Napisz klasę, która robi bilet z danych konta i numeru sesji, jak [`Auth/JwtIssuer.cs`](../../../../docs/../src/Biblioteka.Api/Auth/JwtIssuer.cs), metoda `Create`. Na bilet wpisuj tylko to, czego serwer potrzebuje przy każdym żądaniu. Żadnych tajemnic.
7. **Sesje i kwity.** To najważniejsza klasa całego przepisu: [`Auth/SessionService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SessionService.cs). `StartAsync` zapisuje sesję i robi kwit, `RefreshAsync` wymienia kwit jednym poleceniem bazy z warunkiem „skrót wciąż ten sam”, a `EndAsync` i `EndAllAsync` kończą sesje. Do tego lista zakończonych sesji: [`Auth/EndedSessions.cs`](../../../../docs/../src/Biblioteka.Api/Auth/EndedSessions.cs).
8. **Ciasteczko.** Kwit wysyłaj w ciasteczku, którego nazwa zaczyna się od `__Host-`, z cechami `HttpOnly`, `Secure` i `SameSite=Strict`, ze ścieżką `/` i z datą końca sesji, jak [`Auth/RefreshCookie.cs`](../../../../docs/../src/Biblioteka.Api/Auth/RefreshCookie.cs).
9. **HTTPS.** Serwer słucha tylko pod adresem `https://` (plik [`Properties/launchSettings.json`](../../../../docs/../src/Biblioteka.Api/Properties/launchSettings.json)) i pozwala tylko na nowoczesne szyfrowanie: [`Hosting/ServerSetup.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/ServerSetup.cs), metoda `AddServer`. Do każdej odpowiedzi dokłada nagłówki bezpieczeństwa, w tym CSP: [`Hosting/ServerPipeline.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/ServerPipeline.cs), metoda `UseSecurityHeaders`.
10. **Adresy logowania.** Logowanie, odświeżanie i wylogowanie dla każdej roli są w [`Auth/AuthEndpoints.cs`](../../../../docs/../src/Biblioteka.Api/Auth/AuthEndpoints.cs). Logowanie ma licznik prób ([`Hosting/LoginRateLimit.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/LoginRateLimit.cs)) i jedną odpowiedź na każdy błąd. Odświeżanie i wylogowanie mają filtr `SameOriginFilter`. Tam są też zakładanie konta klienta i zmiana własnego hasła.
11. **Uprawnienia.** Każdy adres dostaje listę ról przez `RequireRole`, jak w [`Books/LoanEndpoints.cs`](../../../../docs/../src/Biblioteka.Api/Books/LoanEndpoints.cs). Numer konta i status bierz z JWT ([`Auth/CurrentUser.cs`](../../../../docs/../src/Biblioteka.Api/Auth/CurrentUser.cs)), nigdy z treści żądania. Inaczej klient wpisałby w żądanie cudzy numer konta albo lepszy status.
12. **Kończenie sesji.** Przy zmianie hasła i usunięciu konta zakończ wszystkie sesje tego konta, jak [`Accounts/AccountService.cs`](../../../../docs/../src/Biblioteka.Api/Accounts/AccountService.cs).
13. **Kolejność.** W pliku [`Program.cs`](../../../../docs/../src/Biblioteka.Api/Program.cs) kolejność ma znaczenie: najpierw dziennik, nagłówki bezpieczeństwa i pliki strony, potem `UseAuthentication`, licznik prób i `UseAuthorization`, a na końcu adresy. Strażnik musi stać przed adresami, które chroni.

<a id="strona"></a>
## Strona krok po kroku

1. **Jedna klasa do rozmów z serwerem**, jak `Session` w pliku [`js/session.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/session.js). Trzyma JWT w prywatnym polu i dokłada go w nagłówku `Authorization` (metoda `#send`). Po kodzie 401 raz odświeża bilet i powtarza żądanie (metoda `call`).
2. **Odświeżanie w kolejce.** Metoda `refresh` używa `navigator.locks`, żeby dwie karty nie oddały tego samego kwitu.
3. **Powrót do sesji.** Zaraz po otwarciu strony spróbuj odświeżyć JWT, jak metoda `init` w pliku [`js/app.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/app.js). Dzięki temu klawisz F5 nie wylogowuje.
4. **Wylogowanie.** Wyślij żądanie do `/logout`, a JWT zapomnij w części `finally`, czyli nawet wtedy, gdy serwer nie odpowie.
5. **Napisy z JWT tylko do pokazania.** Strona może je odczytać, jak [`js/jwt.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/jwt.js), ale nie sprawdzi podpisu, bo nie zna klucza. Decyzje podejmuje serwer.

Zegar, który w Bibliotece odświeża bilet zaraz po jego końcu, jest po to, żeby odświeżanie było widać. W twojej aplikacji wystarczy odświeżanie po kodzie 401 z punktu 1.

<a id="sprawdz"></a>
## Jak sprawdzić, że działa

Napisz testy, które zachowują się jak użytkownik i jak oszust. Wzory są w folderze [`tests/Biblioteka.Tests/Auth`](../../../../docs/../tests/Biblioteka.Tests/Auth):

- dobre hasło daje JWT i bezpieczne ciasteczko: `RefreshTokenIsHiddenInSafeCookie`;
- zły login i złe hasło dają tę samą odpowiedź: `WrongPasswordAndUnknownLoginGiveTheSameAnswer`;
- JWT działa 15 sekund i ani chwili dłużej: `JwtWorksForFifteenSeconds`;
- podróbki nie przechodzą: `ForgedJwtIsRejected`;
- kwit daje nowy JWT, a jego drugie użycie kończy sesję: `ExpiredJwtCanBeRefreshed` i `StolenRefreshTokenEndsTheSession`;
- wylogowanie zatrzymuje oba tokeny: `LogoutStopsBothTokensAtOnce`;
- za dużo prób daje kod 429: `TooManyAttemptsAreStopped`;
- żądanie z cudzej strony daje kod 403: `ForeignSiteIsBlocked`.

Testy nie czekają naprawdę 15 sekund. Serwer bierze czas z `TimeProvider`, a testy podmieniają go na zegar `FakeTimeProvider`, który przesuwają do przodu jednym poleceniem. Pokazuje to plik [`TestApp.cs`](../../../../docs/../tests/Biblioteka.Tests/Tools/TestApp.cs). Wszystkie testy uruchamia polecenie `dotnet test --solution CS_AUTH_EXAMPLE.slnx`.

<a id="wiecej"></a>
## Gdzie przeczytać więcej

- [Minimal API w ASP.NET Core](https://learn.microsoft.com/pl-pl/aspnet/core/fundamentals/minimal-apis), czyli sposób pisania adresów użyty w tej aplikacji. Po polsku.
- [JsonWebTokenHandler](https://learn.microsoft.com/pl-pl/dotnet/api/microsoft.identitymodel.jsonwebtokens.jsonwebtokenhandler), czyli klasa, która robi i sprawdza JWT. Po polsku.
- [OWASP ASVS](https://asvs.owasp.org/): lista wymagań dla bezpiecznych aplikacji. Po angielsku.

[← Lekcja 6](../../../../docs/lekcja_6_podróbki.html) · Dalej: [Lekcja 8. Częste błędy i sprawdzian →](../../../../docs/lekcja_8_sprawdzian.html)
