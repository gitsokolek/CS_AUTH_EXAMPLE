# Treść strony „Kolekcje Postmana” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Same kolekcje: [07-postman](../../07-postman/spec.md)

Pod kreską jest cała treść strony `docs/kolekcje_postman.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](pages.md#zamiana-markdownu-na-html). Foldery i żądania mają te same nazwy i tę samą kolejność co w plikach kolekcji. Gdy żądanie ma skończyć się błędem, za nazwą stoi w nawiasie jego kod.

---

Do projektu dołączone są trzy gotowe kolekcje Postmana — po jednej dla każdej roli. Widać w nich same żądania i odpowiedzi API, bez strony w przeglądarce. Każde żądanie ma opis po polsku i co najmniej jeden test, a całą kolekcję można uruchomić naraz przyciskiem **Run**.

Wystarczy darmowy Postman — bez konta i bez osobnego środowiska. Wszystkie zmienne są zapisane w kolekcji.

## Gdzie leżą pliki

Kolekcje są w folderze `postman` w głównym katalogu projektu:

| Plik | Rola | Żądań |
|---|---|---|
| `postman/Klient.postman_collection.json` | Klient | 14 |
| `postman/Bibliotekarz.postman_collection.json` | Bibliotekarz | 14 |
| `postman/Admin.postman_collection.json` | Admin | 16 |

Razem kolekcje wywołują każdy adres API. Format to Postman Collection v2.1.0.

## Pierwsze uruchomienie

1. Uruchom serwer. Jak to zrobić, mówi strona [Uruchamianie i wyłączanie](../../../../docs/uruchamianie_i_wyłączanie.html).
2. W Postmanie kliknij **Import** i wskaż trzy pliki z folderu `postman`.
3. Wejdź w ustawienia Postmana (**Settings**) i wyłącz opcję **„SSL certificate verification”**. Bez tego nie zadziała tylko samoczynne odświeżanie JWT. Po zabawie włącz tę opcję z powrotem.
4. Wybierz kolekcję i kliknij **Run**. Wszystkie testy powinny być zielone.

> Każdą kolekcję można uruchomić na świeżo włączonym programie, a potem jeszcze raz — i znowu wszystko przechodzi. Trzy kolekcje mogą też działać jednocześnie. Jest to możliwe, bo każdy zakładany login kończy się numerem sekundy i losową liczbą, więc praktycznie nigdy się nie powtarza.

## Jak działa JWT w kolekcjach

JWT jest ważny tylko **15 sekund**, ale nie trzeba pilnować zegarka:

- **JWT dołącza się sam.** Cała kolekcja ma ustawione uwierzytelnianie typu *bearer* z tokenem `{{accessToken}}`. Skrypty wpisują tam JWT po zalogowaniu i po każdym odświeżeniu.
- **Wygasły JWT odświeża się przed następnym żądaniem.** Każda kolekcja ma ten sam skrypt `prerequest`: sprawdza napis `exp` w bilecie i gdy zostało mniej niż sekunda, po cichu wymienia refresh token na nowy JWT. Dlatego między żądaniami można robić przerwy, aż do końca sesji, czyli do 30 minut od zalogowania.
- **Odświeżanie można wyłączyć** zmienną `autoRefresh` = `nie`, żeby na własne oczy zobaczyć kod 401 po 15 sekundach.
- **Ślad w konsoli.** Gdy skrypt odświeży JWT, pisze o tym w konsoli Postmana (menu **View → Show Postman Console**).

Jakiego biletu używa żądanie, widać w jego zakładce **Authorization**:

- **Inherit auth from parent** — zwykłe żądanie. Bierze z ustawień kolekcji token `{{accessToken}}` zalogowanej roli.
- **Bearer Token** z napisem `{{adminToken}}` — żądanie, które w kolekcji klienta lub bibliotekarza wykonuje admin (np. zmiana statusu). Ten osobny token też się sam odświeża.
- **No Auth** — adresy pod `/api/auth/` (zakładanie konta, logowanie, odświeżanie, wylogowanie). Wchodzi się na nie bez biletu.

## Zabawa z tokenami

Najlepiej widać to w kolekcji klienta:

1. Wyślij po kolei żądania z folderu **„1. Konto i tokeny”**.
2. W zakładce **Variables** kolekcji ustaw `autoRefresh` na `nie`.
3. Poczekaj 15 sekund i wyślij **„Lista książek”**. Dostaniesz **401**: JWT stracił ważność.
4. Wyślij **„Odśwież JWT”**, a potem znowu **„Lista książek”**. Teraz działa — bez podawania hasła.
5. Ustaw `autoRefresh` z powrotem na `tak`.

W folderze **„3. Zmiana statusu”** widać też sedno dema: admin daje klientowi status *gold*, a klient po samym odświeżeniu JWT (bez logowania) widzi nowy limit 10 książek. Nowy status trafia na bilet, bo przy odświeżaniu dane konta czytane są z bazy od nowa.

## Najważniejsze zmienne

Każda kolekcja ma własny komplet zmiennych w zakładce **Variables**. Najważniejsze to:

| Zmienna | Domyślnie | Do czego |
|---|---|---|
| `baseUrl` | `https://localhost:7443` | Adres web service. |
| `autoRefresh` | `tak` | `tak`: kolekcja sama odświeża JWT. `nie`: po 15 sekundach zobaczysz 401. |
| `login`, `password` | różnie | Login i hasło roli. Login zakładanych kont wpisują skrypty. |
| `accessToken` | pusta | JWT. Wpisują go tu skrypty po zalogowaniu i po odświeżeniu. |
| `adminLogin`, `adminPassword` | `admin` / `admin` | Pierwszy admin. Działa tylko w trybie Development. Te zmienne mają tylko kolekcje klienta i bibliotekarza, bo w nich admin zmienia status albo dodaje konto. |
| `adminToken` | pusta | JWT admina. Też tylko w kolekcjach klienta i bibliotekarza. |

