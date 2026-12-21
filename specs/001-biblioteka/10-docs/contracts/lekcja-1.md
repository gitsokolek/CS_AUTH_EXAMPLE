# Treść lekcji 1 „Przeglądarka, serwer i rozmowa między nimi” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Dalej: [lekcja 2](lekcja-2.md)

Pod kreską jest cała treść strony `docs/lekcja_1_podstawy.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md).

---

To pierwsza z ośmiu lekcji o tokenach JWT i refresh tokenach. Token to cyfrowa przepustka, którą serwer daje po zalogowaniu. Oba rodzaje tokenów dokładnie wyjaśnia lekcja 2. Lekcje od 1 do 3 to teoria. Lekcje od 4 do 6 pokazują krok po kroku, co dzieje się w tej aplikacji. Lekcja 7 mówi, jak zbudować podobną aplikację, a lekcja 8 zbiera częste błędy i pytania sprawdzające. Czytaj je po kolei, bo każda korzysta z poprzednich. Każde nowe słowo jest wyjaśnione przy pierwszym użyciu.

Ścieżki do plików z kodem zaczynają się od folderu programu, czyli od `src/Biblioteka.Api`. Każda ścieżka jest odnośnikiem: kliknij ją, a przeglądarka pokaże plik. Przy ścieżce stoi zwykle klasa i metoda. Klasa to część programu z jednym zadaniem, na przykład „sprawdzaj hasła”. Metoda to jedna czynność tej klasy, na przykład „porównaj hasło z zapisanym”. Obiekt to jedna sztuka zrobiona według klasy, z którą program pracuje. Pole to schowek, w którym obiekt coś pamięta. Rekord to klasa, która tylko przechowuje dane.

**W tej lekcji:**

1. [Dwa programy: przeglądarka i serwer](#dwa-programy)
2. [Żądanie i odpowiedź](#zadanie)
3. [Serwer nie ma pamięci](#bez-pamieci)
4. [JSON, czyli zapis danych](#json)
5. [Nagłówki, które przenoszą tokeny](#naglowki)
6. [Ciasteczko](#ciasteczko)
7. [HTTPS, czyli szyfrowane połączenie](#https)
8. [Kim jesteś i co ci wolno](#kto-co)
9. [Gdzie przeczytać więcej](#wiecej)

<a id="dwa-programy"></a>
## Dwa programy: przeglądarka i serwer

Biblioteka to nie jeden program, tylko dwa, które ze sobą rozmawiają.

- **Front end**, czyli strona w przeglądarce. To pliki z folderu [`wwwroot`](../../../../docs/../src/Biblioteka.Api/wwwroot). Plik `index.html` mówi, co widać na ekranie. Pliki z folderu `js` to programy w języku JavaScript, który rozumie każda przeglądarka. Takie programy nazywa się skryptami. Plik [`js/app.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/app.js) mówi, co strona robi po kliknięciu. Plik [`js/session.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/session.js) rozmawia z serwerem i pilnuje tokenów. Plik [`js/jwt.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/jwt.js) odczytuje napisy z JWT. Przeglądarka pobiera te pliki z serwera i uruchamia je na komputerze użytkownika.
- **Back end**, czyli serwer. To program w języku C# z folderu `src/Biblioteka.Api`, zbudowany z ASP.NET Core, czyli z części platformy .NET do pisania serwerów. Gotowe części, które dokłada się do programu z internetu, na przykład część do sprawdzania JWT, nazywa się pakietami. Serwer pilnuje bazy danych, czyli tabel z kontami i książkami, sprawdza hasła i wydaje tokeny. Logowaniem i tokenami zajmuje się folder [`Auth`](../../../../docs/../src/Biblioteka.Api/Auth), kontami [`Accounts`](../../../../docs/../src/Biblioteka.Api/Accounts), książkami [`Books`](../../../../docs/../src/Biblioteka.Api/Books), bazą danych [`Data`](../../../../docs/../src/Biblioteka.Api/Data), a ustawieniami serwera [`Hosting`](../../../../docs/../src/Biblioteka.Api/Hosting). Wszystko uruchamia plik [`Program.cs`](../../../../docs/../src/Biblioteka.Api/Program.cs). Jak włączyć serwer, mówi strona [Uruchamianie i wyłączanie](../../../../docs/uruchamianie_i_wyłączanie.html).

Serwer jest jak biblioteka z wieloma okienkami. Przeglądarka to czytelnik, który podchodzi do okienka, podaje karteczkę z prośbą i czeka na odpowiedź. Okienko to w programie adres API. API to zbiór adresów, pod które programy wysyłają żądania. Na przykład pod adresem `/api/books` dostaje się listę książek.

