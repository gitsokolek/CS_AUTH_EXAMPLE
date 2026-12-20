# Słowniczek

↑ [Mapa dokumentów](README.md)

Takich porównań używamy w komentarzach, na stronie i w dokumentach. Jedno pojęcie ma zawsze jedno porównanie.

## Tokeny i logowanie

| Pojęcie | Co to znaczy |
|---|---|
| uwierzytelnianie (authentication) | Sprawdzenie, **kim jesteś**. Tu: login i hasło, a potem JWT. |
| autoryzacja (authorization) | Sprawdzenie, **co ci wolno**. Tu: rola i status zapisane w JWT. |
| JWT (access token) | **Bilet** wstępu. Jest na nim napisane, kim jesteś i do kiedy bilet działa. Serwer go podpisuje, więc nikt nie zmieni napisów. U nas działa 15 sekund. |
| claims | **Napisy na bilecie**, na przykład `sub` (numer konta), `role` (rola) i `exp` (do kiedy działa). |
| podpis | Znak, który umie zrobić tylko serwer, bo tylko on zna tajny klucz. |
| refresh token | **Kwit na nowy bilet**. Oddajesz kwit, dostajesz nowy bilet i nowy kwit. Każdy kwit działa tylko raz. |
| rotacja | Wymiana kwitu na nowy przy każdym użyciu. |
| sesja | Jedna **wizyta**, od zalogowania do wylogowania. Trwa najwyżej 30 minut. |
| Bearer | „Okaziciel”. Kto pokaże bilet, ten wchodzi. Dlatego bilet ma krótkie życie. |
| strażnik | Część programu, która przy każdym żądaniu sprawdza bilet i rolę. |

## Bezpieczeństwo

| Pojęcie | Co to znaczy |
|---|---|
| skrót (hash) | **Odcisk palca** tekstu. Z tekstu łatwo go zrobić, ale z odcisku nie da się odtworzyć tekstu. |
| sól | Losowy dodatek do hasła. Dzięki niej dwa takie same hasła mają różne skróty. |
| ciasteczko (cookie) | Karteczka, którą serwer daje przeglądarce. Przeglądarka sama pokazuje ją przy każdej następnej wizycie. |
| HttpOnly | Cecha ciasteczka: nie może go odczytać żaden skrypt na stronie. |
| CSRF | Atak, w którym cudza strona po cichu wysyła żądanie z twoimi ciasteczkami. |
| XSS | Atak, w którym ktoś przemyca na stronę własny skrypt. |
| CSP | Lista miejsc, z których strona może brać skrypty, style i dane. |
| HSTS | Polecenie dla przeglądarki: z tym serwerem łącz się zawsze szyfrowanym połączeniem. |
| TLS, https | Szyfrowane połączenie. Nikt po drodze nie podejrzy hasła. |
| OWASP | Organizacja, która spisuje zasady bezpiecznego programowania. ASVS to jej lista kontrolna. |

## Program

| Pojęcie | Co to znaczy |
|---|---|
| web service, API | Program, z którym rozmawiają inne programy. Dostaje żądanie, odsyła odpowiedź. |
| endpoint, adres API | Jedno okienko w tym programie, na przykład `/api/books`. |
| metoda HTTP | Co chcesz zrobić: `GET` oglądać, `POST` dodać, `PUT` zmienić, `DELETE` skasować. |
| kod odpowiedzi | Liczba mówiąca, jak poszło. Lista jest w [kontrakcie API](001-biblioteka/contracts/README.md). |
| JSON | Zapis danych, który czytają i ludzie, i programy: `{"login": "ola"}`. |
| przystanek (middleware) | Miejsce, przez które przechodzi każde żądanie w drodze do adresu API. |
| budowniczy (builder) | Obiekt, który zbiera części programu, zanim program ruszy. |
| drzwi do bazy (`DbContext`) | Obiekt, przez który program czyta i zapisuje tabele. |
| EF Core | Tłumacz między klasami C# a tabelami SQL. |
| transakcja | „Zajmuję bazę na chwilę”. Nikt się nie wciśnie między sprawdzenie a zapis. |
| baza w pamięci | Baza, która mieszka w pamięci komputera. Znika po wyłączeniu programu. |
| dziennik (log) | Zapiski programu o tym, co się działo. |
| spec-kit | Sposób pracy, w którym najpierw powstaje dokładny opis, a kod robi się według niego. |
