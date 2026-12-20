# Plan modułu 07: kolekcje Postmana (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Budowa kolekcji](contracts/format.md)

## Streszczenie (Summary)

Trzy samodzielne pliki JSON. Żądania idą od przygotowania, przez logowanie i pracę, do wylogowania. Skrypty przenoszą JWT i numery z jednej odpowiedzi do następnego żądania.

## Pliki (Project Structure)

Folder `postman`.

| Plik | Nazwa w Postmanie |
|---|---|
| `Klient.postman_collection.json` | Biblioteka: klient |
| `Bibliotekarz.postman_collection.json` | Biblioteka: bibliotekarz |
| `Admin.postman_collection.json` | Biblioteka: admin |

## Jak to działa

1. Użytkownik importuje pliki i uruchamia program.
2. Kolekcja klienta zaczyna od założenia konta, a kolekcja bibliotekarza od tego, że admin dodaje bibliotekarza. Dzięki temu działają na pustej bazie.
3. Żądanie „Zaloguj się” zapisuje JWT w zmiennej `accessToken`. Refresh token zapisuje sam Postman, bo to zwykłe ciasteczko.
4. Żądania admina w kolekcjach klienta i bibliotekarza używają osobnej zmiennej `adminToken`, żeby JWT się nie pomieszały.
5. Przed każdym żądaniem skrypt sprawdza, ile jeszcze będzie ważny JWT, którego to żądanie używa. Jeśli mniej niż sekundę, prosi o nowy.

## Jak zmieniać kolekcje

Najprościej w Postmanie: zmień żądanie, wyeksportuj kolekcję w formacie v2.1 i podmień plik. Potem dopisz zmianę do kontraktu tej kolekcji. Gdy zmieniły się foldery, żądania albo sposób uruchamiania, popraw też [instrukcję w HTML-u](../10-docs/contracts/kolekcje-postman.md). Testy zgodności sprawdzą, czy niczego nie brakuje.

## Zgodność z konstytucją (Constitution Check)

Zasada IV: skrypty mają komentarze, a żądania opisy. Zasada V: testy są w każdym żądaniu. Odstępstw nie ma.
