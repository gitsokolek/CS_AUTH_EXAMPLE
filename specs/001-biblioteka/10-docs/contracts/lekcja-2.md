# Treść lekcji 2 „Po co są JWT i refresh tokeny” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Wstecz: [lekcja 1](lekcja-1.md) · Dalej: [lekcja 3](lekcja-3.md)

Pod kreską jest cała treść strony `docs/lekcja_2_po_co_tokeny.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md). Rysunek opisuje [kontrakt rysunków](rysunki.md).

---

Z lekcji 1 wiesz, że serwer nie pamięta, kto wysłał poprzednie żądanie, a dołączanie hasła do każdego żądania to zły pomysł. Ta lekcja wyjaśnia, jak radzą sobie z tym dwa tokeny: JWT i refresh token. Token to napis, który coś udowadnia, tak jak bilet udowadnia, że zapłaciłeś za wejście.

**W tej lekcji:**

1. [Bilet zamiast hasła](#bilet)
2. [Z czego składa się JWT](#budowa)
3. [Podpis, którego nie da się podrobić](#podpis)
4. [Dlaczego JWT żyje tak krótko](#krotko)
5. [Refresh token, czyli kwit na nowy bilet](#kwit)
6. [Dwa tokeny w jednej tabeli](#porownanie)
7. [Dlaczego nie jeden token](#dlaczego-dwa)
8. [Gdzie przeczytać więcej](#wiecej)

<a id="bilet"></a>
## Bilet zamiast hasła

Pomyśl o kinie. W kasie płacisz raz, a potem przy wejściu na salę pokazujesz już tylko bilet. Bileter nie dzwoni do kasy, żeby zapytać, czy bilet jest prawdziwy. Poznaje to po znaku, który umie zrobić tylko kasa, i patrzy, czy seans jeszcze się nie skończył.

JWT, czyli JSON Web Token, to właśnie taki bilet. Serwer daje go po zalogowaniu. Na bilecie są napisy: kim jesteś, jaką masz rolę i do kiedy bilet działa. Serwer podpisuje bilet, więc przy każdym następnym żądaniu sprawdza tylko podpis i godzinę. Nie pyta o hasło i nie zagląda do bazy danych, dlatego robi to bardzo szybko.

<a id="budowa"></a>
## Z czego składa się JWT

JWT to trzy kawałki tekstu połączone kropkami: **nagłówek**, **treść** i **podpis**. JWT z tej aplikacji ma około 380 znaków i zaczyna się tak: `eyJhbGciOiJIUzI1NiIsInR5cCI6ImF0K2p3dCJ9.eyJhdWQiOi…`.

Każdy kawałek to bajty zapisane w Base64url. Bajt to najmniejsza porcja danych w komputerze, czyli liczba od 0 do 255. Base64url zamienia dowolne bajty na litery, cyfry, myślnik i podkreślenie, żeby bilet dało się przesłać jako zwykły tekst. To nie jest szyfrowanie. Każdy może zamienić te znaki z powrotem i przeczytać, co jest w środku. Robi to strona w panelu „Twój JWT”: plik [`js/jwt.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/jwt.js), funkcja `readClaims`.

[<img src="rysunki/budowa_jwt.svg" alt="JWT rozcięty na trzy części: nagłówek, treść i podpis. Pod każdą częścią jej odczytana zawartość, a pod podpisem przepis, jak serwer go liczy." />](../../../../docs/rysunki/budowa_jwt.svg)

*Rysunek 1.* Trzy części JWT i to, co w nich jest. Kliknij rysunek, żeby zobaczyć go w pełnym rozmiarze.

- **Nagłówek** mówi, jak bilet jest podpisany: `{"alg": "HS256", "typ": "at+jwt"}`. `HS256` to metoda podpisu HMAC-SHA256, a `at+jwt` znaczy „JWT, który jest biletem wstępu”. Po angielsku bilet wstępu to *access token*, stąd litery `at`.
- **Treść** to napisy na bilecie, fachowo *claims*. Są zapisane w JSON-ie. Opisuje je tabela poniżej.
- **Podpis** to znak, który umie zrobić tylko serwer. Opisuje go następna część lekcji.

### Napisy na bilecie

