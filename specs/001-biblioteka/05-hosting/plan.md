# Plan modułu 05: serwer (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Klasy i metody](contracts/code.md)

## Streszczenie (Summary)

`Program.cs` składa aplikację z części, które dokładają metody `Add…`, i ustawia „przystanki” (`Use…`), przez które przechodzi każde żądanie. Reszta modułu to te części i przystanki.

## Pliki (Project Structure)

W projekcie `src/Biblioteka.Api`:

| Plik | Co w nim jest |
|---|---|
| `Biblioteka.Api.csproj` | Projekt `Microsoft.NET.Sdk.Web` z trzema pakietami: `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.EntityFrameworkCore.Sqlite`, `zxcvbn-core`. Wersje są w [planie całości](../plan.md#pakiety-i-ich-wersje). |
| `Program.cs` | początek programu |
| `appsettings.json` | ustawienia dla każdego trybu |
| `appsettings.Development.json` | ustawienia tylko na komputerze programisty |
| `Properties/launchSettings.json` | jak Visual Studio i `dotnet run` uruchamiają program |
| `Hosting/ServerSetup.cs` | szyfrowanie, rozmiar żądań, JSON, błędy |
| `Hosting/ServerPipeline.cs` | dziennik, nagłówki, pliki strony |
| `Hosting/LoginRateLimit.cs` | limit prób logowania |
| `Hosting/ApiNames.cs` | zamiana nazw z C# na nazwy w API |

Klasy są w przestrzeni nazw `Biblioteka.Api.Hosting`. `Program.cs` to instrukcje najwyższego poziomu, bez klasy.

## `Program.cs` krok po kroku

Najpierw części, w tej kolejności: `AddServer`, `AddLoginRateLimit`, `AddDatabase`, `AddTokens`, `AddScoped<AccountService>`. Potem przystanki:

| Nr | Przystanek | Po co |
|---|---|---|
| 1 | `UseAuditLog` | pierwszy, bo zna wynik wszystkich następnych |
| 2 | `UseSecurityHeaders` | dokłada nagłówki także do błędów |
| 3 | `UseExceptionHandler` | zamienia niespodziewany błąd w odpowiedź 500 bez szczegółów |
| 4 | `UseStatusCodePages` | dopisuje treść do pustych błędów |
| 5 | `UseHsts` | tylko poza trybem Development |
| 6 | `UseWebPage` | pliki strony są dla każdego, więc stoją przed logowaniem |
| 7 | `UseAuthentication` | czyta JWT |
| 8 | `UseRateLimiter` | liczy próby |
| 9 | `UseAuthorization` | sprawdza rolę |

Na końcu adresy (`MapAuthEndpoints`, `MapAdminEndpoints`, `MapClientEndpoints`, `MapBookEndpoints`, `MapLoanEndpoints`), wypełnienie bazy (`FillDatabaseAsync`) i start (`RunAsync`).

## Jak działają części

**`AddServer`**:

1. Kestrel, czyli serwer wbudowany w ASP.NET Core: nie podaje swojej nazwy, przyjmuje najwyżej 16 KB i tylko TLS 1.2 lub 1.3.
2. HSTS na 365 dni, razem z poddomenami.
3. JSON: wyliczenia jako słowa od małej litery, liczby zabronione (`allowIntegerValues: false`).
4. `AddValidation`: ASP.NET Core sam sprawdza zasady zapisane przy polach rekordów.
5. `ThrowOnBadRequest` wyłączone, żeby zepsute dane dawały zwykłe 400 także w trybie Development.
6. `AddProblemDetails` z metodą `Simplify`, która dopisuje polskie wyjaśnienie i chowa techniczne szczegóły błędów JSON.

**`AddLoginRateLimit`**: stałe okno jednej minuty, osobne dla każdego adresu IP, liczba prób z ustawienia `LoginAttemptsPerMinute`. Przy odmowie wpisuje nagłówek `Retry-After` w sekundach, zaokrąglony w górę. Adresy włączają limit przez `RequireRateLimiting(LoginRateLimit.PolicyName)`.

**`UseAuditLog`**: po obsłużeniu żądania zapisuje jeden wiersz, jeśli metoda jest inna niż GET albo kod wynosi co najmniej 400.

**`UseSecurityHeaders`**: wpisuje nagłówki tuż przed wysłaniem odpowiedzi (`OnStarting`), żeby żaden inny przystanek ich nie skasował.

**`UseWebPage`**: `UseDefaultFiles` zamienia adres `/` na `index.html`, a `UseStaticFiles` z własną listą rodzajów plików wydaje tylko cztery z nich.

## Zgodność z konstytucją (Constitution Check)

Zasada III: ASVS z rozdziałów 3.4, 12, 13, 16 poza [wyjątkami](../contracts/security.md#wyjątki). Odstępstw nie ma.
