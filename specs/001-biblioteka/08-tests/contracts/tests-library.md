# Testy kont, książek i serwera

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Foldery `Accounts`, `Books` i `Hosting` w `tests/Biblioteka.Tests`.

## `AdminTests.cs`

Testy tego, co wolno adminowi (wymagania od 3.3 do 3.6).

| Test | Co sprawdza |
|---|---|
| `FirstAdminExistsFromTheStart` | Pierwszy admin istnieje od razu po starcie programu (wymaganie 3.3). |
| `AdminSeesAllAccountsWithoutPasswords` | Admin widzi wszystkie konta, ale żadnego hasła ani skrótu. |
| `AdminAddsAndDeletesStaff` | Admin dodaje i kasuje adminów i bibliotekarzy, a skasowany natychmiast traci dostęp (wymagania 3.4 i 3.5). |
| `StaffLoginMustBeUnique` | Dwóch pracowników nie może mieć tego samego loginu. |
| `LastAdminCannotBeDeleted` | Ostatniego admina nie da się skasować, bo nikt nie mógłby już zarządzać kontami. |
| `TwoAdminsCannotDeleteEachOther` | Gdy dwóch ostatnich adminów kasuje się nawzajem w tej samej chwili, jeden i tak zostaje. |
| `ClientAccountCannotBeDeleted` | Admin nie kasuje kont klientów, bo specyfikacja na to nie pozwala. |
| `AdminSetsPasswordForOthers` | Admin ustawia nowe hasło innemu adminowi, bibliotekarzowi i klientowi (wymagania 3.4 i 3.6). |
| `AdminCannotSkipOwnOldPassword` | Swojego hasła admin nie zmieni bez podania starego. |
| `WeakPasswordIsRejectedEverywhere` | Słabego hasła nie ustawi nawet admin. |
| `UnknownAccountIsNotFound` | Konto, którego nie ma, to zwykłe „nie znaleziono”. |

## `ClientTests.cs`

Testy listy klientów i zmiany ich statusu (wymagania 3.7, 3.10 i 3.11).

| Test | Co sprawdza |
|---|---|
| `LibrarianSeesClientsAndTheirBooks` | Bibliotekarz widzi klientów i to, jakie książki każdy z nich ma (wymaganie 3.10). |
| `StaffChangesClientStatus` | Status klienta zmienia i admin, i bibliotekarz (wymagania 3.7 i 3.11). |
| `UnknownStatusIsRejected` | Status, którego nie ma, odpada. |
| `OnlyClientsHaveStatus` | Status ma tylko klient. Pracownikowi ani nieistniejącemu kontu nie da się go nadać. |

## `BookTests.cs`

Testy kolekcji książek (wymagania 3.12 i 5.1).

| Test | Co sprawdza |
|---|---|
| `LibraryStartsWithTwentyBooks` | Na start w bibliotece jest 20 różnych książek (wymaganie 5.1). |
| `LibrarianAddsBook` | Bibliotekarz dodaje książkę, a klient od razu ją widzi (wymaganie 3.12). |
| `TitleMustHaveReasonableLength` | Książka bez tytułu albo z ogromnie długim tytułem odpada. |
| `BlankTitleIsRejected` | Tytuł z samych spacji to też brak tytułu. |

## `LoanTests.cs`

Testy wypożyczania, oddawania i limitów (wymagania 3.14, 3.15, 3.16 i 5.3).

| Test | Co sprawdza |
|---|---|
| `ClientBorrowsAndReturnsBook` | Klient wypożycza książkę, widzi ją u siebie i oddaje, bez pomocy bibliotekarza (wymagania 3.14 i 3.15). |
| `StatusDecidesHowManyBooksFit` | Status decyduje o limicie: bronze 3, silver 5, gold 10, platinum 15 (wymaganie 5.3). |
| `UnknownStatusHasNoLimit` | Nieznany status to błąd w programie, a nie „jakiś” limit. |
| `LowerStatusKeepsBooksButBlocksNewOnes` | Po obniżeniu statusu książki zostają, ale nowych nie można wypożyczać. |
| `ParallelLoansDoNotExceedTheLimit` | Szybkie klikanie nie pomoże przekroczyć limitu. |
| `SameBookCannotBeBorrowedTwice` | Tej samej książki nie da się wypożyczyć drugi raz. |
| `ManyClientsMayHaveTheSameBook` | Liczby egzemplarzy nie sprawdzamy, więc tę samą książkę może mieć wielu klientów (wymaganie 5.2). |
| `UnknownBookIsNotFound` | Książki, której nie ma, nie da się wypożyczyć. |
| `ForeignLoanIsOutOfReach` | Cudzych wypożyczeń nie da się ani zobaczyć, ani oddać (OWASP API1). |

## `AccessTests.cs`

Sprawdza, która rola może wejść pod który adres. Pilnuje też, żeby nikt nie zapomniał o żadnym adresie (OWASP A01).

| Test | Co sprawdza |
|---|---|
| `OnlyChosenRolesMayEnter` | Pod chroniony adres wchodzi tylko właściwa rola. |
| `EveryAddressIsOnTheList` | Na listach powyżej jest każdy adres programu. Nowy adres bez decyzji, kto może wejść, zatrzyma ten test. |
| `UnknownAddressIsClosedByDefault` | Nieznany adres jest zamknięty dla niezalogowanych, a zalogowany dowiaduje się, że nic tam nie ma. |

## `LogTests.cs`

Testy dziennika. Mają w nim być ważne zdarzenia, ale żadnych haseł ani tokenów (OWASP A09).

| Test | Co sprawdza |
|---|---|
| `ImportantEventsAreLogged` | W dzienniku widać logowania, odmowy i próbę użycia skradzionego tokena. |
| `SecretsAreNeverLogged` | Ktoś, kto przeczyta dziennik, nie pozna żadnego hasła ani tokena. |
| `FakeEntriesCannotBeInjected` | Nikt nie dopisze do dziennika fałszywego zdarzenia za pomocą dziwnego adresu. |

## `ServerTests.cs`

Testy ogólnego zachowania serwera: nagłówków, błędów, plików strony i ustawień.

| Test | Co sprawdza |
|---|---|
| `EveryResponseHasSecurityHeaders` | Nagłówki bezpieczeństwa są w każdej odpowiedzi: na stronie, w API i przy błędzie. |
| `OnlyPageFilesAreServed` | Strona działa pod adresem głównym, a pliki z ustawieniami są niedostępne (wymaganie 6.1). |
| `BrokenJsonIsExplained` | Zepsute dane to zwykły błąd 400 z wyjaśnieniem po polsku. |
| `WrongValueRevealsNothing` | Odpowiedź wskazuje złe pole, ale nie zdradza nazw klas ani języka programu (OWASP A10). |
| `UnexpectedErrorRevealsNothing` | Gdy w programie zdarzy się niespodziewany błąd, użytkownik nie widzi żadnych szczegółów (OWASP A10). |
| `ForeignHostNameIsRejected` | Serwer odpowiada tylko pod własną nazwą. |
| `ProductionNeedsItsOwnFirstAdmin` | Na prawdziwym serwerze nie ma konta admin/admin. Bez podania własnych danych program nie wystartuje. |
| `ProductionWorksWithItsOwnFirstAdmin` | Po podaniu danych admina program w trybie Production działa i wymusza https. |
| `WrongTokenSettingsStopTheProgram` | Bezsensowne ustawienia tokenów zatrzymują program już przy starcie. |