> W pliku kolekcji jest hasło `admin`, bo to publiczny przykład pierwszego admina z wymagań. Żadnych innych tajemnic w kolekcjach nie ma.

## Co jest w każdej kolekcji

### Klient — 14 żądań

Żądania klienta biblioteki: zakładanie konta, logowanie, wypożyczanie i oddawanie książek.

- **1. Konto i tokeny** — Załóż konto, Zaloguj się, Odśwież JWT
- **2. Książki** — Lista książek, Wypożycz książkę, Moje książki, Oddaj książkę
- **3. Zmiana statusu** — Admin loguje się, Admin daje klientowi status gold, Klient odświeża JWT i widzi nowy status, Nowy limit książek
- **4. Czego klientowi nie wolno i wylogowanie** — Klient próbuje obejrzeć konta (403), Wyloguj się, Po wylogowaniu (401)

### Bibliotekarz — 14 żądań

Żądania bibliotekarza: logowanie, lista klientów, zmiana statusu, dodawanie książek i zmiana własnego hasła.

- **1. Przygotowanie** — Admin loguje się, Admin dodaje bibliotekarza, Klient zakłada konto
- **2. Logowanie i tokeny** — Zaloguj się, Odśwież JWT
- **3. Klienci** — Zmień status klienta, Lista klientów i ich książek
- **4. Książki** — Dodaj książkę, Lista książek
- **5. Hasło i wylogowanie** — Bibliotekarz próbuje obejrzeć konta (403), Zmień swoje hasło, Zaloguj się nowym hasłem, Wyloguj się, Po wylogowaniu (401)

### Admin — 16 żądań

Żądania admina: logowanie, dodawanie i kasowanie pracowników, hasła i statusy.

- **1. Logowanie i tokeny** — Zaloguj się, Odśwież JWT
- **2. Bibliotekarze** — Dodaj bibliotekarza, Ustaw bibliotekarzowi nowe hasło, Skasuj bibliotekarza
- **3. Admini** — Dodaj admina, Ustaw adminowi nowe hasło, Skasuj admina
- **4. Klienci** — Klient zakłada konto, Zmień status klienta, Ustaw klientowi nowe hasło, Lista kont, Próba skasowania klienta (409)
- **5. Czego adminowi nie wolno i wylogowanie** — Admin próbuje wypożyczać (403), Wyloguj się, Po wylogowaniu (401)

## Gdy coś nie działa

- **401 mimo odświeżania.** Program uruchomiono od nowa albo od zalogowania minęło 30 minut, więc refresh token już nie działa. Konsola Postmana pokaże wyjaśnienie z serwera. Zaloguj się jeszcze raz.
- **Samoczynne odświeżanie nie działa.** Skrypty słuchają tylko globalnego ustawienia Postmana, dlatego potrzebują wyłączonej opcji „SSL certificate verification” (albo zaufanego certyfikatu). Gdy się nie da, skrypt sam podpowie w konsoli, co zrobić.
- **429 (za dużo prób).** Przekroczono limit prób logowania na minutę. Poczekaj chwilę i spróbuj ponownie.

## Dlaczego trzeba wyłączyć sprawdzanie certyfikatu

Adres `https://localhost:7443` ma certyfikat, który komputer wystawił sam sobie. Zwykłe żądania z kolekcji to uwzględniają — każde ma ustawienie `strictSSL` = `false`. Nie dotyczy to jednak skryptu odświeżającego, bo skrypty słuchają tylko ustawień całego Postmana. Dlatego raz, na czas zabawy z tym projektem, wyłącz w ustawieniach „SSL certificate verification”, a potem włącz ją z powrotem.

## Sprawdzenie bez okna Postmana

Newman to wersja Postmana do konsoli. Wymaga Node.js, więc projekt go nie używa, ale można nim szybko sprawdzić kolekcję (`--insecure` z powodu lokalnego certyfikatu):

```powershell
npx newman run "postman/Klient.postman_collection.json" --insecure
```