| Napis | Co znaczy | Przykład |
|---|---|---|
| `sub` | numer konta, po angielsku *subject*, czyli „kogo dotyczy” | `1` |
| `name` | login | `admin` |
| `role` | rola: od niej zależy, co wolno | `admin` |
| `status` | status klienta: od niego zależy limit książek. Mają go tylko klienci | `bronze` |
| `sid` | numer sesji, czyli jednego zalogowania | `5b1d0c3e-…-…4c5d6e` |
| `jti` | numer tego jednego biletu | `a3f09d12-…` |
| `iss` | kto wydał bilet, po angielsku *issuer* | `biblioteka` |
| `aud` | dla kogo jest bilet, po angielsku *audience* | `biblioteka-api` |
| `iat` | kiedy bilet wydano, po angielsku *issued at* | `1797860990` |
| `nbf` | od kiedy działa, po angielsku *not before* | `1797860990` |
| `exp` | do kiedy działa, po angielsku *expires* | `1797861005`, czyli 15 sekund później |

Czas jest zapisany jako liczba sekund, które minęły od początku 1970 roku. Tak umówili się twórcy standardu. Nazwy `iss`, `sub`, `aud`, `exp`, `nbf`, `iat` i `jti` ustala standard JWT, a pozostałe dobrał ten projekt. Bilet z tymi napisami robi plik [`Auth/JwtIssuer.cs`](../../../../docs/../src/Biblioteka.Api/Auth/JwtIssuer.cs), klasa `JwtIssuer`, metoda `Create`.

<a id="podpis"></a>
## Podpis, którego nie da się podrobić

Podpis powstaje tak: serwer bierze nagłówek i treść biletu, dokłada swój tajny klucz i z tej mieszanki liczy skrót. Skrót to odcisk palca tekstu. Z tekstu łatwo go policzyć, ale z odcisku nie da się odtworzyć tekstu, a zmiana jednej litery daje zupełnie inny odcisk. Ten przepis nazywa się HMAC-SHA256.

Przy każdym żądaniu serwer liczy odcisk jeszcze raz i porównuje go z podpisem na bilecie. Gdy ktoś zmieni choć jedną literę treści, na przykład `"role": "client"` na `"role": "admin"`, odciski się nie zgodzą. Nowego, pasującego podpisu ten ktoś nie policzy, bo nie zna klucza.

Tajny klucz to 32 losowe bajty. Serwer losuje go przy każdym uruchomieniu i trzyma tylko w pamięci, więc nie ma go w żadnym pliku: [`Auth/TokensSetup.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokensSetup.cs), klasa `TokensSetup`, metoda `AddTokens`. Skutek: po ponownym uruchomieniu serwera żaden stary JWT już nie działa.

> Zapamiętaj: JWT każdy może przeczytać, ale nikt poza serwerem nie może go zmienić ani zrobić od nowa. Dlatego w JWT nie wolno zapisywać tajemnic, na przykład hasła.

<a id="krotko"></a>
## Dlaczego JWT żyje tak krótko

JWT to bilet na okaziciela. Serwer nie sprawdza, kto go pokazuje, tylko czy bilet jest prawdziwy i ważny. Kto ukradnie bilet, może go używać jak właściciel. Do tego raz wydanego biletu nie da się „odpodpisać”: podpis zostaje dobry aż do godziny zapisanej w `exp`.

Dlatego bilet żyje krótko. Złodziej ma mało czasu, a nowa rola albo nowy status szybko trafiają na nowy bilet. W prawdziwych aplikacjach JWT działa zwykle kilka minut. Tutaj tylko 15 sekund, żeby wszystko działo się na twoich oczach. O to prosi wymaganie 4.3, a ustawia to `AccessTokenLifetime` w pliku [`appsettings.json`](../../../../docs/../src/Biblioteka.Api/appsettings.json). Klasa `TokenSettings` z pliku [`Auth/TokenSettings.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokenSettings.cs) pozwala tam na JWT od 1 sekundy do 5 minut i na sesję najwyżej na dobę. Przy złych wartościach serwer nie wystartuje, więc literówka nie zrobi z biletu na 15 sekund biletu na 15 godzin.

<a id="kwit"></a>
## Refresh token, czyli kwit na nowy bilet

Krótki bilet ma wadę: co 15 sekund trzeba by podawać hasło. Rozwiązaniem jest drugi token, refresh token. To **kwit na nowy bilet**. Kto odda kwit w specjalnym okienku, dostaje nowy bilet i nowy kwit. Każdy kwit działa tylko raz. Wymiana kwitu na nowy przy każdym użyciu nazywa się rotacją.