> Kod strony każdy może podejrzeć, a nawet zmienić u siebie w przeglądarce. Dlatego strona niczego nie pilnuje naprawdę. O tym, co komu wolno, zawsze decyduje serwer. Strona tylko ułatwia życie, na przykład chowa przyciski, których i tak nie wolno użyć.

<a id="zadanie"></a>
## Żądanie i odpowiedź

Przeglądarka i serwer rozmawiają w języku HTTP. Każda rozmowa ma dwie części: przeglądarka wysyła **żądanie**, a serwer odsyła **odpowiedź**. Serwer nigdy nie zaczyna rozmowy sam.

### Części żądania

| Część | Co mówi | Przykład z tej aplikacji |
|---|---|---|
| metoda | co chcesz zrobić: `GET` oglądać, `POST` wysłać coś nowego, `PUT` zmienić, `DELETE` skasować | `POST` |
| adres | do którego okienka idziesz | `/api/auth/client/login`, czyli logowanie klienta |
| nagłówki | dodatkowe informacje o żądaniu | `Content-Type: application/json`, czyli „w treści jest JSON” |
| treść | dane, które niesiesz | login i hasło |

### Kody odpowiedzi

Odpowiedź ma trzy części: kod, nagłówki i treść. Kod to liczba, która mówi, jak poszło. W lekcjach spotkasz takie kody:

| Kod | Co znaczy | Kiedy go zobaczysz |
|---|---|---|
| 200 | udało się, w treści są dane | po udanym logowaniu i odświeżeniu |
| 204 | udało się, nie ma nic do pokazania | po wylogowaniu |
| 401 | nie wiem, kim jesteś | po złym haśle albo bez ważnego JWT lub refresh tokena |
| 403 | nie wolno ci tego zrobić | gdy klient idzie pod adres admina albo gdy żądanie przyszło z cudzej strony |
| 429 | za dużo prób, poczekaj | po zbyt wielu logowaniach w ciągu minuty |

<a id="bez-pamieci"></a>
## Serwer nie ma pamięci

HTTP nie pamięta poprzednich rozmów. Każde żądanie przychodzi do serwera jak list od nieznajomego, nawet jeśli ten sam człowiek przysłał sekundę wcześniej sto innych. Serwer nie rozpoznaje nikogo po twarzy ani po głosie. Wie tylko to, co jest w samym żądaniu.

Dlatego każde żądanie, które wymaga zalogowania, musi samo udowodnić, kto je wysyła. Najprościej byłoby dołączać do każdego żądania login i hasło, ale to zły pomysł:

- hasło podróżowałoby tysiące razy, więc łatwiej byłoby je podsłuchać albo podejrzeć;
- strona musiałaby cały czas pamiętać hasło, a cudzy skrypt mógłby je stamtąd wynieść;
- dobre sprawdzanie hasła celowo trwa długo, żeby utrudnić zgadywanie, więc każde żądanie byłoby wolne;
- nie dałoby się nikogo wylogować bez zmiany jego hasła.

Rozwiązaniem są tokeny. Hasło podajesz raz, a w zamian dostajesz od serwera dowód, który pokazujesz przy następnych żądaniach. Tym zajmuje się lekcja 2.

<a id="json"></a>
## JSON, czyli zapis danych

Dane w treści żądań i odpowiedzi są zapisane w formacie JSON. To pary „nazwa: wartość” w nawiasach klamrowych, na przykład `{"login": "ola", "password": "moje-tajne-haslo"}`. Czytają go i ludzie, i programy. Po udanym logowaniu serwer odsyła taki JSON: `{"accessToken": "eyJhbGciOi…", "expiresInSeconds": 15}`, czyli JWT i liczbę sekund, przez które będzie działał. W JSON-ie zapisana jest też środkowa część samego JWT.

<a id="naglowki"></a>
## Nagłówki, które przenoszą tokeny

Tokeny podróżują w nagłówkach. Ważne są trzy:

- `Authorization: Bearer eyJ…` – tak strona pokazuje serwerowi JWT. Słowo *Bearer* znaczy „okaziciel”: kto ma bilet, ten wchodzi. Ten nagłówek dopisuje plik `js/session.js`, klasa `Session`, metoda `#send`. Znak `#` przed nazwą oznacza w JavaScripcie, że metoda jest prywatna, czyli używa jej tylko ta klasa.
- `Set-Cookie` – serwer każe nim przeglądarce schować ciasteczko. Tak przychodzi refresh token. Ten nagłówek przygotowuje plik [`Auth/RefreshCookie.cs`](../../../../docs/../src/Biblioteka.Api/Auth/RefreshCookie.cs), klasa `RefreshCookie`, metoda `Write`.
- `Cookie` – tym nagłówkiem przeglądarka sama, bez udziału strony, oddaje ciasteczka serwerowi, od którego je dostała.

<a id="ciasteczko"></a>
## Ciasteczko

