# Treść lekcji 6 „Podróbki, kradzieże i unieważnianie” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Wstecz: [lekcja 5](lekcja-5.md) · Dalej: [lekcja 7](lekcja-7.md)

Pod kreską jest cała treść strony `docs/lekcja_6_podróbki.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md). Rysunki opisuje [kontrakt rysunków](rysunki.md).

---

Bilet do kina można podrobić, przerobić albo ukraść. Z tokenami jest tak samo. Ta lekcja pokazuje, kto i po co mógłby to robić, kiedy i jak serwer to wykrywa i jak tokeny przestają działać.

**W tej lekcji:**

1. [Kto i po co oszukuje](#po-co)
2. [Strażnik sprawdza każdy JWT](#straznik)
3. [Podrobiony albo przerobiony JWT](#podrobiony)
4. [Prawdziwy JWT w cudzych rękach](#skradziony-jwt)
5. [Podrobiony albo skradziony kwit](#kwit)
6. [Żądanie z cudzej strony](#cudza-strona)
7. [Unieważnianie krok po kroku](#uniewaznianie)
8. [Gdzie przeczytać więcej](#wiecej)

<a id="po-co"></a>
## Kto i po co oszukuje

Każdy klient widzi swój JWT w ramce „Twój JWT”. Kusi więc, żeby go przerobić:

- klient chce mieć rolę `admin`, żeby zmieniać hasła i statusy, tak jak ktoś, kto dopisuje sobie na bilecie „obsługa”;
- klient chce mieć status `platinum`, żeby wypożyczyć 15 książek zamiast 3, tak jak ktoś, kto poprawia na bilecie „ulgowy” na „VIP”;
- ktoś chce przesunąć godzinę `exp`, żeby bilet działał dłużej, tak jak ktoś, kto poprawia datę na bilecie miesięcznym;
- ktoś chce wpisać cudzy numer konta w `sub`, żeby udawać inną osobę.

Inni wolą ukraść prawdziwy token. Na każdą z tych prób aplikacja ma zabezpieczenie, a na większość także test, który je sprawdza.

<a id="straznik"></a>
## Strażnik sprawdza każdy JWT

[<img src="rysunki/straznik.svg" alt="Schemat blokowy strażnika: najpierw pytania o nagłówek Authorization, odczytanie JWT, podpis, napisy i listę zakończonych sesji, potem o to, czy adres wpuszcza gości i czy rola pasuje. Bez ważnego JWT adres dla zalogowanych daje 401, a zła rola 403." />](../../../../docs/rysunki/straznik.svg)

*Rysunek 1.* Co strażnik sprawdza przy każdym żądaniu. Romb to pytanie, a prostokąt to czynność. Kliknij rysunek, żeby zobaczyć go w pełnym rozmiarze.

Strażnik działa, zanim żądanie dotrze do kodu, który robi coś z książkami albo kontami. Plik [`Program.cs`](../../../../docs/../src/Biblioteka.Api/Program.cs) włącza go poleceniami `UseAuthentication` (kim jesteś) i `UseAuthorization` (co ci wolno), a reguły ustawia [`Auth/TokensSetup.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokensSetup.cs):

1. **Czy jest bilet?** Bez nagłówka `Authorization: Bearer …` z adresów API wpuszczane są tylko adresy logowania, odświeżania, wylogowania i zakładania konta. Wszystkie inne wymagają zalogowania, bo tak każe `SetFallbackPolicy` w metodzie `AddTokens`.
2. **Czy da się go odczytać?** Trzy części oddzielone kropkami, a w nich poprawny Base64url i JSON.
3. **Czy podpis się zgadza?** Metoda podpisu musi być `HS256` (`ValidAlgorithms`), a podpis musi pasować do klucza serwera (`IssuerSigningKey`).
4. **Czy napisy się zgadzają?** `typ` równy `at+jwt` (`ValidTypes`), `iss` równy `biblioteka` (`ValidIssuer`), `aud` równy `biblioteka-api` (`ValidAudience`) oraz `nbf` ≤ teraz < `exp` (metoda `IsWithin`).
5. **Czy sesja trwa?** Zdarzenie `OnTokenValidated` w metodzie `ConfigureJwt` sprawdza, czy numeru `sid` nie ma na liście zakończonych sesji (`EndedSessions`).
6. **Czy rola pasuje do adresu?** Metoda `RequireRole` mówi, które role wpuszczać pod dany adres. Na przykład `/api/admin` wpuszcza tylko admina: [`Accounts/AdminEndpoints.cs`](../../../../docs/../src/Biblioteka.Api/Accounts/AdminEndpoints.cs).

Gdy adres wymaga zalogowania, a któreś z pytań od 1 do 5 dostanie odpowiedź „nie”, serwer odpowiada kodem 401, czyli „nie wiem, kim jesteś”. Zła rola daje kod 403 i słowa „Twoja rola na to nie pozwala.”.

<a id="podrobiony"></a>
## Podrobiony albo przerobiony JWT

