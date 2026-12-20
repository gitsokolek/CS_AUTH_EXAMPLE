# Testy strony w przeglądarce

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Folder `tests/Biblioteka.E2E`. Każdy test ma własny serwer, własną bazę i własne okno. Tylko `OfflineDocsTests` nie ma serwera ani bazy, bo dokumentacja działa bez nich.

## `OfflineDocsTests.cs`

Testy dokumentacji HTML z folderu `docs`. Oglądają ją tak jak człowiek: prosto z dysku, bez serwera i bez internetu (wymagania 10.1 i 10.2).

| Test | Co sprawdza |
|---|---|
| `EveryTileOpensItsPage` | Każdy kafelek otwiera stronę o tym samym tytule, a pasek na górze i stopka prowadzą z powrotem. |
| `DocsFitOnSmallPhone` | Na najmniejszym telefonie żadnej strony nie trzeba przesuwać w bok. |

## `RealServerTests.cs`

Testy ustawień, które działają tylko na prawdziwym serwerze Kestrel, a nie w szybkich testach.

| Test | Co sprawdza |
|---|---|
| `ServerDoesNotIntroduceItself` | Serwer nie podaje swojej nazwy, bo ułatwiłaby szukanie dziur. |
| `HugeRequestIsRejected` | Ogromne żądanie odpada, zanim zajmie pamięć serwera (OWASP API4). |

## `RoleTests.cs`

Testy tego, co na stronie robią klient, bibliotekarz i admin (rozdział 3 wymagań).

| Test | Co sprawdza |
|---|---|
| `ClientBorrowsUpToTheLimitAndReturns` | Klient zakłada konto, wypożycza książki aż do limitu i jedną oddaje. |
| `LibrarianSeesClientsAndAddsBooks` | Bibliotekarz widzi klientów z ich książkami, zmienia status i dodaje książkę, a złośliwy tytuł jest zwykłym tekstem. |
| `AdminDeletesStaffAndSetsPasswords` | Admin kasuje pracownika dopiero po drugim kliknięciu i ustawia innym nowe hasła. |
| `UserChangesOwnPassword` | Po zmianie własnego hasła trzeba zalogować się nowym. |
| `PageFitsOnPhone` | Strona mieści się na ekranie telefonu, nie trzeba jej przesuwać w bok, a krótkie napisy nie są połamane. |

## `TokenTests.cs`

Testy tego, co strona robi z tokenami. To najważniejsza część demo (wymagania 4.4 i 4.5).

| Test | Co sprawdza |
|---|---|
| `JwtIsRefreshedByItself` | Gdy JWT straci ważność, strona sama zdobywa nowy, a użytkownik niczego nie musi robić. |
| `ExpiredJwtIsExchangedOnDemand` | Gdy automatyczne odświeżanie jest wyłączone, strona odświeża JWT dopiero po odmowie serwera. |
| `ReopenedPageReturnsToSession` | Po ponownym otwarciu strony nie trzeba podawać hasła, choć JWT nigdzie nie jest zapisany. |
| `TwoTabsShareOneSession` | Dwie karty mają wspólny refresh token, ale nie zużywają go sobie nawzajem. |
| `ClientSeesStatusChangedByAdmin` | Admin zmienia status, a klient widzi efekt bez ponownego logowania, w lewym górnym rogu (wymagania 4.5 i 6.2). |
| `LogoutClearsThePage` | Po wylogowaniu na stronie nie zostają żadne dane, a ponowne otwarcie strony nie przywraca sesji. |
