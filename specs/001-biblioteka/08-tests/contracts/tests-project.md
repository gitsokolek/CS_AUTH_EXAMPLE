# Testy zgodności projektu ze spec-kit

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Folder `tests/Biblioteka.Tests/Project`.

## `CommentTests.cs`

Pilnuje, żeby cały kod był objaśniony komentarzami (wymaganie 7.3).

| Test | Co sprawdza |
|---|---|
| `EveryStatementIsExplained` | Każda instrukcja w C#, JavaScript i CSS ma komentarz nad sobą albo na końcu linijki. Dotyczy to też CSS z folderu `docs`. |
| `EveryTagIsExplained` | Każdy znacznik na stronie ma komentarz linijkę wyżej. Pomija tylko treść do czytania na stronach z folderu `docs`. |
| `EveryMethodSaysWhyAndWhere` | Opis każdej klasy, metody i funkcji mówi, po co ona jest oraz gdzie i w jakim celu się jej używa (wymaganie 7.3a). |

## `ContractTests.cs`

Pilnuje, żeby spec-kit opisywał dokładnie to, co jest w kodzie. Tylko wtedy da się z niego odtworzyć projekt (wymagania 8.3 i 8.4).

| Test | Co sprawdza |
|---|---|
| `EveryFileIsDescribed` | Każdy plik projektu jest wymieniony w którymś planie, więc wiadomo, do czego służy. |
| `EndpointTableMatchesTheProgram` | Tabela adresów w spec-kit zgadza się z programem: te same metody, adresy i role. |
| `CodeMatchesItsContracts` | Każda klasa, metoda i funkcja jest w spec-kit, i to z dokładnie taką samą sygnaturą. |
| `StylesMatchTheirContract` | Wygląd strony jest opisany reguła po regule. |
| `EveryMessageIsDescribed` | Każdy tekst, który może zobaczyć użytkownik, jest w spec-kit. |
| `StartingBooksMatchTheTable` | Lista książek na start jest taka sama w kodzie i w spec-kit. |
| `SettingsMatchTheTable` | Tabela ustawień w spec-kit zgadza się z plikami appsettings. |
| `PackagesMatchTheTable` | Tabela pakietów w spec-kit ma te same nazwy i wersje co projekt. |

## `DocsTests.cs`

Pilnuje, żeby dokumentację HTML z folderu `docs` dało się odtworzyć ze spec-kit i żeby mówiła prawdę (wymagania od 10.1 do 10.11).

| Test | Co sprawdza |
|---|---|
| `IndexMatchesTheContract` | Strona główna ma dokładnie te znaczniki i teksty, które są w spec-kit. |
| `PageMatchesItsDescription` | Każda strona z treścią ma szkielet z kontraktu i te same słowa co dokument, z którego powstała. Wymagania porównuje z listą wymagań. |
| `DocsStylesMatchTheirContract` | Wygląd stron jest opisany reguła po regule: wspólny plik i reguły zapisane na stronach. |
| `EveryPageIsOneClickFromTheIndex` | Każda strona z folderu `docs` ma kafelek na stronie głównej i dwa odnośniki z powrotem. |
| `LineNumbersAreTrue` | Numery linii podane w opisie plików prowadzą do właściwych miejsc w kodzie. |
| `ReadmeLeadsToTheDocs` | Plik readme.md ma nazwę z małych liter i odnośnik do strony głównej dokumentacji (wymagania 10.7 i 10.9). |
| `ServerPageTellsTheTruth` | Strona o uruchamianiu podaje prawdziwe polecenie, adres i port serwera oraz skrót, którym się go wyłącza (wymaganie 10.11). |

## `DocumentTests.cs`

Pilnuje, żeby dokumenty spec-kit były kompletne, krótkie i dobrze ze sobą połączone (wymagania od 8.1 do 8.4).

| Test | Co sprawdza |
|---|---|
| `EveryModuleHasAllDocuments` | Cała aplikacja i każdy moduł mają komplet dokumentów i co najmniej jeden kontrakt (wymaganie 8.1). |
| `DocumentsAreShort` | Żaden dokument nie urósł zbyt wielki (wymaganie 8.2). |
| `EveryLinkWorks` | Każdy odnośnik prowadzi do pliku i nagłówka, który istnieje. |
| `EveryDocumentCanBeReached` | Do każdego dokumentu da się dojść, klikając od readme.md. Nie ma zapomnianych plików. |
| `EveryRequirementIsTraced` | Każde wymaganie użytkownika ma wiersz w tabeli śledzenia: z odnośnikiem do opisu i ze sposobem sprawdzenia (wymagania 8.3 i 10.8). |
| `EveryFunctionIsDefinedOnceAndTraced` | Każde wymaganie szczegółowe (FR) ma jedną definicję i wiersz w tabeli śledzenia. |
| `TestsMatchTheirDescriptions` | Każdy test ma opis w spec-kit, a tabela śledzenia powołuje się tylko na testy, które istnieją. |
| `SkillsMatchTheirContract` | Każdy skill jest opisany w spec-kit: ma ten sam nagłówek i te same kroki (wymaganie 8.6). |

## `PostmanTests.cs`

Pilnuje, żeby kolekcje Postmana były kompletne, opisane i zgodne ze spec-kit (wymagania 6.3 i 6.4).

| Test | Co sprawdza |
|---|---|
| `CollectionsUseEveryAddress` | Trzy kolekcje razem wywołują każdy adres programu. |
| `EveryRequestIsDescribed` | Każde żądanie ma opis, a ten opis, treść, testy i adres są też w spec-kit. |
| `ScriptsAreTestedAndExplained` | Każde żądanie coś sprawdza, a każda linijka skryptu ma komentarz. |
| `RefreshScriptMatchesTheContract` | Skrypt, który sam odświeża JWT, jest w każdej kolekcji i dokładnie taki jak w spec-kit. |
| `ManualListsEveryRequest` | Instrukcja z folderu `docs` wymienia wszystkie foldery i żądania pod ich prawdziwymi nazwami i dobrze je liczy (wymaganie 10.5). |
