# Śledzenie wymagań szczegółowych (Traceability)

↑ [Specyfikacja](spec.md) · Piętro wyżej: [wymagania użytkownika](../traceability.md) · Co robi który test: [08-tests](08-tests/spec.md)

Każde wymaganie FR ma tu jeden wiersz z testami, które go pilnują. „Ręcznie” znaczy, że trzeba przejść kroki z podanego dokumentu.

## Cała aplikacja ([spec.md](spec.md))

| FR | Testy |
|---|---|
| FR-001 | `EveryAddressIsOnTheList` i przegląd |
| FR-002 | `OnlyChosenRolesMayEnter` |
| FR-003 | `NewAccountIsAlwaysBronzeClient` |
| FR-004 | ręcznie: [uruchomienie](quickstart.md#uruchomienie) |
| FR-005 | `NewStatusArrivesWithTheNextJwt`, `ClientSeesStatusChangedByAdmin` |
| FR-006 | testy modułów [02-auth](08-tests/contracts/tests-auth.md) i [05-hosting](08-tests/contracts/tests-library.md) |
| FR-007 | budowanie bez ostrzeżeń |
| FR-008 | `EveryStatementIsExplained`, `EveryTagIsExplained`, `EveryMethodSaysWhyAndWhere` |
| FR-009 | [testy zgodności](08-tests/contracts/tests-project.md), a wśród nich `EveryRequirementIsTraced` |

## [01-data](01-data/spec.md)

| FR | Testy |
|---|---|
| FR-101 | `LibraryStartsWithTwentyBooks`: program w teście używa prawdziwej bazy |
| FR-102 | `CodeMatchesItsContracts` |
| FR-103 | `LoginMustBeUniqueRegardlessOfLetterCase`, `ParallelRegistrationsCreateOneAccount` |
| FR-104 | `SameBookCannotBeBorrowedTwice` |
| FR-105 | `LibraryStartsWithTwentyBooks`, `StartingBooksMatchTheTable` |
| FR-106 | `FirstAdminExistsFromTheStart`, `ProductionNeedsItsOwnFirstAdmin` |
| FR-107 | `DatabaseKeepsOnlyTheHash`, `PasswordHashFollowsOwaspAdvice` |
| FR-108 | `ManyClientsMayHaveTheSameBook` |
| FR-109 | wszystkie szybkie testy: działają naraz i zakładają te same loginy |

## [02-auth](02-auth/spec.md)

| FR | Testy |
|---|---|
| FR-201 | `EachRoleLogsInOnlyAtItsOwnAddress` |
| FR-202 | `WrongPasswordAndUnknownLoginGiveTheSameAnswer`, `UnknownLoginTakesTheSameWork` |
| FR-203 | `JwtWorksForFifteenSeconds`, `JwtSaysWhoTheUserIs` |
| FR-204 | `JwtSaysWhoTheUserIs`, `JwtWorksForFifteenSeconds` |
| FR-205 | `ForgedJwtIsRejected`, `OnlyOneSigningMethodIsAllowed`, `ChangedRoleBreaksTheSignature`, `UnchangedRecipeIsAccepted` |
| FR-206 | `ExpiredJwtCanBeRefreshed`, `ParallelRefreshesSucceedOnlyOnce`, `BrokenRefreshTokenIsRejected` |
| FR-207 | `StolenRefreshTokenEndsTheSession`, `ImportantEventsAreLogged` |
| FR-208 | `SessionEndsAfterThirtyMinutes` |
| FR-209 | `NewStatusArrivesWithTheNextJwt` |
| FR-210 | `RefreshTokenIsHiddenInSafeCookie`, `RefreshTokenWorksOnlyForItsRole` |
| FR-211 | `ForeignSiteIsBlocked` |
| FR-212 | `LogoutStopsBothTokensAtOnce`, `LogoutWithoutSessionIsHarmless` |
| FR-213 | `NewLoginEndsPreviousSessionInTheSameBrowser` |
| FR-214 | `NewAccountIsAlwaysBronzeClient`, `LoginMustBeUniqueRegardlessOfLetterCase`, `StrangeLoginIsRejected` |
| FR-215 | `EasyPasswordsAreRejected`, `PasswordLengthIsLimited` |
| FR-216 | `OwnPasswordCanBeChanged`, `WrongCurrentPasswordChangesNothing` |
| FR-217 | `PasswordHashFollowsOwaspAdvice`, `SamePasswordGivesDifferentHashes` |
| FR-218 | `TooManyAttemptsAreStopped` |
| FR-219 | `UnknownAddressIsClosedByDefault`, `OnlyChosenRolesMayEnter`, `EveryAddressIsOnTheList` |
| FR-220 | `ChangedAccountStopsLoginInProgress` |

## [03-accounts](03-accounts/spec.md)

| FR | Testy |
|---|---|
| FR-301 | `AdminSeesAllAccountsWithoutPasswords` |
| FR-302 | `AdminAddsAndDeletesStaff` |
| FR-303 | `AdminAddsAndDeletesStaff` |
| FR-304 | `AdminAddsAndDeletesStaff` |
| FR-305 | `LastAdminCannotBeDeleted`, `TwoAdminsCannotDeleteEachOther` |
| FR-306 | `ClientAccountCannotBeDeleted` |
| FR-307 | `AdminSetsPasswordForOthers` |
| FR-308 | `AdminCannotSkipOwnOldPassword` |
| FR-309 | `LibrarianSeesClientsAndTheirBooks` |
| FR-310 | `StaffChangesClientStatus`, `UnknownStatusIsRejected`, `OnlyClientsHaveStatus` |
| FR-311 | `OnlyChosenRolesMayEnter` |
| FR-312 | `StaffLoginMustBeUnique`, `WeakPasswordIsRejectedEverywhere` |

## [04-books](04-books/spec.md)

| FR | Testy |
|---|---|
| FR-401 | `LibraryStartsWithTwentyBooks`, `LibrarianAddsBook` |
| FR-402 | `LibrarianAddsBook`, `TitleMustHaveReasonableLength`, `BlankTitleIsRejected` |
| FR-403 | `ClientBorrowsAndReturnsBook`, `StatusDecidesHowManyBooksFit` |
| FR-404 | `ClientBorrowsAndReturnsBook`, `UnknownBookIsNotFound` |
| FR-405 | `StatusDecidesHowManyBooksFit`, `UnknownStatusHasNoLimit` |
| FR-406 | `NewStatusArrivesWithTheNextJwt` |
| FR-407 | `LowerStatusKeepsBooksButBlocksNewOnes` |
| FR-408 | `SameBookCannotBeBorrowedTwice`, `ManyClientsMayHaveTheSameBook` |
| FR-409 | `ForeignLoanIsOutOfReach` |
| FR-410 | `ParallelLoansDoNotExceedTheLimit` |

## [05-hosting](05-hosting/spec.md)

| FR | Testy |
|---|---|
| FR-501 | `ProductionWorksWithItsOwnFirstAdmin`, ręcznie: [uruchomienie](quickstart.md#uruchomienie) |
| FR-502 | `OnlyPageFilesAreServed` |
| FR-503 | `EveryResponseHasSecurityHeaders` |
| FR-504 | `BrokenJsonIsExplained`, `WrongValueRevealsNothing`, `UnexpectedErrorRevealsNothing` |
| FR-505 | `HugeRequestIsRejected` |
| FR-506 | `ImportantEventsAreLogged`, `SecretsAreNeverLogged`, `FakeEntriesCannotBeInjected` |
| FR-507 | `WrongTokenSettingsStopTheProgram`, `ProductionNeedsItsOwnFirstAdmin` |
| FR-508 | `OnlyPageFilesAreServed` |
| FR-509 | `ForeignHostNameIsRejected` |
| FR-510 | `UnknownStatusIsRejected`, `JwtSaysWhoTheUserIs` |
| FR-511 | `ProductionNeedsItsOwnFirstAdmin`, `ProductionWorksWithItsOwnFirstAdmin` |

## [06-web-page](06-web-page/spec.md)

| FR | Testy |
|---|---|
| FR-601 | `ClientBorrowsUpToTheLimitAndReturns`, `LibrarianSeesClientsAndAddsBooks`, `AdminDeletesStaffAndSetsPasswords` |
| FR-602 | `ClientSeesStatusChangedByAdmin` |
| FR-603 | `JwtIsRefreshedByItself` |
| FR-604 | `ExpiredJwtIsExchangedOnDemand` |
| FR-605 | `JwtIsRefreshedByItself` |
| FR-606 | `ExpiredJwtIsExchangedOnDemand` |
| FR-607 | `ReopenedPageReturnsToSession` |
| FR-608 | `TwoTabsShareOneSession` |
| FR-609 | `ClientBorrowsUpToTheLimitAndReturns` |
| FR-610 | `LibrarianSeesClientsAndAddsBooks` |
| FR-611 | `AdminDeletesStaffAndSetsPasswords` |
| FR-612 | `UserChangesOwnPassword`, `LogoutClearsThePage` |
| FR-613 | `LogoutClearsThePage` |
| FR-614 | `ClientBorrowsUpToTheLimitAndReturns` |
| FR-615 | `LibrarianSeesClientsAndAddsBooks` |
| FR-616 | `PageFitsOnPhone`, ręcznie: [klawiatura](06-web-page/quickstart.md#sprawdzenie-ręczne) |
| FR-617 | `ClientSeesStatusChangedByAdmin` |
| FR-618 | `EveryMessageIsDescribed` i przegląd |

## [07-postman](07-postman/spec.md)

| FR | Testy |
|---|---|
| FR-701 | `CollectionsUseEveryAddress` |
| FR-702 | ręcznie: [uruchomienie kolekcji](07-postman/quickstart.md) |
| FR-703 | `CollectionsUseEveryAddress` |
| FR-704 | `RefreshScriptMatchesTheContract`, ręcznie: [zabawa z tokenami](07-postman/quickstart.md#zabawa-z-tokenami) |
| FR-705 | `EveryRequestIsDescribed`, `ScriptsAreTestedAndExplained` |
| FR-706 | `ScriptsAreTestedAndExplained`, `RefreshScriptMatchesTheContract` |
| FR-707 | ręcznie: [pierwszy raz](07-postman/quickstart.md#pierwszy-raz) |

## [08-tests](08-tests/spec.md)

| FR | Testy |
|---|---|
| FR-801 | `JwtWorksForFifteenSeconds`: przesuwa zegar zamiast czekać |
| FR-802 | [testy strony](08-tests/contracts/tests-page.md) |
| FR-803 | [testy zgodności](08-tests/contracts/tests-project.md) |
| FR-804 | [psucie kodu na próbę](08-tests/tasks.md) |
| FR-805 | [jedno polecenie](08-tests/quickstart.md) |
| FR-806 | budowanie bez ostrzeżeń |

## [09-skills](09-skills/spec.md)

| FR | Testy |
|---|---|
| FR-901 | `SkillsMatchTheirContract` |
| FR-902 | `SkillsMatchTheirContract` |
| FR-903 | `EveryLinkWorks`, `EveryDocumentCanBeReached` |

## [10-docs](10-docs/spec.md)

| FR | Testy |
|---|---|
| FR-1001 | `EveryPageIsOneClickFromTheIndex`, `EveryFileIsDescribed` |
| FR-1002 | `EveryPageIsOneClickFromTheIndex`, `EveryTileOpensItsPage` |
| FR-1003 | `PageMatchesItsDescription` |
| FR-1004 | `LineNumbersAreTrue` i przegląd |
| FR-1005 | `ManualListsEveryRequest` i przegląd |
| FR-1006 | `DocsStylesMatchTheirContract`, `DocsFitOnSmallPhone`, ręcznie: [wydruk](10-docs/quickstart.md#sprawdzenie-ręczne) |
| FR-1007 | `EveryTileOpensItsPage`, `IndexMatchesTheContract`, `PageMatchesItsDescription` (w opisie stron nie ma skryptów ani plików z internetu) |
| FR-1008 | `IndexMatchesTheContract`, `PageMatchesItsDescription`, `DocsStylesMatchTheirContract` |
| FR-1009 | `EveryStatementIsExplained`, `EveryTagIsExplained` |
| FR-1010 | `ReadmeLeadsToTheDocs` |
| FR-1011 | `PageMatchesItsDescription`, `EveryRequirementIsTraced` |
| FR-1012 | `ServerPageTellsTheTruth`, ręcznie: [uruchomienie i wyłączenie serwera](10-docs/quickstart.md#sprawdzenie-ręczne) |
| FR-1013 | `PageMatchesItsDescription`, `EveryPageIsOneClickFromTheIndex`, `EveryTileOpensItsPage`, `DocsFitOnSmallPhone`, ręcznie: [przegląd lekcji](10-docs/quickstart.md#przegląd-lekcji) |
| FR-1014 | `EveryLinkWorks` sprawdza, czy pliki z kodem istnieją, a [przegląd lekcji](10-docs/quickstart.md#przegląd-lekcji), czy klasy i metody się zgadzają |
| FR-1015 | `EveryTagIsExplained`, `EveryLinkWorks`, `EveryFileIsDescribed`, ręcznie: [przegląd lekcji](10-docs/quickstart.md#przegląd-lekcji) |
| FR-1016 | przegląd: żaden nowy test nie dotyczy lekcji ani rysunków, a testy dokumentacji są bez zmian |