Refresh token w tej aplikacji wygląda tak: `5b1d0c3e…4c5d6e.Qm9uam91…r0kXy9Zq`. Przed kropką jest numer sesji (32 znaki), a po kropce 32 losowe bajty zapisane w Base64url (43 znaki). Numer sesji mówi serwerowi, gdzie szukać, a losowa część udowadnia, że kwit jest prawdziwy. Kwit nie ma w środku żadnych napisów ani podpisu. Serwer rozpoznaje go po tym, że ma u siebie zapisany jego skrót.

Kwit działa najdłużej do końca sesji. Sesja to jedna wizyta: od zalogowania do wylogowania, ale najwyżej 30 minut. Odświeżanie nie przesuwa tego końca. Po 30 minutach trzeba znowu podać hasło. Ustawia to `RefreshTokenLifetime` w pliku `appsettings.json`.

<a id="porownanie"></a>
## Dwa tokeny w jednej tabeli

| Pytanie | JWT, czyli bilet | Refresh token, czyli kwit |
|---|---|---|
| Do czego służy? | wchodzi się z nim pod adresy API | wymienia się go na nowy bilet i nowy kwit |
| Jak długo działa? | 15 sekund | jeden raz, najdłużej do końca sesji |
| Co ma w środku? | napisy i podpis | numer sesji i losową część |
| Gdzie leży? | w pamięci strony, w klasie `Session` z pliku `js/session.js` | w ciasteczku `HttpOnly`, którego strona nie widzi |
| Komu się go pokazuje? | każdemu adresowi API, w nagłówku `Authorization` | trafia do serwera z każdym żądaniem, ale czytają go tylko adresy `/login`, `/refresh` i `/logout` |
| Jak serwer go sprawdza? | liczy podpis i patrzy na zegar, bez bazy danych | szuka jego skrótu w tabeli `Sessions` w bazie |
| Czy można go cofnąć od razu? | tylko listą zakończonych sesji (lekcja 3) | tak, wystarczy skasować wiersz sesji w bazie |

<a id="dlaczego-dwa"></a>
## Dlaczego nie jeden token

- **Jeden długi JWT**: złodziej miałby go na długo, nie dałoby się go łatwo cofnąć, a nowy status czekałby do końca jego życia.
- **Sam kwit, bez biletu**: serwer przy każdym żądaniu musiałby szukać kwitu w bazie danych, a skoro kwit działa raz, trzeba by go wymieniać po każdym żądaniu.
- **Dwa tokeny** łączą zalety. Bilet szybko się sprawdza i żyje krótko. Kwit jest schowany przed skryptami, serwer sprawdza go rzadko i można go cofnąć w każdej chwili.

Inne aplikacje używają zwykłej sesji: ciasteczka z numerem, który serwer przy każdym żądaniu sprawdza w bazie. To też dobre rozwiązanie. Ten projekt pokazuje JWT, bo o to prosi wymaganie 1.2. Czym sesja w tym projekcie różni się od zwykłej, wyjaśnia strona [Opis plików](../../../../docs/opis_plików.html), w części „Czy w tym projekcie jest więc sesja?”.

<a id="wiecej"></a>
## Gdzie przeczytać więcej

Strony są po angielsku.

- [Wprowadzenie do JWT](https://www.jwt.io/introduction) na stronie jwt.io. Uwaga: nie wklejaj prawdziwych tokenów do stron w internecie. Ktoś mógłby je przeczytać albo ich użyć.
- [RFC 7519](https://www.rfc-editor.org/rfc/rfc7519.html), czyli standard JWT. Listę napisów podaje jego [część 4.1](https://www.rfc-editor.org/rfc/rfc7519.html#section-4.1).
- [RFC 9068](https://www.rfc-editor.org/rfc/rfc9068.html): JWT jako bilet wstępu. Stąd w nagłówku `typ` równy `at+jwt`.
- [RFC 6749, część 1.5](https://www.rfc-editor.org/rfc/rfc6749.html#section-1.5): skąd się wziął refresh token. To część standardu OAuth 2.0.
- [Base64](https://developer.mozilla.org/en-US/docs/Glossary/Base64) w MDN i [Base64url w RFC 4648](https://www.rfc-editor.org/rfc/rfc4648.html#section-5).
- [HMAC](https://en.wikipedia.org/wiki/HMAC) w Wikipedii.

[← Lekcja 1](../../../../docs/lekcja_1_podstawy.html) · Dalej: [Lekcja 3. Wydawanie, odświeżanie i unieważnianie →](../../../../docs/lekcja_3_życie_tokenów.html)
