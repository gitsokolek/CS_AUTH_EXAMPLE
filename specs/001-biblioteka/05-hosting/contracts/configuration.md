# Ustawienia i dziennik (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Klasy i metody](code.md) · [Odpowiedzi i błędy](responses.md)

## Skąd program bierze ustawienia

Późniejsze źródło wygrywa z wcześniejszym:

1. `appsettings.json`: dla każdego trybu.
2. `appsettings.Development.json`: tylko w trybie Development, czyli na komputerze programisty.
3. Zmienne środowiskowe. Dwukropek zastępują dwa podkreślenia, na przykład `FirstAdmin__Login`.

## Wszystkie ustawienia

| Nazwa | `appsettings.json` | Development | Co robi |
|---|---|---|---|
| `Tokens:Issuer` | `biblioteka` | | kto wystawia JWT |
| `Tokens:Audience` | `biblioteka-api` | | dla kogo jest JWT |
| `Tokens:AccessTokenLifetime` | `00:00:15` | | jak długo działa JWT |
| `Tokens:RefreshTokenLifetime` | `00:30:00` | | jak długo trwa sesja |
| `FirstAdmin:Login` | brak | `admin` | login pierwszego admina |
| `FirstAdmin:Password` | brak | `admin` | hasło pierwszego admina |
| `LoginAttemptsPerMinute` | `10` | `30` | ile prób na minutę z jednego komputera |
| `AllowedHosts` | `localhost` | | pod jaką nazwą serwer odpowiada |
| `Logging:LogLevel:Default` | `Information` | | nasz kod zapisuje wszystko, co ważne |
| `Logging:LogLevel:Microsoft.AspNetCore` | `Warning` | | platforma tylko ostrzeżenia |
| `Logging:LogLevel:Microsoft.AspNetCore.Authorization` | `Information` | | ale każdą odmowę dostępu |
| `Logging:LogLevel:Microsoft.EntityFrameworkCore` | `Warning` | | baza tylko ostrzeżenia |
| `Logging:Console:FormatterName` | `simple` | | prosty format |
| `Logging:Console:FormatterOptions:TimestampFormat` | `yyyy-MM-ddTHH:mm:ssZ ` | | data i godzina przed każdym wpisem, na końcu spacja |
| `Logging:Console:FormatterOptions:UseUtcTimestamp` | `true` | | czas uniwersalny |

Granice i wiadomości o złych ustawieniach: [tokeny](../../02-auth/data-model.md#ustawienia-klasa-tokensettings), [pierwszy admin](../../01-data/data-model.md#ustawienia-pierwszego-admina-klasa-firstadminsettings).

Oba pliki mają komentarze `//`. Czyta je ASP.NET Core, który na to pozwala.

## Uruchamianie (`Properties/launchSettings.json`)

Jeden profil o nazwie `Biblioteka`: `commandName` = `Project`, `dotnetRunMessages` i `launchBrowser` włączone, `applicationUrl` = `https://localhost:7443`, zmienna `ASPNETCORE_ENVIRONMENT` = `Development`.

## Dziennik

Dziennik widać w oknie konsoli. Każdy wpis zaczyna się datą i godziną, na przykład `2026-12-19T16:30:22Z info: Biblioteka.Api[0]`.

| Wzór wpisu | Poziom | Kiedy |
|---|---|---|
| `{Method} {Path}: kod {StatusCode}, konto {AccountId}, adres {Address}` | informacja | każde żądanie inne niż GET i każda odpowiedź z kodem od 400 |
| `Logowanie: rola {Role}, konto {AccountId}, udane: {Success}` | informacja | każda próba logowania |
| `Refresh token użyty drugi raz. Kończę sesję konta {AccountId}.` | ostrzeżenie | wykryta kopia refresh tokena |
| wpisy ASP.NET Core o odmowie dostępu | informacja | brak JWT albo zła rola |
| niespodziewany błąd ze wszystkimi szczegółami | błąd | wyjątek w programie |

Zasady:

- Osobę zapisujemy tylko jako numer konta. Gość to „brak”. Przy nieudanym logowaniu numer jest wtedy, gdy login istnieje.
- Loginu, hasła, JWT, refresh tokena ani ciasteczka nie zapisujemy nigdy.
- Wartości wstawiamy przez szablon z nazwami w klamrach, a nie przez sklejanie tekstów. Adres bierzemy z `Request.Path`, w którym znaki specjalne są zakodowane, więc nikt nie dopisze fałszywego wiersza.
- Adres IP jest potrzebny, żeby rozpoznać, skąd ktoś zgaduje hasła. To dana osobowa, dlatego dziennik nie trafia do żadnego pliku i znika po zamknięciu okna.
