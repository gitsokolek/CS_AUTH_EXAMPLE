# Plan modułu 02: logowanie i tokeny (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · Klasy i metody: [tokeny](contracts/code-tokens.md), [logowanie i hasła](contracts/code-login.md)

## Streszczenie (Summary)

`AuthEndpoints` przyjmuje żądania. `SessionService` pilnuje sesji i refresh tokenów, `JwtIssuer` drukuje bilety, a gotowy strażnik JWT z ASP.NET Core, ustawiony w `TokensSetup`, sprawdza je przy każdym żądaniu.

## Pliki (Project Structure)

Folder `src/Biblioteka.Api/Auth`, przestrzeń nazw `Biblioteka.Api.Auth`.

| Plik | Co w nim jest |
|---|---|
| `AuthEndpoints.cs` | adresy: logowanie, odświeżanie, wylogowanie, zakładanie konta, własne hasło |
| `AuthContracts.cs` | dane wchodzące i wychodzące |
| `SessionService.cs` | sesje i wymiana refresh tokenów |
| `JwtIssuer.cs` | wystawianie JWT |
| `EndedSessions.cs` | lista zakończonych sesji |
| `RefreshCookie.cs` | ciasteczko z refresh tokenem |
| `CurrentUser.cs` | odczytywanie użytkownika z JWT |
| `SameOriginFilter.cs` | odrzucanie żądań z cudzych stron |
| `PasswordService.cs` | skróty haseł |
| `StrongPasswordAttribute.cs` | zasada „hasło trudne do zgadnięcia” |
| `TokenSettings.cs` | ustawienia z sekcji `Tokens` |
| `TokensSetup.cs` | rejestracja wszystkiego i zasady sprawdzania JWT |

## Jak to działa krok po kroku

**Logowanie** (`LoginAsync`):

1. `AccountService.FindByPasswordAsync` szuka konta po loginie i roli i sprawdza hasło. Gdy konta nie ma, liczy skrót „na niby”, żeby odpowiedź trwała tyle samo.
2. `SessionService.StartAsync` losuje numer sesji i refresh token. W jednej transakcji sprawdza, czy konto nadal istnieje i ma ten sam skrót hasła, i zapisuje wiersz w `Sessions`. Potem prosi `JwtIssuer` o bilet.
3. Gdy konta nie ma, hasło jest złe albo sesja nie powstała, odpowiedź to kod 401. Gdy się udało, kończymy starą sesję z ciasteczka tej roli, jeśli jakaś była.
4. `Send` wkłada refresh token do ciasteczka, a JWT do treści.

**Odświeżanie** (`SessionService.RefreshAsync`). Każde „nie” kończy się kodem 401 i skasowaniem ciasteczka:

1. Czy ciasteczko istnieje i zaczyna się od poprawnego numeru sesji?
2. Czy w bazie jest sesja o tym numerze, a jej konto ma rolę z adresu? Konto czytamy razem z sesją.
3. Czy sesja jeszcze trwa? Przeterminowaną kończymy.
4. Jednym poleceniem SQL podmieniamy skrót starego tokena na skrót nowego, ale tylko wtedy, gdy w bazie nadal jest skrót starego. Dzięki temu z wielu jednoczesnych żądań uda się jedno.
5. Zero zmienionych wierszy oznacza zużyty token: ostrzeżenie w dzienniku i koniec sesji.
6. Jeden zmieniony wiersz: nowy JWT i nowy refresh token.

**Koniec sesji** (prywatna metoda `EndAsync`), zawsze w tej kolejności:

1. Skasuj wiersz w bazie, żeby nie powstał już żaden nowy JWT.
2. Dopisz numer sesji do `EndedSessions`. Robimy to na końcu, żeby objąć też bilet wydany przed chwilą.

**Sprawdzanie JWT** (`ConfigureJwt`): podpis naszym kluczem, tylko HMAC-SHA256, rodzaj `at+jwt`, wystawca, odbiorca, czas sprawdzony metodą `IsWithin`, a na końcu (`OnTokenValidated`) brak sesji na liście zakończonych. Wtedy powodem odmowy jest „The session has ended.”. To wiadomość techniczna, której użytkownik nie widzi. Krótkie nazwy napisów zostają, bo `MapInboundClaims` jest wyłączone.

**Odczytywanie JWT** (`CurrentUser`): numer konta, status i numer sesji pochodzą z podpisanych napisów. Gdyby któregoś brakło, program zgłasza `InvalidOperationException` z tekstem „W JWT brakuje napisu {nazwa}.” i nie zgaduje.

**Uprawnienia**: `SetFallbackPolicy` zamyka wszystko dla niezalogowanych. `RequireRole` dopisuje do adresu listę ról. Otwarte adresy mają `AllowAnonymous`.

**Zakładanie konta** (`RegisterAsync`): dane sprawdza ASP.NET Core według zasad z `NewAccount`, a konto tworzy `AccountService.CreateAsync` z rolą wpisaną przez serwer. Strona loguje potem osobnym żądaniem.

**Zmiana własnego hasła** (`ChangePasswordAsync`): numer konta pochodzi z JWT. `AccountService.ChangeOwnPasswordAsync` sprawdza stare hasło, zapisuje skrót nowego i kończy wszystkie sesje konta.

## Co rejestruje `AddTokens`

| Część | Czas życia |
|---|---|
| `TokenSettings` z sekcji `Tokens`, sprawdzane przy starcie | ustawienia |
| `TimeProvider.System`, klucz `SymmetricSecurityKey` z 32 losowych bajtów, `IMemoryCache` | jeden na program |
| `EndedSessions`, `JwtIssuer`, `PasswordService`, `PasswordHasher<Account>` z 220 000 powtórzeń | jeden na program |
| `SessionService` | jeden na żądanie |
| uwierzytelnianie JWT Bearer i autoryzacja z zasadą domyślną | ustawienia |

## Zgodność z konstytucją (Constitution Check)

Zasada III: wszystkie punkty ASVS z rozdziałów 6, 7, 9 i 10.4.5 są spełnione, poza [wyjątkami](../contracts/security.md#wyjątki). Zasada VII: zmiany uprawnień celowo czekają na nowy JWT. Odstępstw nie ma.
