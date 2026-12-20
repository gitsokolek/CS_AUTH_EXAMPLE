# Bezpieczeństwo według OWASP (Security)

↑ [Specyfikacja](../spec.md) · [Mapa dokumentów](../../README.md) · [Adresy API](README.md)

Punktem odniesienia jest OWASP ASVS 5.0.0. Spełniamy cały poziom 1 i poziom 2 poza [wyjątkami](#wyjątki), które wynikają z tego, że to małe demo do nauki.

## Jak bronimy się przed typowymi atakami

| Atak | Obrona | Gdzie |
|---|---|---|
| podrobienie JWT | podpis HMAC-SHA256 losowym kluczem, jedna dozwolona metoda podpisu, sprawdzanie rodzaju, wystawcy, odbiorcy i czasu | [02-auth](../02-auth/spec.md) |
| kradzież JWT | bilet żyje 15 sekund i jest tylko w pamięci strony | [02-auth](../02-auth/spec.md) |
| kradzież refresh tokena | ciasteczko `HttpOnly`, token jednorazowy, a drugie użycie kończy sesję | [02-auth](../02-auth/spec.md) |
| zgadywanie haseł | limit prób, wolny skrót hasła, odrzucanie łatwych haseł, taka sama odpowiedź na zły login i złe hasło | [02-auth](../02-auth/spec.md) |
| kradzież bazy | w bazie są tylko skróty haseł i refresh tokenów | [01-data](../01-data/spec.md) |
| wejście pod cudzy adres | każdy adres jest domyślnie zamknięty i ma listę ról | [adresy API](README.md) |
| sięganie po cudze dane | numer konta pochodzi z JWT, a nie z danych użytkownika | [04-books](../04-books/spec.md) |
| dopisanie sobie roli lub statusu | dane wejściowe nie mają takich pól | [02-auth](../02-auth/contracts/api.md) |
| cudzy skrypt na stronie (XSS) | dane wstawiamy tylko jako tekst, a CSP dopuszcza skrypty tylko z naszego serwera | [06-web-page](../06-web-page/spec.md) |
| żądanie z cudzej strony (CSRF) | `SameSite=Strict`, sprawdzanie nagłówków `Sec-Fetch-Site` i `Origin`, brak CORS | [02-auth](../02-auth/spec.md) |
| wstrzykiwanie SQL | zapytania układa EF Core i zawsze używa parametrów | [01-data](../01-data/spec.md) |
| kliknięcia naraz, żeby obejść limit | sprawdzenie i zapis w jednej transakcji | [04-books](../04-books/spec.md) |
| podsłuchiwanie | tylko https z TLS 1.2 lub 1.3 | [05-hosting](../05-hosting/spec.md) |
| zapychanie serwera | żądanie najwyżej 16 KB, limit prób logowania | [05-hosting](../05-hosting/spec.md) |
| szukanie słabych punktów po błędach | błędy bez szczegółów technicznych, serwer nie podaje swojej nazwy | [05-hosting](../05-hosting/spec.md) |
| dziurawe pakiety | NuGet sprawdza znane luki przy każdym budowaniu, a ostrzeżenie je zatrzymuje | [plan](../plan.md) |

## Zasady, które ASVS każe spisać

| Temat (numer ASVS) | Zasada |
|---|---|
| sprawdzanie danych (2.1.1) | Serwer sprawdza każde pole. Zasady stoją przy adresach w kontraktach modułów [02](../02-auth/contracts/api.md), [03](../03-accounts/contracts/api.md) i [04](../04-books/contracts/api.md). Formularze na stronie mają te same granice, ale tylko dla wygody. |
| ograniczenia biznesowe (2.1.3) | Limit książek zależy od statusu. Ostatniego admina nie da się skasować. |
| zgadywanie haseł (6.1.1) | Liczymy próby z jednego adresu IP w ciągu minuty: 10, a na komputerze programisty 30. Nie blokujemy kont, więc nikt nie zablokuje cudzego. |
| słowa zakazane w hasłach (6.1.2) | Lista jest w [02-auth](../02-auth/data-model.md#hasło). |
| drogi logowania (6.1.3) | Są tylko trzy adresy logowania. Wszystkie działają tak samo i mają ten sam limit. |
| czas sesji (7.1.1) | Najwyżej 30 minut od logowania, bez przedłużania. Osobnego limitu bezczynności nie ma, bo 30 minut to już krótko. |
| liczba sesji (7.1.2) | Konto może mieć wiele sesji, po jednej w każdej przeglądarce. Zmiana hasła kończy wszystkie. |
| uprawnienia (8.1.1) | [Tabela „Kto co może”](README.md#kto-co-może). Dane konta, których nie wolno zmienić: numer, login i rola. |
| klucze i algorytmy (11.1.1, 11.1.2) | Lista jest w [02-auth](../02-auth/data-model.md#klucze-i-algorytmy). |
| połączenia na zewnątrz (13.1.1) | Program z nikim się nie łączy. Przeglądarka też łączy się tylko z nim. |
| dane wrażliwe (14.1.1) | Lista jest w [modelu danych](../data-model.md#które-dane-są-wrażliwe). |
| luki w pakietach (15.1.1) | Poważną i krytyczną lukę usuwamy w 7 dni, inną w 30 dni. Przy każdej większej zmianie projektu podnosimy wersje pakietów. |
| kosztowne czynności (15.1.3) | Są dwie: liczenie skrótu hasła i ocena nowego hasła. Chroni je limit prób, a ocena obejmuje tylko 32 pierwsze znaki. |
| dziennik (16.1.1) | Co i gdzie zapisujemy, mówi [05-hosting](../05-hosting/contracts/configuration.md#dziennik). |

## Wyjątki

| ASVS | Czego brakuje | Dlaczego |
|---|---|---|
| 3.4.1 | Na komputerze programisty nie ma nagłówka HSTS. | Objąłby cały `localhost`, więc przeszkadzałby innym projektom. Poza trybem Development jest włączony na rok. |
| 6.3.2 | W trybie Development istnieje konto admin/admin. | Prosi o to wymaganie 3.3. Na prawdziwym serwerze takie konto nie powstanie. |
| 6.2.12 | Hasła porównujemy z wbudowaną listą 30 tysięcy najpopularniejszych, a nie z bazą wszystkich wykradzionych haseł. | Pełna baza wymagałaby połączenia z internetem. |
| 6.3.3 | Nie ma drugiego składnika logowania, na przykład kodu z telefonu. | Wymagania mówią o zwykłym logowaniu hasłem. |
| 6.4.3 | Kto zapomni hasła, musi poprosić admina o nowe. | Bez adresów e-mail (wymaganie 3.2) nie da się tego zrobić samemu. |
| 7.4.5, 7.5.2 | Nie ma listy otwartych sesji. | Wszystkie sesje konta kończy zmiana hasła, własna albo zrobiona przez admina. |
| 2.4.1 | Limit prób mają tylko adresy z hasłem. | Reszta wymaga zalogowania, a każda odpowiedź jest mała. |
| 12.2.2 | Certyfikat https jest lokalny, wystawiony przez .NET. | Program działa tylko na własnym komputerze. |
| 15.1.2 | Nie ma osobnego pliku SBOM. | Zastępuje go [tabela pakietów](../plan.md#pakiety-i-ich-wersje). |
| 16.4.3 | Dziennik jest tylko w oknie konsoli. | Osobny system do zbierania dzienników byłby większy niż całe demo. |

**Opóźnienie zmiany statusu.** Nowy status działa dopiero z następnym JWT, czyli najpóźniej po 15 sekundach. To celowe, bo na tym polega demo (wymaganie 4.5). Kasowanie konta i zmiana hasła działają od razu.

**Gdy przed programem stanie serwer pośredniczący (proxy)**, trzeba włączyć przekazywanie prawdziwego adresu IP. Bez tego wszyscy użytkownicy dzieliliby jeden licznik prób.

## OWASP Top 10:2025

| Numer | Temat | Co robimy |
|---|---|---|
| A01 | zepsuta kontrola dostępu | zasada domyślna „zamknięte”, role przy każdym adresie, numer konta z JWT, ochrona przed CSRF |
| A02 | zła konfiguracja | nagłówki bezpieczeństwa, tylko cztery rodzaje plików, program nie rusza ze złymi ustawieniami |
| A03 | łańcuch dostaw | mało pakietów, stałe wersje, audyt luk przy budowaniu, Alpine.js z zapisaną sumą kontrolną |
| A04 | kryptografia | HMAC-SHA256, SHA-256, PBKDF2-HMAC-SHA512, losowanie z bezpiecznego generatora |
| A05 | wstrzykiwanie | EF Core z parametrami, na stronie tylko tekst, CSP |
| A06 | zły projekt | limity w transakcjach, spec-kit przed kodem |
| A07 | uwierzytelnianie | limit prób, mocne hasła, jednorazowe refresh tokeny, natychmiastowe wylogowanie |
| A08 | integralność | podpisany JWT, skrypty tylko z własnego serwera |
| A09 | dziennik | logowania, odmowy i zmiany są zapisane, a sekretów w nim nie ma |
| A10 | obsługa wyjątków | jeden format błędów bez szczegółów, a w razie wątpliwości odmowa |

## OWASP API Security Top 10 (2023)

| Numer | Co robimy |
|---|---|
| API1 cudze obiekty | wypożyczenia szukamy zawsze razem z numerem konta z JWT |
| API2 uwierzytelnianie | patrz A07 |
| API3 cudze pola | osobne rekordy na dane wchodzące i wychodzące, skrót hasła nigdy nie wychodzi |
| API4 zużycie zasobów | żądanie do 16 KB, hasło do 128 znaków, limit prób |
| API5 cudze funkcje | lista ról przy każdym adresie, sprawdzana testem `OnlyChosenRolesMayEnter` |
| API6 nadużycie procesów | limit zakładania kont, limit książek |
| API7 żądania w imieniu serwera | serwer nie wysyła żądań na zewnątrz |
| API8 konfiguracja | patrz A02 |
| API9 spis adresów | test `EveryAddressIsOnTheList` nie przepuści nieopisanego adresu |
| API10 cudze API | nie korzystamy z żadnego |
