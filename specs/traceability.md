# Śledzenie wymagań (Traceability)

↑ [Mapa dokumentów](README.md) · [Wymagania](requirements.md) · Dalej w głąb: [wymagania szczegółowe i ich testy](001-biblioteka/traceability.md)

Każde wymaganie użytkownika ma tu jeden wiersz: gdzie jest opisane dokładniej i jak sprawdzić, że działa. Nazwy w odwróconych apostrofach to testy. Co robi każdy z nich, mówią [opisy testów](001-biblioteka/08-tests/spec.md).

| Wymaganie | Gdzie opisane | Jak sprawdzone |
|---|---|---|
| [1.1](requirements.md#p1-1) | [02-auth](001-biblioteka/02-auth/spec.md) | `JwtSaysWhoTheUserIs`, `OnlyChosenRolesMayEnter` |
| [1.2](requirements.md#p1-2) | [02-auth](001-biblioteka/02-auth/spec.md), [06-web-page](001-biblioteka/06-web-page/spec.md) | `ExpiredJwtCanBeRefreshed`, `JwtIsRefreshedByItself` |
| [1.3](requirements.md#p1-3) | [04-books](001-biblioteka/04-books/spec.md) | `ClientBorrowsAndReturnsBook` |
| [1.4](requirements.md#p1-4) | [konstytucja II](../.specify/memory/constitution.md#ii-prostota) | `EveryAddressIsOnTheList` i przegląd: nic ponad wymagania |
| [2.1](requirements.md#p2-1) | [plan](001-biblioteka/plan.md#technika-technical-context) | budowanie rozwiązania w Visual Studio |
| [2.2](requirements.md#p2-2) | [01-data](001-biblioteka/01-data/spec.md) | `LibraryStartsWithTwentyBooks` |
| [2.3](requirements.md#p2-3) | [decyzja R-3](001-biblioteka/research.md#r-3) | testy strony, bez Node.js i bez budowania |
| [3.1](requirements.md#p3-1) | [kto co może](001-biblioteka/contracts/README.md#kto-co-może) | `OnlyChosenRolesMayEnter` |
| [3.2](requirements.md#p3-2) | [FR-003](001-biblioteka/spec.md) | `NewAccountIsAlwaysBronzeClient`: wystarczą login i hasło |
| [3.3](requirements.md#p3-3) | [01-data](001-biblioteka/01-data/spec.md), [decyzja R-5](001-biblioteka/research.md#r-5) | `FirstAdminExistsFromTheStart`, `ProductionNeedsItsOwnFirstAdmin` |
| [3.4](requirements.md#p3-4) | [03-accounts](001-biblioteka/03-accounts/spec.md) | `AdminAddsAndDeletesStaff`, `AdminSetsPasswordForOthers` |
| [3.5](requirements.md#p3-5) | [03-accounts](001-biblioteka/03-accounts/spec.md) | `AdminAddsAndDeletesStaff` |
| [3.6](requirements.md#p3-6) | [03-accounts](001-biblioteka/03-accounts/spec.md) | `AdminSetsPasswordForOthers` |
| [3.7](requirements.md#p3-7) | [03-accounts](001-biblioteka/03-accounts/spec.md) | `StaffChangesClientStatus` |
| [3.8](requirements.md#p3-8) | [03-accounts](001-biblioteka/03-accounts/spec.md) | `OnlyChosenRolesMayEnter` |
| [3.9](requirements.md#p3-9) | [02-auth](001-biblioteka/02-auth/spec.md) | `OwnPasswordCanBeChanged`, `UserChangesOwnPassword` |
| [3.10](requirements.md#p3-10) | [03-accounts](001-biblioteka/03-accounts/spec.md) | `LibrarianSeesClientsAndTheirBooks`, `LibrarianSeesClientsAndAddsBooks` |
| [3.11](requirements.md#p3-11) | [03-accounts](001-biblioteka/03-accounts/spec.md) | `StaffChangesClientStatus` |
| [3.12](requirements.md#p3-12) | [04-books](001-biblioteka/04-books/spec.md) | `LibrarianAddsBook` |
| [3.13](requirements.md#p3-13) | [02-auth](001-biblioteka/02-auth/spec.md) | `NewAccountIsAlwaysBronzeClient` |
| [3.14](requirements.md#p3-14) | [04-books](001-biblioteka/04-books/spec.md) | `ClientBorrowsAndReturnsBook`, `ClientBorrowsUpToTheLimitAndReturns` |
| [3.15](requirements.md#p3-15) | [04-books](001-biblioteka/04-books/spec.md) | `ClientBorrowsAndReturnsBook` |
| [3.16](requirements.md#p3-16) | [04-books](001-biblioteka/04-books/spec.md) | `StatusDecidesHowManyBooksFit` |
| [4.1](requirements.md#p4-1) | [02-auth](001-biblioteka/02-auth/spec.md) | `EachRoleLogsInOnlyAtItsOwnAddress` |
| [4.2](requirements.md#p4-2) | [adresy API](001-biblioteka/contracts/README.md) | `NewAccountIsAlwaysBronzeClient` |
| [4.3](requirements.md#p4-3) | [02-auth](001-biblioteka/02-auth/spec.md), [decyzja R-4](001-biblioteka/research.md#r-4) | `JwtWorksForFifteenSeconds` |
| [4.4](requirements.md#p4-4) | [02-auth](001-biblioteka/02-auth/spec.md), [06-web-page](001-biblioteka/06-web-page/spec.md) | `ExpiredJwtCanBeRefreshed`, `JwtIsRefreshedByItself`, `ExpiredJwtIsExchangedOnDemand` |
| [4.5](requirements.md#p4-5) | [zabawa 2](001-biblioteka/quickstart.md#zabawa-2-admin-zmienia-uprawnienia-a-klient-widzi-efekt) | `NewStatusArrivesWithTheNextJwt`, `ClientSeesStatusChangedByAdmin` |
| [5.1](requirements.md#p5-1) | [01-data](001-biblioteka/01-data/data-model.md#książki-na-start) | `LibraryStartsWithTwentyBooks`, `StartingBooksMatchTheTable` |
| [5.2](requirements.md#p5-2) | [04-books](001-biblioteka/04-books/spec.md) | `LibrarianAddsBook`, `ManyClientsMayHaveTheSameBook` |
| [5.3](requirements.md#p5-3) | [04-books](001-biblioteka/04-books/spec.md) | `StatusDecidesHowManyBooksFit` |
| [6.1](requirements.md#p6-1) | [06-web-page](001-biblioteka/06-web-page/spec.md) | `OnlyPageFilesAreServed` i wszystkie testy strony |
| [6.2](requirements.md#p6-2) | [06-web-page](001-biblioteka/06-web-page/contracts/ui.md) | `ClientSeesStatusChangedByAdmin` mierzy miejsce napisu |
| [6.3](requirements.md#p6-3) | [adresy API](001-biblioteka/contracts/README.md), [07-postman](001-biblioteka/07-postman/spec.md) | `CollectionsUseEveryAddress` |
| [6.4](requirements.md#p6-4) | [07-postman](001-biblioteka/07-postman/spec.md) | `CollectionsUseEveryAddress` i [uruchomienie kolekcji](001-biblioteka/07-postman/quickstart.md) |
| [7.1](requirements.md#p7-1) | [bezpieczeństwo](001-biblioteka/contracts/security.md) | testy wymienione przy zasadach OWASP i przegląd kodu |
| [7.2](requirements.md#p7-2) | [decyzja R-6](001-biblioteka/research.md#r-6) | budowanie bez ostrzeżeń |
| [7.3](requirements.md#p7-3) | [konstytucja IV](../.specify/memory/constitution.md#iv-każda-linijka-wyjaśniona) | `EveryStatementIsExplained`, `EveryTagIsExplained`, `EveryMethodSaysWhyAndWhere` |
| [7.4](requirements.md#p7-4) | [konstytucja IV](../.specify/memory/constitution.md#iv-każda-linijka-wyjaśniona), [słowniczek](glossary.md) | przegląd: czy zrozumie to uczeń |
| [7.5](requirements.md#p7-5) | [08-tests](001-biblioteka/08-tests/spec.md) | `TestsMatchTheirDescriptions` i [psucie kodu na próbę](001-biblioteka/08-tests/research.md) |
| [7.6](requirements.md#p7-6) | [decyzja R-1011](001-biblioteka/10-docs/research.md#r-1011-lekcje-bez-nowych-testów) | przegląd: lekcje i rysunki nie mają własnych testów, a testy dokumentacji, które już były, zostały bez zmian |
| [8.1](requirements.md#p8-1) | [mapa dokumentów](README.md#co-jest-w-każdym-folderze) | `EveryModuleHasAllDocuments` |
| [8.2](requirements.md#p8-2) | [mapa dokumentów](README.md#trzy-piętra) | `DocumentsAreShort`, `EveryDocumentCanBeReached`, `EveryLinkWorks` |
| [8.3](requirements.md#p8-3) | [jak odtworzyć projekt](README.md#jak-odtworzyć-projekt-od-zera) | `CodeMatchesItsContracts`, `EveryMessageIsDescribed`, `EveryFileIsDescribed` i reszta testów z folderu `Project` |
| [8.4](requirements.md#p8-4) | [sposób pracy](../.specify/memory/constitution.md#sposób-pracy-development-workflow) | testy z folderu `Project` przy każdej zmianie |
| [8.5](requirements.md#p8-5) | [decyzja R-8](001-biblioteka/research.md#r-8) | oficjalny skrypt spec-kit znajduje wszystkie dokumenty |
| [8.6](requirements.md#p8-6) | [09-skills](001-biblioteka/09-skills/spec.md) | `SkillsMatchTheirContract`, `EveryRequestIsDescribed` |
| [9.1](requirements.md#p9-1) | [zadania](001-biblioteka/tasks.md) | siedem etapów z punktami kontrolnymi |
| [9.2](requirements.md#p9-2) | [09-skills](001-biblioteka/09-skills/spec.md) | `SkillsMatchTheirContract` |
| [10.1](requirements.md#p10-1) | [10-docs](001-biblioteka/10-docs/spec.md) | `IndexMatchesTheContract`, `DocsStylesMatchTheirContract`, `DocsFitOnSmallPhone` |
| [10.2](requirements.md#p10-2) | [10-docs](001-biblioteka/10-docs/spec.md) | `EveryPageIsOneClickFromTheIndex`, `EveryTileOpensItsPage` |
| [10.3](requirements.md#p10-3) | [10-docs](001-biblioteka/10-docs/spec.md) | `PageMatchesItsDescription` porównuje stronę z [listą wymagań](requirements.md) |
| [10.4](requirements.md#p10-4) | [treść opisu plików](001-biblioteka/10-docs/contracts/opis-plikow.md) | `LineNumbersAreTrue` i przegląd |
| [10.5](requirements.md#p10-5) | [treść instrukcji](001-biblioteka/10-docs/contracts/kolekcje-postman.md) | `ManualListsEveryRequest` |
| [10.6](requirements.md#p10-6) | [budowa stron](001-biblioteka/10-docs/contracts/pages.md) | `IndexMatchesTheContract`, `PageMatchesItsDescription`, `DocsStylesMatchTheirContract`, `EveryFileIsDescribed` |
| [10.7](requirements.md#p10-7) | [10-docs](001-biblioteka/10-docs/spec.md) | `ReadmeLeadsToTheDocs` |
| [10.8](requirements.md#p10-8) | [jak zmieniać strony](001-biblioteka/10-docs/plan.md#jak-zmieniać-strony), [skill `nowe-wymaganie`](001-biblioteka/09-skills/contracts/skills.md#nowe-wymaganie) | `PageMatchesItsDescription` i `EveryRequirementIsTraced`: wymaganie zapisane tylko w jednym miejscu zatrzymuje testy |
| [10.9](requirements.md#p10-9) | [decyzja R-1006](001-biblioteka/10-docs/research.md) | `ReadmeLeadsToTheDocs` |
| [10.10](requirements.md#p10-10) | zastąpione przez [10.11](requirements.md#p10-11) | `PageMatchesItsDescription`: w instrukcji Postmana jest już tylko odnośnik |
| [10.11](requirements.md#p10-11) | [treść strony o serwerze](001-biblioteka/10-docs/contracts/uruchamianie.md) | `ServerPageTellsTheTruth`, `EveryPageIsOneClickFromTheIndex` i ręcznie: [uruchomienie i wyłączenie serwera](001-biblioteka/10-docs/quickstart.md#sprawdzenie-ręczne) |
| [10.12](requirements.md#p10-12) | [treść lekcji](001-biblioteka/10-docs/contracts/lekcja-1.md), [rysunki](001-biblioteka/10-docs/contracts/rysunki.md) | `PageMatchesItsDescription`, `EveryPageIsOneClickFromTheIndex`, `EveryTileOpensItsPage`, `DocsFitOnSmallPhone`, `EveryTagIsExplained`, `EveryLinkWorks` i ręcznie: [przegląd lekcji](001-biblioteka/10-docs/quickstart.md#przegląd-lekcji) |
