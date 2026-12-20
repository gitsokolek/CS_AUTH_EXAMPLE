# Testy logowania i tokenów

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Folder `tests/Biblioteka.Tests/Auth`.

## `JwtTests.cs`

Testy strażnika, który sprawdza JWT. Próbujemy go oszukać na wiele sposobów.

| Test | Co sprawdza |
|---|---|
| `JwtWorksForFifteenSeconds` | JWT działa 15 sekund i ani chwili dłużej (wymaganie 4.3). |
| `UnchangedRecipeIsAccepted` | Próba kontrolna. Bilet zrobiony przez test bez żadnej zmiany jest przyjmowany. |
| `ForgedJwtIsRejected` | Każdy podrobiony bilet odpada. |
| `OnlyOneSigningMethodIsAllowed` | Strażnik uznaje tylko jedną metodę podpisu. Z długiej listy złodziej wybrałby najsłabszą (OWASP ASVS 9.1.2). |
| `ChangedRoleBreaksTheSignature` | Klient nie zostanie adminem, gdy przerobi napis na swoim bilecie. |

## `LoginTests.cs`

Testy logowania, wylogowania i ciasteczka z refresh tokenem.

| Test | Co sprawdza |
|---|---|
| `EachRoleLogsInOnlyAtItsOwnAddress` | Każda rola loguje się tylko na swoim adresie (wymaganie 4.1). |
| `WrongPasswordAndUnknownLoginGiveTheSameAnswer` | Odpowiedź nie zdradza, czy zły był login, czy hasło. |
| `ChangedAccountStopsLoginInProgress` | Gdy admin zmieni hasło albo skasuje konto w chwili, gdy ktoś loguje się starym hasłem, sesja nie powstaje. |
| `JwtSaysWhoTheUserIs` | W JWT jest napisane, kim jest użytkownik, a bilet działa 15 sekund (wymagania 4.3 i 5.3). |
| `RefreshTokenIsHiddenInSafeCookie` | Refresh token jest tylko w ciasteczku, do którego nie ma dostępu żaden skrypt. |
| `NewLoginEndsPreviousSessionInTheSameBrowser` | Ponowne logowanie w tej samej przeglądarce zamyka starą sesję. |
| `LogoutStopsBothTokensAtOnce` | Po wylogowaniu od razu przestaje działać i JWT, i refresh token, choć zegar nie ruszył. |
| `LogoutWithoutSessionIsHarmless` | Wylogowanie kogoś, kto nie jest zalogowany, nie jest błędem. |

## `PasswordTests.cs`

Testy haseł: ich siły, skrótów i zmiany własnego hasła.

| Test | Co sprawdza |
|---|---|
| `OwnPasswordCanBeChanged` | Każdy może zmienić swoje hasło, a wtedy kończą się wszystkie jego sesje (wymaganie 3.9). |
| `WrongCurrentPasswordChangesNothing` | Bez znajomości starego hasła nie da się ustawić nowego. |
| `EasyPasswordsAreRejected` | Hasła łatwe do zgadnięcia odpadają, a dobre przechodzą. |
| `PasswordLengthIsLimited` | Hasło może mieć 128 znaków, ale nie więcej. |
| `PasswordHashFollowsOwaspAdvice` | Skrót hasła liczymy tak, jak zaleca OWASP: metodą PBKDF2-HMAC-SHA512 i 220 000 razy. |
| `SamePasswordGivesDifferentHashes` | Dwie osoby z tym samym hasłem mają w bazie różne skróty. |
| `UnknownLoginTakesTheSameWork` | Nieistniejący login kosztuje tyle samo pracy co złe hasło, więc czas odpowiedzi niczego nie zdradza. |

## `RateLimitTests.cs`

Test ograniczenia liczby prób logowania.

| Test | Co sprawdza |
|---|---|
| `TooManyAttemptsAreStopped` | Po kilku próbach serwer mówi „poczekaj”, i to na każdym adresie, na którym podaje się hasło. |

## `RefreshTests.cs`

Testy wymiany refresh tokena na nowy JWT. To najważniejsza część tego projektu (wymaganie 4.4).

| Test | Co sprawdza |
|---|---|
| `ExpiredJwtCanBeRefreshed` | Gdy JWT straci ważność, refresh token daje nowy, bez pytania o hasło. |
| `NewStatusArrivesWithTheNextJwt` | Zmiana statusu działa dopiero po odświeżeniu JWT. Na tym polega to demo (wymaganie 4.5). |
| `StolenRefreshTokenEndsTheSession` | Drugie użycie tego samego refresh tokena oznacza kradzież, więc kończy całą sesję. |
| `ParallelRefreshesSucceedOnlyOnce` | Gdy wiele żądań przyjdzie naraz z tym samym tokenem, uda się tylko jednemu. |
| `SessionEndsAfterThirtyMinutes` | Sesja trwa najwyżej 30 minut, nawet gdy ktoś ciągle odświeża JWT. |
| `RefreshTokenWorksOnlyForItsRole` | Refresh token klienta nie działa na adresie dla admina. |
| `BrokenRefreshTokenIsRejected` | Zepsuty refresh token to zwykła odmowa, a nie awaria programu. |
| `ForeignSiteIsBlocked` | Cudza strona nie może odświeżyć ani zakończyć sesji w imieniu użytkownika (atak CSRF). |
| `DatabaseKeepsOnlyTheHash` | W bazie nie ma refresh tokena, jest tylko jego skrót. |

## `RegistrationTests.cs`

Testy zakładania konta przez klienta (wymagania 3.13 i 4.2).

| Test | Co sprawdza |
|---|---|
| `NewAccountIsAlwaysBronzeClient` | Nowe konto zawsze ma rolę client i status bronze, nawet gdy ktoś próbuje wpisać sobie więcej. |
| `LoginMustBeUniqueRegardlessOfLetterCase` | „Ola” i „ola” to ten sam login, więc drugi raz nie da się go zająć. |
| `ParallelRegistrationsCreateOneAccount` | Gdy wiele osób naraz wybierze ten sam login, konto dostanie tylko jedna. |
| `StrangeLoginIsRejected` | Dziwne loginy odpadają. |
