# Plan: cała aplikacja (Implementation Plan)

↑ [Specyfikacja](spec.md) · [Mapa dokumentów](../README.md) · Dlaczego tak: [research.md](research.md)

**Gałąź (Branch)**: `develop` | **Data (Date)**: 2026-12-19 | **Specyfikacja (Spec)**: [spec.md](spec.md)

## Streszczenie (Summary)

Jeden program w C# wydaje i stronę, i API, pod jednym adresem `https://localhost:7443`. Dane trzyma w bazie SQLite w pamięci. Loguje trzy role pod trzema adresami, wydaje JWT na 15 sekund i jednorazowe refresh tokeny w ciasteczku. Strona jest zwykłym HTML-em z małą biblioteką Alpine.js, bez Node.js i bez budowania.

## Technika (Technical Context)

- **Język i platforma (Language/Version)**: C# na .NET 11 (`net11.0`, SDK co najmniej 11.0.100). Strona: HTML, CSS i JavaScript (moduły ES, bez kompilacji).
- **Środowisko**: Visual Studio Community. Projekt powstał w Visual Studio 2026 (18.x).
- **Główne pakiety (Primary Dependencies)**: w tabeli poniżej.
- **Dane (Storage)**: SQLite w pamięci przez EF Core. Znikają po wyłączeniu programu.
- **Testy (Testing)**: xUnit v3, `Microsoft.AspNetCore.Mvc.Testing` i Playwright z przeglądarką Edge.
- **Gdzie działa (Target Platform)**: Windows, jeden komputer, `https://localhost:7443`.
- **Rodzaj projektu (Project Type)**: web service razem ze stroną.
- **Wydajność (Performance Goals)**: wystarczy jeden użytkownik. Najwolniejsza czynność, czyli liczenie skrótu hasła, trwa celowo ułamek sekundy.
- **Ograniczenia (Constraints)**: żadnych osobnych instalacji, żadnych zewnętrznych adresów w czasie działania, zero ostrzeżeń przy budowaniu.
- **Wielkość (Scale/Scope)**: 3 role, 23 adresy API, 1 strona programu, 3 kolekcje Postmana, 5 stron dokumentacji HTML.

### Pakiety i ich wersje

Wersje są tylko w pliku `Directory.Packages.props` (włączone `ManagePackageVersionsCentrally` i `CentralPackageTransitivePinningEnabled`).

| Pakiet | Wersja | Po co |
|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 11.0.1 | sprawdzanie JWT w żądaniach |
| `Microsoft.EntityFrameworkCore.Sqlite` | 11.0.1 | baza SQLite i tłumacz EF Core |
| `zxcvbn-core` | 7.0.92 | ocena, jak łatwo zgadnąć hasło |
| `Microsoft.Bcl.Cryptography` | 11.0.1 | tylko podniesienie wersji pakietu pośredniego, bo starsza ma lukę GHSA-jhxf-6qff-p2jg |
| `SonarAnalyzer.CSharp` | 10.38.0.16364 | reguły SonarQube przy każdym budowaniu |
| `Microsoft.AspNetCore.Mvc.Testing` | 11.0.1 | uruchamianie całego programu w teście |
| `Microsoft.Extensions.TimeProvider.Testing` | 11.1.0 | zegar, który test może przesuwać |
| `Microsoft.NET.Test.Sdk` | 18.13.0 | silnik testów |
| `xunit.v3` | 4.0.4 | biblioteka do pisania testów |
| `xunit.runner.visualstudio` | 4.0.2 | okno testów w Visual Studio |
| `Microsoft.Playwright` | 1.66.1 | sterowanie przeglądarką |

Do strony dołączona jest jedna biblioteka: `@alpinejs/csp` 3.17.6, zapisana w folderze `wwwroot/lib`. Szczegóły są w [module 06](06-web-page/plan.md).

## Zgodność z konstytucją (Constitution Check)

| Zasada | Jak ją spełniamy |
|---|---|
| I. Spec-kit to świętość | Każdy moduł ma komplet dokumentów. Testy z `Project/` porównują je z kodem. |
| II. Prostota | Jeden program, minimalne API bez kontrolerów, bez warstw pośrednich, które nic nie robią. |
| III. Bezpieczeństwo | [Dokument o bezpieczeństwie](contracts/security.md) wylicza zasady i wyjątki. |
| IV. Każda linijka wyjaśniona | Brak opisu klasy zatrzymuje budowanie, a brak komentarza przy linijce zatrzymuje test. |
| V. Testy do wszystkiego | [Moduł 08](08-tests/spec.md). |
| VI. SonarQube | `SonarAnalyzer.CSharp` i `TreatWarningsAsErrors` we wszystkich projektach, także w testach. |
| VII. Tokeny widać | [Moduł 06](06-web-page/spec.md): odliczanie, treść JWT, dziennik. |

## Budowa projektu (Project Structure)

Każdy folder z kodem ma swój moduł w spec-kit o tej samej nazwie. Pliki modułów wylicza plan danego modułu.

