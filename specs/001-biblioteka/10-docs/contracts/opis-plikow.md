# Treść strony „Opis plików” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md)

Pod kreską jest cała treść strony `docs/opis_plików.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](pages.md#zamiana-markdownu-na-html).

## Numery linii

To wszystkie numery linii ze strony, w tej samej kolejności, i początek tego, co w tych liniach stoi. Gdy kod się przesunie, znajdź linię na nowo i popraw numer tutaj, pod kreską i na stronie. Numer zapisuje się w nawiasie, po nazwie pliku albo po słowie „linia”, bo tylko takie znajduje test.

| Plik | Linia | Co w niej stoi |
|---|---|---|
| `appsettings.json` | 4 | `"Tokens": {` |
| `appsettings.json` | 13 | `}` |
| `Auth/TokensSetup.cs` | 38 | `public static void AddTokens(` |
| `Auth/TokensSetup.cs` | 116 | `private static void ConfigureJwt(` |
| `Auth/TokensSetup.cs` | 101 | `public static TBuilder RequireRole<TBuilder>(` |
| `Program.cs` | 29 | `builder.AddTokens();` |
| `Program.cs` | 62 | `app.UseAuthentication();` |
| `Program.cs` | 68 | `app.UseAuthorization();` |
| `Program.cs` | 71 | `app.MapAuthEndpoints();` |
| `Biblioteka.Api.csproj` | 7 | `<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer"` |
| `Directory.Packages.props` | 15 | `<PackageVersion Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="11.0.1"` |
| `Auth/AuthEndpoints.cs` | 197 | `private static Ok<TokenResponse> Send(` |
| `Auth/SessionService.cs` | 59 | `public async Task<IssuedTokens?> StartAsync(` |
| `Auth/SessionService.cs` | 109 | `public async Task<IssuedTokens?> RefreshAsync(` |
| `Auth/SessionService.cs` | 183 | `public async Task EndAsync(` |
| `Auth/SessionService.cs` | 202 | `public async Task EndAllAsync(` |
| `Auth/SessionService.cs` | 160 | `if (changedRows == 0)` |
| `Auth/JwtIssuer.cs` | 43 | `public string Create(` |
| `Data/LibraryDb.cs` | 22 | `public DbSet<Session> Sessions` |
| `Auth/AuthContracts.cs` | 82 | `public record TokenResponse(` |
| `Accounts/AccountService.cs` | 54 | `public async Task<Account?> FindByPasswordAsync(` |
| `Accounts/AccountService.cs` | 153 | `await sessions.EndAllAsync(accountId);` |
| `Accounts/AccountService.cs` | 218 | `await sessions.EndAllAsync(accountId);` |
| `Books/LoanEndpoints.cs` | 79 | `var clientId = user.GetAccountId();` |
| `Books/LoanEndpoints.cs` | 85 | `var limit = LoanLimits.For(status);` |
| `js/session.js` | 218 | `headers.Authorization =` |
| `js/session.js` | 110 | `async refresh() {` |
| `js/session.js` | 171 | `async call(` |
| `js/app.js` | 184 | `tick() {` |
| `js/app.js` | 215 | `async renew() {` |
| `Auth/TokensSetup.cs` | 56 | `services.AddSingleton(_ => new SymmetricSecurityKey(RandomNumberGenerator` |
| `Auth/JwtIssuer.cs` | 88 | `SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)` |
| `Auth/TokensSetup.cs` | 132 | `ValidAlgorithms = [SecurityAlgorithms.HmacSha256]` |
| `Auth/SessionService.cs` | 51 | `private const int SecretBytes = 32;` |
| `Auth/RefreshCookie.cs` | 67 | `private static CookieOptions CreateOptions(` |
| `Auth/SessionService.cs` | 77 | `ExpiresAt = clock.GetUtcNow() + settings.Value.RefreshTokenLifetime` |
| `Auth/TokensSetup.cs` | 154 | `if (endedSessions.Contains(` |

---

Konfiguracja tokenów mieści się w jednym pliku i dwóch klasach: w sekcji Tokens pliku `appsettings.json` oraz w klasach `TokenSettings` i `TokensSetup`. Za działanie odpowiadają głównie `SessionService` (refresh tokeny i sesje) oraz `JwtIssuer` (JWT).

Ścieżki podaję względem `src/Biblioteka.Api`, a liczby w nawiasach to numery linii. Przeczytałem kod, ale nie uruchamiałem programu ani testów.

## Konfiguracja

| Plik | Za co odpowiada |
|---|---|
| `appsettings.json`, sekcja Tokens (4–13) | Issuer, Audience, czas życia JWT (15 sekund) i czas sesji (30 minut) |
| `Auth/TokenSettings.cs` | Klasa, do której trafia sekcja Tokens. Dopuszcza JWT do 5 minut i sesję do 1 doby. Przy złych wartościach program nie wystartuje. |
| `Auth/TokensSetup.cs` | AddTokens (38) rejestruje usługi, klucz podpisu i JWT Bearer. ConfigureJwt (116) określa, jaki JWT jest ważny. RequireRole (101) wpuszcza pod adres tylko wybrane role. |
| `Program.cs` | Woła AddTokens (29), włącza uwierzytelnianie (62) i autoryzację (68), dołącza adresy logowania (71) |
| `Biblioteka.Api.csproj` (7) i `Directory.Packages.props` (15, katalog główny) | Pakiet Microsoft.AspNetCore.Authentication.JwtBearer 11.0.1, który sprawdza JWT |

`appsettings.Development.json` nie ma sekcji Tokens, więc niczego w tokenach nie zmienia. `Properties/launchSettings.json` działa tylko pośrednio: ustawia tryb Development i adres https, a ciasteczko z refresh tokenem ma cechę Secure.

## Działanie po stronie serwera

| Plik | Za co odpowiada |
|---|---|
| `Auth/AuthEndpoints.cs` | Adresy login, refresh i logout dla każdej roli. Send (197) odsyła JWT w treści, a refresh token w ciasteczku. |
| `Auth/SessionService.cs` | StartAsync (59) otwiera sesję, RefreshAsync (109) wymienia refresh token na nową parę tokenów, EndAsync (183) i EndAllAsync (202) kończą sesje. Drugie użycie tego samego refresh tokena kończy całą sesję (160). |
| `Auth/JwtIssuer.cs` | Create (43) składa i podpisuje JWT z danymi konta i numerem sesji |
| `Auth/RefreshCookie.cs` | Zapisuje, odczytuje i kasuje ciasteczko __Host-refresh-{rola}, niewidoczne dla skryptów |
| `Data/Session.cs` i `Data/LibraryDb.cs` (22) | Tabela Sessions: skrót aktualnego refresh tokena i koniec sesji. Samego tokena w bazie nie ma. |
| `Auth/EndedSessions.cs` | Lista zakończonych sesji, dzięki której JWT przestaje działać od razu po wylogowaniu |
| `Auth/SameOriginFilter.cs` | Odrzuca refresh i logout wysłane z cudzej strony (CSRF) |
| `Auth/CurrentUser.cs` | Odczytuje z JWT numer konta, status i numer sesji |
| `Auth/AuthContracts.cs`, rekord TokenResponse (82) | Treść odpowiedzi: JWT i liczba sekund ważności |
| `Accounts/AccountService.cs` | Sprawdza hasło przed wydaniem tokenów (54). Zmiana hasła (153) i skasowanie konta (218) kończą wszystkie sesje. |
| `Books/LoanEndpoints.cs` (79–85) | Przykład użycia JWT: numer konta i status, od którego zależy limit książek, pochodzą z tokena |

## Działanie po stronie klienta

| Plik | Za co odpowiada |
|---|---|
| `wwwroot/js/session.js` | Trzyma JWT tylko w pamięci strony, dołącza go do żądań (218), odświeża (110), a po kodzie 401 ponawia żądanie (171) |
| `wwwroot/js/app.js` | Odlicza czas ważności (184) i uruchamia odświeżanie (215) |
| `wwwroot/js/jwt.js` | Odczytuje treść JWT do pokazania na stronie. Podpis sprawdza tylko serwer. |
| `postman/*.json` (katalog główny) | Skrypt przed każdym żądaniem odświeża przeterminowany JWT |

## Na co uważać

**Klucza podpisu nie ma w żadnym pliku.** TokensSetup.cs (56) losuje go przy każdym uruchomieniu. Po restarcie stare JWT nie działają, a sesje znikają razem z bazą, która jest w pamięci.

**Część parametrów jest zapisana na stałe w kodzie.** To algorytm HS256 (JwtIssuer.cs 88, TokensSetup.cs 132), długość refresh tokena (SessionService.cs 51) i cechy ciasteczka (RefreshCookie.cs 67).

**RefreshTokenLifetime to czas całej sesji od zalogowania.** Odświeżanie go nie przedłuża (SessionService.cs 77).

Oczekiwane zachowanie tokenów dobrze pokazują też testy JwtTests, RefreshTests i LoginTests w folderze `tests/Biblioteka.Tests/Auth`.

## Czy w tym projekcie jest więc sesja?

Tak, ale jest to sesja logowania związana z refresh tokenem, a nie klasyczna sesja w stylu HttpSession z Javy.

Sesja to tutaj jeden wiersz w tabeli Sessions (`Data/Session.cs`). Powstaje przy logowaniu i jest ważna do wylogowania, najwyżej 30 minut. Zawiera tylko numer sesji, numer konta, skrót aktualnego refresh tokena i termin końca. Jest potrzebna, bo refresh token ma działać tylko raz i dać się unieważnić, a to serwer musi gdzieś zapamiętać.

Klasycznej sesji nie ma: w kodzie nie występuje AddSession, UseSession, HttpContext.Session ani logowanie ciasteczkiem (AddCookie). Przy zwykłym żądaniu, na przykład o listę książek, serwer nie szuka sesji w bazie. Numer konta, rolę i status odczytuje z samego JWT. Do tabeli Sessions zagląda tylko przy logowaniu, odświeżaniu, wylogowaniu, zmianie hasła i kasowaniu konta.

Projekt nie jest jednak w pełni bezstanowy. JWT zawiera numer sesji (claim sid), a serwer przy każdym żądaniu z JWT sprawdza w pamięci, czy ta sesja nie została zakończona (`Auth/TokensSetup.cs`, linia 154, i klasa EndedSessions). Bez tego JWT działałby jeszcze do 15 sekund po wylogowaniu.

Nie pomyl tego z klasą Session w `wwwroot/js/session.js`. Ona pilnuje JWT w przeglądarce i nie jest sesją po stronie serwera.
