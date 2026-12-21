# Mapa dokumentów spec-kit

Te dokumenty opisują cały projekt. Z nich samych da się go odtworzyć od zera. Nad wszystkim stoi [konstytucja](../.specify/memory/constitution.md).

## Od czego zacząć

| Chcę wiedzieć | Dokument |
|---|---|
| o co prosił użytkownik | [requirements.md](requirements.md) (słowo w słowo), a w przeglądarce [ta sama lista na stronie](../docs/tokeny_jwt_-wymagania_projektu.html) |
| gdzie jest zrobione i przetestowane dane wymaganie | [traceability.md](traceability.md), a dokładniej [001-biblioteka/traceability.md](001-biblioteka/traceability.md) |
| co znaczy trudne słowo | [glossary.md](glossary.md) |
| co robi cała aplikacja | [001-biblioteka/spec.md](001-biblioteka/spec.md) |
| jak jest zbudowana | [001-biblioteka/plan.md](001-biblioteka/plan.md) |
| jak ją uruchomić i czym się pobawić | [001-biblioteka/quickstart.md](001-biblioteka/quickstart.md) |
| jakie są adresy API | [001-biblioteka/contracts/README.md](001-biblioteka/contracts/README.md) |
| jak jest zabezpieczona | [001-biblioteka/contracts/security.md](001-biblioteka/contracts/security.md) |

## Trzy piętra

1. **Cały projekt**: konstytucja, wymagania, śledzenie wymagań, słowniczek.
2. **Cała aplikacja**: folder [001-biblioteka](001-biblioteka/spec.md). Opisuje to, co wspólne dla wszystkich części.
3. **Moduły**: dziesięć podfolderów. Każdy odpowiada jednemu folderowi z kodem i opisuje go ze szczegółami.

| Moduł | Co opisuje |
|---|---|
| [01-data](001-biblioteka/01-data/spec.md) | baza danych w pamięci, tabele, pierwszy admin, 20 książek |
| [02-auth](001-biblioteka/02-auth/spec.md) | logowanie, hasła, JWT, refresh tokeny, sesje |
| [03-accounts](001-biblioteka/03-accounts/spec.md) | praca admina, lista klientów, zmiana statusu |
| [04-books](001-biblioteka/04-books/spec.md) | książki, wypożyczanie, oddawanie, limity |
| [05-hosting](001-biblioteka/05-hosting/spec.md) | start programu, serwer, ustawienia, nagłówki, błędy, dziennik |
| [06-web-page](001-biblioteka/06-web-page/spec.md) | strona w przeglądarce |
| [07-postman](001-biblioteka/07-postman/spec.md) | kolekcje Postmana |
| [08-tests](001-biblioteka/08-tests/spec.md) | testy szybkie, testy strony, testy zgodności ze spec-kit |
| [09-skills](001-biblioteka/09-skills/spec.md) | instrukcje i skille dla Claude |
| [10-docs](001-biblioteka/10-docs/spec.md) | dokumentacja HTML z folderu `docs`, w tym lekcje o tokenach |

## Co jest w każdym folderze

| Plik | Na jakie pytanie odpowiada |
|---|---|
| `spec.md` | **co** ma robić i po czym poznać, że działa |
| `plan.md` | **jak** to zrobić: pliki, kolejność kroków, zasady |
| `research.md` | **dlaczego** tak, a nie inaczej |
| `data-model.md` | jakie dane i w jakim kształcie |
| `contracts/` | czego nie wolno zmienić bez uzgodnienia: adresy, teksty, nazwy klas i metod, kolory |
| `quickstart.md` | jak szybko sprawdzić, że działa |
| `tasks.md` | zadania po kolei, z numerami |

Numery wymagań technicznych (FR) zaczynają się od numeru modułu: FR-0xx dotyczy całości, FR-1xx modułu 01 i tak dalej, aż do FR-10xx dla modułu 10. Tak samo numery zadań: T0xx, T1xx i dalsze, aż do T10xx.

## Jak odtworzyć projekt od zera

1. Przeczytaj konstytucję, [wymagania](requirements.md), [słowniczek](glossary.md) oraz `spec.md`, `plan.md` i `contracts/` całej aplikacji.
2. Wykonaj zadania z [001-biblioteka/tasks.md](001-biblioteka/tasks.md). Prowadzą one przez moduły we właściwej kolejności.
3. W każdym module czytaj po kolei: `spec.md`, `research.md`, `data-model.md`, `contracts/`, `plan.md`, a potem wykonaj `tasks.md`. Wystarczy mieć otwarty jeden moduł naraz.
4. Każdy opis klasy i metody z `contracts/` przepisz do kodu jako komentarz, zgodnie z zasadą IV konstytucji.
5. Na końcu uruchom wszystkie testy ([08-tests](001-biblioteka/08-tests/quickstart.md)). Testy zgodności sprawdzą, czy dokumenty i kod mówią to samo.

## Dlaczego Markdown, a nie HTML

Wymaganie [8.5](requirements.md#p8-5) pozwala na HTML, o ile niczego nie psuje. Psuje. Powody są w [research.md](001-biblioteka/research.md#r-8).

Dokumentacja HTML z folderu `docs` to co innego: strony do czytania dla człowieka, które powstają ze spec-kit tak samo jak kod. Opisuje je [moduł 10](001-biblioteka/10-docs/spec.md).