```text
CS_AUTH_EXAMPLE/
├── src/Biblioteka.Api/       program: web service i strona
│   ├── Data/                 → 01-data
│   ├── Auth/                 → 02-auth
│   ├── Accounts/             → 03-accounts
│   ├── Books/                → 04-books
│   ├── Hosting/, Program.cs, ustawienia → 05-hosting
│   └── wwwroot/              → 06-web-page
├── postman/                  → 07-postman
├── tests/                    → 08-tests
├── .claude/skills/, CLAUDE.md → 09-skills
├── docs/                     → 10-docs
├── .specify/                 konstytucja i wskazanie głównej specyfikacji
└── specs/                    ten opis
```

Przestrzenie nazw odpowiadają folderom: `Biblioteka.Api.Data`, `Biblioteka.Api.Auth`, `Biblioteka.Tests.Auth` i tak dalej.

### Pliki w głównym folderze

| Plik | Co w nim jest |
|---|---|
| `CS_AUTH_EXAMPLE.slnx` | Lista projektów: najpierw `Biblioteka.Api` (dzięki temu Visual Studio uruchamia właśnie ją), potem `Biblioteka.Tests` i `Biblioteka.E2E`. Folder „ustawienia” pokazuje wspólne pliki. |
| `Directory.Build.props` | Wspólne ustawienia projektów: `TargetFramework` net11.0, `Nullable`, `ImplicitUsings`, `TreatWarningsAsErrors`, `GenerateDocumentationFile`, `NuGetAuditMode` all oraz pakiet `SonarAnalyzer.CSharp`. |
| `Directory.Packages.props` | Wersje pakietów z tabeli powyżej. |
| `global.json` | SDK od 11.0.100 w górę w ramach 11.x (`rollForward` latestMinor) oraz silnik testów `Microsoft.Testing.Platform`. |
| `.editorconfig` | UTF-8, wcięcia 4 spacje (2 w plikach json, props, csproj, slnx i md), pusta linia na końcu, przestrzeń nazw w jednej linii. |
| `.gitignore` | Pomija `.vs/`, `*.user`, `bin/`, `obj/`, `TestResults/` i `.claude/settings.local.json`. |
| `.gitattributes` | Git pilnuje końców linii (`text=auto`), a cudzej biblioteki z `wwwroot/lib` nie zmienia. |
| `readme.md` | Krótko dla człowieka: co to jest, czego potrzeba, jak uruchomić, adresy stron trzech ról, trzy pierwsze zabawy, Postman, testy, informacja, że w folderze `docs` jest `index.html` z wyjaśnieniami, i odnośniki do dokumentów. Nazwa małymi literami ([decyzja R-1006](10-docs/research.md)). |
| `CLAUDE.md` | Krótko dla AI: zasady, polecenia, mapa. Opis w [module 09](09-skills/contracts/skills.md). |
| `.specify/memory/constitution.md` | Konstytucja. |
| `.specify/feature.json` | Mówi narzędziom spec-kit, że główna specyfikacja jest w `specs/001-biblioteka`. |

**Decyzja (Structure Decision)**: jeden projekt z programem i dwa projekty z testami. Testy strony są osobno, bo trwają dłużej i potrzebują przeglądarki.

## Kolejność modułów

Moduł korzysta tylko z tych, które stoją przed nim. Wyjątki są dwa: `Data` zna klasę `PasswordService` z `Auth`, bo tworzy pierwszego admina, a `Auth` zna `AccountService` z `Accounts`, bo loguje.

1. 05-hosting, część pierwsza: pliki budowania, ustawienia i nazwy (`ApiNames`).
2. 01-data: tabele i baza.
3. 02-auth: hasła, tokeny, logowanie.
4. 03-accounts: konta.
5. 04-books: książki i wypożyczenia.
6. 05-hosting, część druga: nagłówki, błędy, dziennik, `Program.cs`.
7. 06-web-page, 07-postman.
8. 08-tests powstaje razem z każdym modułem.
9. 09-skills.
10. 10-docs na końcu, bo opisuje gotowy kod i gotowe kolekcje.

## Wspólne zasady kodu

- Adres API to krótka metoda w klasie `…Endpoints`. Zasady, z których korzysta więcej niż jeden adres, są w klasie `…Service`.
- Dane wchodzące i wychodzące to rekordy z plików `…Contracts.cs`. Klas tabel nigdy nie wysyłamy na zewnątrz.
- Odpowiedzi tworzymy przez `TypedResults`, a odmowy przez `TypedResults.Problem(wyjaśnienie, statusCode: kod)`.
- „Sprawdź, a potem zapisz” robimy w transakcji (`BeginTransactionAsync`), żeby nikt się nie wcisnął pomiędzy.
- Czas bierzemy z `TimeProvider`, a nigdy z `DateTime.Now`.
- Liczby i daty zamieniamy na tekst z `CultureInfo.InvariantCulture`.

## Odstępstwa (Complexity Tracking)

Jest jedno odstępstwo, od zasady IV: treść stron z folderu `docs` nie ma komentarzy. Wyjaśnia je [plan modułu 10](10-docs/plan.md#odstępstwa-complexity-tracking).
