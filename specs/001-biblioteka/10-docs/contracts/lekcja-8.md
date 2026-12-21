# Treść lekcji 8 „Częste błędy i sprawdzian” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Wstecz: [lekcja 7](lekcja-7.md)

Pod kreską jest cała treść strony `docs/lekcja_8_sprawdzian.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](zamiana.md).

---

Ta lekcja zbiera błędy, które często zdarzają się przy tokenach, i pytania, na które odpowie każdy, kto zrozumiał lekcje od 1 do 7. Przy każdym błędzie jest napisane, jak unika go Biblioteka.

**W tej lekcji:**

1. [Częste błędy](#bledy)
2. [Pytania sprawdzające](#pytania)
3. [Odpowiedzi](#odpowiedzi)
4. [Gdzie przeczytać więcej](#wiecej)

<a id="bledy"></a>
## Częste błędy

1. **JWT w `localStorage`.** Odczyta go stamtąd każdy skrypt na stronie, także przemycony. Biblioteka trzyma JWT w prywatnym polu klasy `Session` w pliku [`js/session.js`](../../../../docs/../src/Biblioteka.Api/wwwroot/js/session.js).
2. **Długi JWT bez odświeżania.** Złodziej ma bilet na długo, a nowa rola czeka do jego końca. Tutaj bilet żyje 15 sekund, a następny daje kwit.
3. **Zostawiona tolerancja czasu.** Strażnik ASP.NET Core sam z siebie przedłuża każdy bilet o 5 minut. Biblioteka sprawdza czas sama, metodą `IsWithin` w pliku [`Auth/TokensSetup.cs`](../../../../docs/../src/Biblioteka.Api/Auth/TokensSetup.cs).
4. **Brak listy dozwolonych metod podpisu.** Wtedy może przejść bilet z `"alg": "none"`, czyli bez podpisu. Tutaj lista `ValidAlgorithms` ma tylko `HS256`.
5. **Klucz zapisany w pliku z kodem.** Kto zobaczy kod, ten podrobi każdy bilet. Tutaj klucz jest losowany przy starcie i żyje tylko w pamięci serwera.
6. **Zwykłe losowanie zamiast bezpiecznego.** Liczby z klasy `Random` da się przewidzieć, więc złodziej mógłby odgadnąć kwit. Tutaj kwit i klucz pochodzą z `RandomNumberGenerator`.
7. **Kwit zapisany w bazie wprost.** Złodziej bazy miałby wszystkie kwity. Tutaj baza ma tylko skrót SHA-256 kwitu.
8. **Kwit, który działa wiele razy.** Wtedy kradzieży nie widać. Tutaj każdy kwit działa raz, a drugie użycie kończy sesję.
9. **Wymiana kwitu w dwóch krokach.** Gdy serwer najpierw czyta skrót, a potem go zapisuje, dwa żądania w tej samej chwili przejdą oba. Tutaj wymiana to jedno polecenie bazy z warunkiem (`ExecuteUpdateAsync` w pliku [`Auth/SessionService.cs`](../../../../docs/../src/Biblioteka.Api/Auth/SessionService.cs)).
10. **Ciasteczko bez `HttpOnly`, `Secure` i `SameSite`.** Kwit dałoby się wtedy ukraść skryptem, podsłuchać albo użyć z cudzej strony. Tutaj ma wszystkie trzy cechy: [`Auth/RefreshCookie.cs`](../../../../docs/../src/Biblioteka.Api/Auth/RefreshCookie.cs).
11. **Różne odpowiedzi na zły login i złe hasło.** Zgadujący pozna, jakie loginy istnieją. Tutaj odpowiedź zawsze brzmi „Zły login lub hasło.”.
12. **Tajemnice w JWT.** Każdy przeczyta treść biletu. Tutaj są w niej tylko numery, login, rola i status.
13. **Tokeny i hasła w dzienniku serwera.** Kto czyta dziennik, ten przejąłby konto. Tutaj dziennik zapisuje metodę, adres, kod odpowiedzi, numer konta i adres IP, ale nigdy tokenów ani haseł: [`Hosting/ServerPipeline.cs`](../../../../docs/../src/Biblioteka.Api/Hosting/ServerPipeline.cs), metoda `UseAuditLog`.
14. **Uprawnienia sprawdzane tylko na stronie.** Schowany przycisk nie zamyka adresu, bo żądanie można wysłać z pominięciem strony, na przykład Postmanem. Tutaj każdy adres ma `RequireRole` na serwerze.
15. **Prawdziwe tokeny wklejane do stron w internecie**, na przykład do dekoderów JWT. Taka strona może je zapisać i użyć. Napisy z JWT pokaże ci bez internetu ramka „Twój JWT”.

<a id="pytania"></a>
## Pytania sprawdzające

1. Czym różni się uwierzytelnianie od autoryzacji?
2. Z jakich trzech części składa się JWT i która z nich jest tajna?
3. Dlaczego klient nie zostanie adminem, gdy zmieni rolę w swoim JWT?
4. Dlaczego JWT działa tylko 15 sekund, a sesja trwa 30 minut?
5. Dlaczego JWT leży w pamięci strony, a kwit w ciasteczku `HttpOnly`?
6. Co się stanie, gdy złodziej i właściciel oddadzą ten sam kwit?
7. Po co lista zakończonych sesji, skoro wylogowanie kasuje wiersz sesji z bazy?
8. Dlaczego odświeżanie sprawdza, z jakiej strony przyszło żądanie, a pobieranie listy książek nie?
9. Kiedy klient zobaczy nowy status, który nadał mu bibliotekarz?
10. Co dzieje się z tokenami, gdy serwer uruchomi się ponownie?

<a id="odpowiedzi"></a>
## Odpowiedzi

1. Uwierzytelnianie sprawdza, kim jesteś, a autoryzacja, co ci wolno. Tutaj pierwsze robią hasło i JWT, a drugie rola i status z JWT. Więcej w lekcji 1.
2. Nagłówek, treść i podpis. Żadna nie jest tajna: dwie pierwsze każdy odczyta, a podpis każdy zobaczy. Tajny jest tylko klucz, którym serwer liczy podpis. Więcej w lekcji 2.
3. Podpis pasował do starej treści. Nowego podpisu klient nie policzy, bo nie zna klucza, więc strażnik odpowie kodem 401. Więcej w lekcjach 2 i 6.
4. Wydanego JWT nie da się cofnąć, więc żyje krótko. Kwit można cofnąć w każdej chwili, bo serwer ma jego skrót w bazie, więc sesja może trwać dłużej. Po 30 minutach i tak trzeba znowu podać hasło. Więcej w lekcjach 2 i 3.
5. Strona musi znać JWT, bo sama wpisuje go do nagłówka `Authorization`. Kwitu strona nie potrzebuje: przeglądarka sama dołącza ciasteczko do żądań do serwera, więc kwit może być schowany przed skryptami. Więcej w lekcjach 2 i 3.
6. Kto odda go pierwszy, dostanie nowe tokeny. Drugie użycie serwer wykryje i zakończy całą sesję, więc tokeny obu przestaną działać, a właściciel zaloguje się hasłem. Więcej w lekcji 6.
7. Skasowany wiersz zatrzymuje kwit, ale nie JWT, bo strażnik nie zagląda do bazy. Lista zatrzymuje JWT przez te 15 sekund, przez które mógłby jeszcze działać. Więcej w lekcjach 3 i 6.
8. Tylko odświeżanie i wylogowanie działają na samym ciasteczku, a przeglądarka dokłada ciasteczka sama, także do żądań z cudzych stron. Lista książek wymaga JWT w nagłówku, a cudza strona go nie zna. Więcej w lekcji 6.
9. Status to napis na bilecie. Nowy status trafi na następny bilet, a ten przyjdzie najpóźniej po 15 sekundach. Więcej w lekcjach 3 i 5.
10. Serwer losuje nowy klucz, więc podpisy starych JWT przestają pasować. Baza leży w pamięci, więc po starcie jest pusta i stare kwity nie mają sesji. Trzeba zalogować się ponownie. Więcej w lekcji 3.

<a id="wiecej"></a>
## Gdzie przeczytać więcej

Strony są po angielsku.

- [OWASP Top 10](https://top10.owasp.org/): dziesięć najgroźniejszych rodzajów błędów w aplikacjach internetowych.
- [HTML5 Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/HTML5_Security_Cheat_Sheet.html) od OWASP: między innymi dlaczego nie trzymać tokenów w `localStorage`.

[← Lekcja 7](../../../../docs/lekcja_7_zbuduj_sam.html) · Od początku: [Lekcja 1. Przeglądarka, serwer i rozmowa między nimi →](../../../../docs/lekcja_1_podstawy.html)