Ciasteczko (po angielsku *cookie*) to karteczka, którą serwer daje przeglądarce. Przeglądarka chowa ją i sama pokazuje przy każdej następnej wizycie u tego samego serwera. Serwer może nadać ciasteczku cechy, które je chronią. Ciasteczko z refresh tokenem ma w tej aplikacji wszystkie cztery:

| Cecha | Co robi | Przed czym chroni |
|---|---|---|
| `HttpOnly` | żaden skrypt na stronie nie może odczytać ciasteczka | przed cudzym skryptem, który ktoś przemycił na stronę (atak XSS) |
| `Secure` | przeglądarka wysyła je tylko szyfrowanym połączeniem | przed podsłuchaniem po drodze |
| `SameSite=Strict` | przeglądarka nie dołącza go do żądań wysłanych z cudzej strony | przed cudzą stroną, która po cichu wysyła żądanie z twoimi ciasteczkami (atak CSRF) |
| `Expires` | data, po której przeglądarka wyrzuca ciasteczko | przed zbyt długim życiem: tu najwyżej 30 minut po zalogowaniu |

Nazwa ciasteczka zaczyna się od `__Host-`, na przykład `__Host-refresh-client`. Przeglądarka przyjmie ciasteczko o takiej nazwie tylko z cechą `Secure`, tylko od tego samego serwera i tylko dla wszystkich jego adresów naraz. Dzięki temu nikt nie podrzuci jej fałszywego ciasteczka o tej nazwie z innego adresu. Skutek: przeglądarka dołącza to ciasteczko do każdego żądania do tego serwera, ale czytają je tylko adresy logowania, odświeżania i wylogowania.

<a id="https"></a>
## HTTPS, czyli szyfrowane połączenie

Adres strony zaczyna się od `https://`. Literka „s” znaczy, że połączenie jest szyfrowane, a sposób szyfrowania nazywa się TLS. Nikt po drodze, na przykład w tej samej sieci Wi-Fi, nie odczyta hasła ani tokenów. Bez szyfrowania tokeny nie miałyby sensu, bo każdy podsłuchujący mógłby je skopiować. Serwer pozwala tylko na nowoczesne wersje szyfrowania: plik [`Hosting/ServerSetup.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/ServerSetup.cs), klasa `ServerSetup`, metoda `AddServer`.

Strona tej aplikacji ma adres `https://localhost:7443`. Słowo `localhost` znaczy „ten sam komputer”, a 7443 to numer portu, czyli drzwi, przez które serwer słucha.

<a id="kto-co"></a>
## Kim jesteś i co ci wolno

Przy logowaniu i tokenach ważne są dwa słowa:

- **Uwierzytelnianie** (po angielsku *authentication*) to sprawdzenie, **kim jesteś**. Tutaj najpierw loginem i hasłem, a potem przy każdym żądaniu przez JWT.
- **Autoryzacja** (po angielsku *authorization*) to sprawdzenie, **co ci wolno**. Tutaj decyduje o tym rola zapisana w JWT, a u klienta także status.

Jak w szkole: portier sprawdza legitymację, czyli kim jesteś. Czy wolno ci wejść do pokoju nauczycielskiego, zależy od tego, czy jesteś uczniem, czy nauczycielem.

W Bibliotece są trzy role. **Klient** (`client`) wypożycza i oddaje książki. **Bibliotekarz** (`librarian`) dodaje książki, widzi klientów i zmienia im status. **Admin** (`admin`) dodaje i kasuje konta pracowników, zmienia hasła i statusy. Klient ma status: `bronze`, `silver`, `gold` albo `platinum`. Od statusu zależy, ile książek może mieć naraz: 3, 5, 10 albo 15. Wszystko to opisują [wymagania projektu](../../../../docs/tokeny_jwt_-wymagania_projektu.html).

<a id="wiecej"></a>
## Gdzie przeczytać więcej

Strony są po angielsku, chyba że przy odnośniku jest napisane inaczej.

- [Przegląd HTTP](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Overview) w MDN, czyli w dokumentacji twórców przeglądarek.
- [Kody odpowiedzi HTTP](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status) w MDN.
- [Ciasteczka](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Cookies) i [nagłówek Set-Cookie](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie) w MDN.
- [Uwierzytelnianie w ASP.NET Core](https://learn.microsoft.com/pl-pl/aspnet/core/security/authentication/) i [autoryzacja w ASP.NET Core](https://learn.microsoft.com/pl-pl/aspnet/core/security/authorization/introduction) w dokumentacji Microsoftu, po polsku.
- [JSON](https://pl.wikipedia.org/wiki/JSON) w Wikipedii, po polsku.

Dalej: [Lekcja 2. Po co są JWT i refresh tokeny →](../../../../docs/lekcja_2_po_co_tokeny.html)
