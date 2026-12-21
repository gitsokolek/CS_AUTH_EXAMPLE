# Treść skilli i `CLAUDE.md` (Contracts)

↑ [Specyfikacja modułu](../spec.md)

Nagłówek skilla przepisuje się słowo w słowo, a tytuły kroków muszą być takie same jak w tabeli. Reszta treści ma mówić to, co w drugiej kolumnie.

## `nowe-wymaganie`

Plik [`.claude/skills/nowe-wymaganie/SKILL.md`](../../../../.claude/skills/nowe-wymaganie/SKILL.md):

```yaml
---
name: nowe-wymaganie
description: Dodaje albo zmienia wymaganie w kolejności spec-kit, test, kod. Użyj, gdy użytkownik prosi o nową funkcję albo o zmianę programu, strony, API, kolekcji Postmana, testów lub dokumentacji.
---
```

Wstęp odsyła do konstytucji i mapy dokumentów oraz przypomina, żeby nie zaczynać od kodu.

| Krok | Co w nim jest |
|---|---|
| 1. Ustal, czego dotyczy zmiana | Znajdź moduł i czytaj tylko jego dokumenty. Gdy prośba kłóci się ze starszym wymaganiem albo z konstytucją, zapytaj użytkownika. |
| 2. Zapisz prośbę użytkownika | Każda prośba, bez wyjątku, trafia w dwa miejsca: do `requirements.md` i na stronę z wymaganiami w folderze `docs`. To ten sam punkt, słowami użytkownika, z nowym numerem i kotwicą. Do tego wiersz w `traceability.md`. Starych punktów nie przerabiaj. |
| 3. Popraw dokumenty modułu | Nowy punkt FR i jego wiersz w śledzeniu, plan, decyzja, model danych, kontrakty, zadanie. Przy zmianie uprawnień także dokument o bezpieczeństwie. Gdy zmienia się coś, co opisuje inna strona z folderu `docs`, także jej kontrakt i sama strona. |
| 4. Napisz test | Opis testu w module 08 i sam test. Najpierw ma się nie udać. Wymaganie tylko o dokumentacji nie dostaje nowego testu, a stare testy dokumentacji zostają. |
| 5. Napisz kod | Najprostszy kod z pełnymi komentarzami. Nowy adres API trafia też do list w `AccessTests` i do kolekcji Postmana. |
| 6. Sprawdź całość | Skill `sprawdz-projekt`, zaznaczenie zadania, krótka informacja dla użytkownika. Commit tylko na jego prośbę. |

## `sprawdz-projekt`

Plik [`.claude/skills/sprawdz-projekt/SKILL.md`](../../../../.claude/skills/sprawdz-projekt/SKILL.md):

```yaml
---
name: sprawdz-projekt
description: Buduje projekt, uruchamia wszystkie testy i sprawdza zgodność ze spec-kit, a potem mówi, co poprawić. Użyj po każdej zmianie, przed commitem albo gdy użytkownik pyta, czy wszystko działa.
---
```

Wstęp mówi, żeby polecenia uruchamiać w głównym folderze, a działający program najpierw wyłączyć. O wyłączenie programu, który włączył użytkownik, trzeba go poprosić.

| Krok | Co w nim jest |
|---|---|
| 1. Budowanie i testy | `dotnet build` bez ostrzeżeń, potem wszystkie testy. Po poprawce wystarczy jedna klasa. Reguł nie wyłączamy, a testów nie osłabiamy. |
| 2. Pakiety | `dotnet package list` z opcją `--vulnerable`. Żaden pakiet nie może mieć znanej luki. Wersje są w `Directory.Packages.props` i w tabeli w planie całości. |
| 3. To, czego testy nie sprawdzą | Zrozumiałe komentarze, nic ponad prośbę, żadnych prawdziwych tajemnic w plikach, opisane wyjątki od zasad bezpieczeństwa. |
| 4. Strona i Postman, jeśli ich dotyczyła zmiana | Zabawa z szybkiego startu i kolekcje Postmana. Przed pobraniem newmana zapytaj użytkownika. Wyłącz tylko to, co sam włączyłeś. |
| 5. Wynik | Co sprawdzono, co nie działa i czego nie dało się sprawdzić. |

## `CLAUDE.md`

| Część | Co w niej jest |
|---|---|
| tytuł i jeden akapit | czym jest projekt i że ma być prosty |
| Zasady | Spec-kit jest święty, więc najpierw dokumenty, potem test, na końcu kod. Każde wymaganie trafia i do HTML-a, i do spec-kit. Czytaj tylko potrzebny moduł. Każda linijka ma komentarz. Zero ostrzeżeń i żadnego wyłączania reguł. Rozmowa po polsku, a commit i push tylko na prośbę. |
| Skille | kiedy użyć którego |
| Polecenia | uruchomienie programu, wszystkie testy, adres strony, dane pierwszego admina |
| Który folder, który moduł | tabela: folder z kodem i jego dokumenty |