| Oszustwo | Co je zatrzymuje |
|---|---|
| zmiana roli, statusu, `exp` albo `sub` w treści | podpis pasował do starej treści, więc teraz się nie zgadza |
| własny bilet podpisany zgadniętym kluczem | klucza nie da się zgadnąć: ma 2 do potęgi 256 możliwości |
| bilet bez podpisu, z `"alg": "none"` | strażnik przyjmuje tylko `HS256` |
| bilet innego wystawcy albo dla innego programu | napisy `iss` i `aud` |
| inny rodzaj tokena | napis `typ` |
| bilet bez daty końca, bez daty początku albo z przyszłości | metoda `IsWithin` |

Klucz to 32 losowe bajty. Nawet milion milionów prób na sekundę nie wystarczyłby, żeby go zgadnąć przez czas o wiele dłuższy niż wiek Wszechświata. Bilet bez podpisu to stary podstęp: niektóre źle ustawione serwery wierzyły napisowi `"alg": "none"` i nie sprawdzały podpisu wcale.

Te próby naprawdę wykonują testy z pliku [`JwtTests.cs`](../../../../docs/../tests/Biblioteka.Tests/Auth/JwtTests.cs). Test `ForgedJwtIsRejected` robi osiem podróbek, `ChangedRoleBreaksTheSignature` zamienia rolę `client` na `admin`, a `OnlyOneSigningMethodIsAllowed` sprawdza, że strażnik zna tylko jedną metodę podpisu.

<a id="skradziony-jwt"></a>
## Prawdziwy JWT w cudzych rękach

Skradziony JWT jest prawdziwy, więc strażnik go przepuści, bo bilet jest na okaziciela. Dlatego aplikacja utrudnia kradzież i skraca czas, przez który łup jest coś wart:

- **HTTPS**: nikt nie podsłucha biletu po drodze.
- **Pamięć strony**: JWT nie leży w `localStorage`, skąd mógłby go odczytać każdy skrypt, i znika po zamknięciu karty.
- **Nagłówek CSP**, czyli zasady bezpieczeństwa treści: przeglądarka uruchamia tylko skrypty z plików naszego serwera, a nie te wklejone w treść strony ani pobrane z cudzych serwerów. Ustawia go [`Hosting/ServerPipeline.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/ServerPipeline.cs), metoda `UseSecurityHeaders`.
- **15 sekund życia**: po tym czasie bilet nic nie jest wart.
- **Lista zakończonych sesji**: po wylogowaniu bilet przestaje działać od razu, a nie dopiero po 15 sekundach.
- **Rola z biletu**: nawet prawdziwy bilet klienta nie otworzy adresów admina.

<a id="kwit"></a>
## Podrobiony albo skradziony kwit

Podrobić kwitu się nie da. Jego losowa część to 32 bajty, a serwer porównuje jej skrót ze skrótem zapisanym w bazie. Kwit klienta nie działa też pod adresem odświeżania admina, bo `SessionService.RefreshAsync` szuka sesji tylko wśród kont tej roli. Kwit z prawdziwym numerem sesji, ale z inną losową częścią, serwer traktuje tak jak zużyty kwit i kończy sesję. Lepiej wylogować kogoś niepotrzebnie, niż wpuścić złodzieja.

Kwit leży w ciasteczku `HttpOnly`, więc nie odczyta go żaden skrypt. Może go jednak skopiować ktoś, kto siedzi przy odblokowanym komputerze i otworzy narzędzia F12, albo szkodliwy program, który czyta pliki przeglądarki. Wtedy działa wykrywanie kopii.

[<img src="rysunki/kradziez_kwitu.svg" alt="Diagram sekwencji UML: złodziej pierwszy oddaje skradziony kwit i dostaje nowe tokeny. Potem strona Oli oddaje ten sam kwit. Serwer widzi drugie użycie, kończy sesję, a tokeny złodzieja przestają działać." />](../../../../docs/rysunki/kradziez_kwitu.svg)

*Rysunek 2.* Wykrycie skradzionego kwitu w języku UML. Ola i złodziej mają ten sam kwit, nazwany tu K1.

1. Złodziej oddaje K1 pierwszy. Serwer wymienia go na nowy bilet i nowy kwit K2, bo nie wie jeszcze o kradzieży.
2. Po chwili strona Oli też oddaje K1. W bazie jest już skrót K2, więc podmiana skrótu w metodzie `RefreshAsync` zmienia zero wierszy.
3. Kwit, którego użyto drugi raz, ma co najmniej dwóch właścicieli. Serwer nie wie, który z nich to złodziej, więc kończy całą sesję: kasuje jej wiersz i wpisuje jej numer na listę zakończonych sesji. Do dziennika serwera trafia ostrzeżenie „Refresh token użyty drugi raz. Kończę sesję konta …”.
4. Bilet złodzieja od razu przestaje działać, a jego K2 nie ma już sesji. Ola widzi formularz logowania i loguje się hasłem, którego złodziej nie zna.

Gdyby pierwsza była Ola, złodziej zostałby złapany przy swoim pierwszym podejściu i nie dostałby nic, a Ola musiałaby zalogować się ponownie. Bez wymiany kwitu przy każdym użyciu złodziej mógłby po cichu korzystać z niego do końca sesji. Sprawdzają to testy `StolenRefreshTokenEndsTheSession`, `BrokenRefreshTokenIsRejected` i `RefreshTokenWorksOnlyForItsRole` z pliku [`RefreshTests.cs`](../../../../docs/../tests/Biblioteka.Tests/Auth/RefreshTests.cs). Test `ParallelRefreshesSucceedOnlyOnce` pilnuje, żeby dwa jednoczesne żądania z tym samym kwitem nie przeszły oba, a test `DatabaseKeepsOnlyTheHash`, żeby w bazie był tylko skrót kwitu.

<a id="cudza-strona"></a>
## Żądanie z cudzej strony

Wyobraź sobie stronę z grą, która ukrywa przycisk wysyłający żądanie `POST https://localhost:7443/api/auth/client/logout`. Przeglądarka sama dokłada ciasteczka, więc taka strona mogłaby po cichu wysłać żądanie w twoim imieniu, na przykład wylogować cię w środku pracy. Ten atak nazywa się CSRF. Dotyczy tylko adresów `/refresh` i `/logout`, bo tylko one działają na samym ciasteczku. Inne adresy wymagają JWT w nagłówku, a cudza strona go nie zna.

Przed tym chronią dwie zasuwy w jednych drzwiach:

1. Cecha `SameSite=Strict`: przeglądarka nie dołącza ciasteczka do żądań wysłanych z cudzej strony.
2. [`Auth/SameOriginFilter.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SameOriginFilter.cs), klasa `SameOriginFilter`, patrzy na nagłówki `Sec-Fetch-Site` i `Origin`. Przeglądarka dokłada je sama, a strona nie może ich zmienić. Gdy mówią „z cudzej strony”, serwer odpowiada kodem 403 i słowami „To żądanie przyszło z innej strony, więc je odrzucam.”. Postman tych nagłówków nie wysyła, więc działa. Sprawdza to test `ForeignSiteIsBlocked`.

<a id="uniewaznianie"></a>
## Unieważnianie krok po kroku

Na przykładzie wylogowania:

1. Przycisk „Wyloguj” woła metodę `logOut` w pliku `js/app.js`, a ta metodę `logout` klasy `Session` w pliku `js/session.js`. Strona wysyła `POST /api/auth/client/logout`, a przeglądarka dokłada ciasteczko z kwitem.
2. `SameOriginFilter` sprawdza, czy żądanie przyszło z naszej strony.
3. [`Auth/AuthEndpoints.cs`](../../../../docs/../src/Biblioteka.Api/Auth/AuthEndpoints.cs), metoda `LogoutAsync`, woła `SessionService.EndAsync`. Ta odczytuje numer sesji z kwitu, kasuje wiersz sesji i wpisuje numer na listę zakończonych sesji na 15 sekund.
4. `RefreshCookie.Delete` wysyła ciasteczko z datą z 1970 roku, więc przeglądarka je wyrzuca. Serwer odpowiada kodem 204.
5. Strona w części `finally` metody `logout` woła `#forget` i zapomina JWT, nawet gdy serwer nie odpowiedział. Gdy odpowiedział, pokazuje napis „Wylogowano. Ani JWT, ani refresh token już nie działają.”.

Od tej chwili kopia JWT dostaje kod 401 od listy zakończonych sesji, a kopia kwitu nie znajduje sesji. Lista trzyma numer tylko 15 sekund, bo później każdy JWT tej sesji i tak jest przeterminowany, więc lista nie rośnie bez końca. Sprawdza to test `LogoutStopsBothTokensAtOnce` z pliku [`LoginTests.cs`](../../../../docs/../tests/Biblioteka.Tests/Auth/LoginTests.cs). Pozostałe chwile, w których sesja się kończy, opisuje tabela w lekcji 3.

<a id="wiecej"></a>
## Gdzie przeczytać więcej

Strony są po angielsku.

- [RFC 8725](https://www.rfc-editor.org/rfc/rfc8725.html): dobre praktyki JWT. [Część 3.1](https://www.rfc-editor.org/rfc/rfc8725.html#section-3.1) mówi, dlaczego trzeba sprawdzać metodę podpisu.
- [JSON Web Token Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html) od OWASP. Przykłady są w Javie, ale rady pasują do każdego języka.
- [CSRF](https://developer.mozilla.org/en-US/docs/Web/Security/Attacks/CSRF) i [XSS](https://developer.mozilla.org/en-US/docs/Web/Security/Attacks/XSS) w MDN oraz [Cross-Site Request Forgery Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html) od OWASP.

[← Lekcja 5](../../../../docs/lekcja_5_odświeżanie.html) · Dalej: [Lekcja 7. Zbuduj podobną aplikację →](../../../../docs/lekcja_7_zbuduj_sam.html)
