# Plan modułu 08: testy (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Narzędzia testów](contracts/code.md)

## Streszczenie (Summary)

Dwa projekty z testami w xUnit v3. `Biblioteka.Tests` uruchamia cały program w pamięci i sprawdza też zgodność ze spec-kit. `Biblioteka.E2E` uruchamia prawdziwy serwer i prawdziwą przeglądarkę.

## Pliki (Project Structure)

### `tests/Biblioteka.Tests`

| Plik | Co w nim jest |
|---|---|
| `Biblioteka.Tests.csproj` | Projekt `Microsoft.NET.Sdk`, `OutputType` Exe, pakiety `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.Extensions.TimeProvider.Testing`, `Microsoft.NET.Test.Sdk`, `xunit.v3`, `xunit.runner.visualstudio`, odwołanie do projektu `Biblioteka.Api` i przestrzeń nazw `Xunit` dołączona do każdego pliku. |
| `Tools/TestApp.cs` | cały program uruchomiony w teście |
| `Tools/ApiTest.cs` | wspólny początek i koniec testu |
| `Tools/ApiUser.cs` | człowiek z przeglądarką na niby |
| `Tools/MemoryLog.cs` | dziennik w pamięci |
| `Tools/SlowReads.cs` | spowalniacz bazy danych |
| `Tools/ProjectFiles.cs` | czytanie plików projektu |
| `Auth/JwtTests.cs`, `Auth/LoginTests.cs`, `Auth/PasswordTests.cs`, `Auth/RateLimitTests.cs`, `Auth/RefreshTests.cs`, `Auth/RegistrationTests.cs` | testy modułu [02-auth](../02-auth/spec.md) |
| `Accounts/AdminTests.cs`, `Accounts/ClientTests.cs` | testy modułu [03-accounts](../03-accounts/spec.md) |
| `Books/BookTests.cs`, `Books/LoanTests.cs` | testy modułu [04-books](../04-books/spec.md) |
| `Hosting/AccessTests.cs`, `Hosting/LogTests.cs`, `Hosting/ServerTests.cs` | testy modułu [05-hosting](../05-hosting/spec.md) |
| `Project/DocumentTests.cs` | komplet, długość i odnośniki dokumentów, śledzenie wymagań, opisy testów i skilli |
| `Project/ContractTests.cs` | pliki, adresy, sygnatury, style, wiadomości, książki, ustawienia i pakiety |
| `Project/CommentTests.cs` | komentarze w kodzie i na stronach |
| `Project/PostmanTests.cs` | kolekcje Postmana i lista żądań w ich instrukcji |
| `Project/DocsTests.cs` | dokumentacja HTML z folderu `docs`: budowa, wygląd, treść, odnośniki, numery linii i adres serwera, a także to, czy prowadzi do niej `readme.md` |

Testy bazy danych są razem z testami, które jej używają, bo baza nie ma własnych adresów.

### `tests/Biblioteka.E2E`

| Plik | Co w nim jest |
|---|---|
| `Biblioteka.E2E.csproj` | Tak samo jak wyżej, tylko zamiast zegara pakiet `Microsoft.Playwright`. |
| `Tools/EdgeBrowser.cs` | jedna przeglądarka dla wszystkich testów |
| `Tools/Website.cs` | prawdziwy serwer na wolnym porcie |
| `Tools/PageTest.cs` | wspólny początek i koniec testu strony, wypełnianie formularzy |
| `TokenTests.cs` | testy tokenów na stronie |
| `RoleTests.cs` | testy pracy klienta, bibliotekarza i admina |
| `RealServerTests.cs` | ustawienia, które widać tylko na prawdziwym serwerze |
| `OfflineDocsTests.cs` | dokumentacja HTML otwarta prosto z dysku |

## Jak działa szybki test

1. xUnit tworzy nowy obiekt klasy dla każdego testu. Klasa dziedziczy po `ApiTest`, więc dostaje własny `TestApp`.
2. Program startuje dopiero przy pierwszym żądaniu. Wcześniej test może zmienić ustawienia w `App.Settings`.
3. `TestApp` dziedziczy po `WebApplicationFactory<Program>`, która uruchamia program w trybie Development. Dlatego istnieje admin `admin` z hasłem `admin`.
4. `TestApp` podmienia tylko to, co jest w [tabeli zamian](data-model.md#co-testy-zamieniają-w-programie). Reszta to prawdziwy kod.
5. `App.CreateVisitor(rola)` daje gościa, a `App.LogInAsync(rola, login)` zakłada konto i loguje. Obie metody zwracają `ApiUser`.
6. Po teście program się wyłącza, a baza znika.

`ApiUser` sam dołącza JWT i ciasteczko. Oba pola można podmienić, na przykład żeby użyć skradzionego tokena.

**Kilka osób naraz**: test ustawia `App.Reads.Delay`, czyli przerwę po każdym odczycie z bazy, i wysyła kilka żądań przez `Task.WhenAll`. Gdyby program sprawdzał i zapisywał bez transakcji, przerwa zawsze by to ujawniła.

**Lista adresów**: `AccessTests` ma dwie listy: adresy otwarte i adresy chronione razem z rolami. Porównuje je z prawdziwymi adresami programu. Z tych samych list korzystają testy tabeli adresów i kolekcji Postmana.

## Jak działa test strony

1. `EdgeBrowser` jest wspólny (`AssemblyFixture`), bo przeglądarka uruchamia się najdłużej. Testy idą po kolei (`Parallelization` z `ParallelMode.None`), bo niektóre mierzą sekundy.
2. `PageTest` przed każdym testem włącza `Website`, czyli serwer Kestrel na wolnym porcie (`UseKestrel` z portem 0, potem `StartServer`), i otwiera nowe okno z językiem `pl-PL`.
3. Karty otwarte w jednym teście mają wspólne ciasteczka, jak u człowieka.
4. Strona jest gotowa, gdy w dzienniku „Co się dzieje” pojawi się pierwszy wpis.
5. Na napisy i przyciski test czeka najwyżej 15 sekund. Nigdy nie zasypia na stałą liczbę sekund.
6. Po teście lista błędów zebranych z przeglądarki musi być pusta. Pomijamy tylko „Failed to load resource”, bo odmowy serwera są częścią demo.

## Jak działają testy zgodności

`ProjectFiles` czyta pliki z dysku, począwszy od folderu, w którym jest `CS_AUTH_EXAMPLE.slnx`. Testy szukają w nich [ustalonych zapisów](data-model.md#zapis-w-dokumentach-który-czytają-testy) i porównują listy. `ProjectFiles.ExpectNone` wypisuje wszystkie problemy naraz, więc widać całą listę rzeczy do poprawienia.

Stronę z folderu `docs` test najpierw dzieli na stały szkielet i treść. Szkielet porównuje z kontraktem, a treść zamienia na Markdown i porównuje linijka po linijce z dokumentem, z którego powstała. Znacznik, którego nie ma w [tabeli zamian](../10-docs/contracts/pages.md#zamiana-markdownu-na-html), zostaje w tekście i test się nie udaje.

## Zgodność z konstytucją (Constitution Check)

Zasada I: testy zgodności zatrzymują każdą zmianę kodu bez zmiany dokumentów. Zasada V: ten moduł. Zasada VI: testy mają te same reguły co program. Odstępstw nie ma.
