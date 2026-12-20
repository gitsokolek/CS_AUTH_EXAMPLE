---
name: nowe-wymaganie
description: Dodaje albo zmienia wymaganie w kolejności spec-kit, test, kod. Użyj, gdy użytkownik prosi o nową funkcję albo o zmianę działania programu, strony, API lub kolekcji Postmana.
---

# Nowe wymaganie

Zasady są w [konstytucji](../../../.specify/memory/constitution.md), a wszystkie dokumenty na [mapie](../../../specs/README.md). Nie zaczynaj od kodu.

## 1. Ustal, czego dotyczy zmiana

- Znajdź na mapie moduł i czytaj tylko jego dokumenty.
- Sprawdź w `specs/requirements.md`, czy nowa prośba nie kłóci się ze starszą. Jeśli się kłóci albo łamie konstytucję, zapytaj użytkownika, zanim cokolwiek zmienisz.

## 2. Zapisz prośbę użytkownika

- Dopisz ją w `specs/requirements.md` jego słowami, z następnym wolnym numerem i kotwicą. Starych punktów nie przerabiaj.
- Dopisz wiersz w `specs/traceability.md`.

## 3. Popraw dokumenty modułu

- `spec.md`: nowy albo zmieniony punkt FR i przypadki brzegowe. Nowy FR dopisz też w `specs/001-biblioteka/traceability.md`.
- `plan.md`: nowe pliki i kroki. `research.md`: decyzja, jeśli było z czego wybierać.
- `data-model.md` i `contracts/`: dane, adresy, teksty, sygnatury.
- `tasks.md`: nowe zadanie z numerem.
- Bezpieczeństwo: jeśli zmienia się to, kto co może, popraw też `specs/001-biblioteka/contracts/security.md`.

## 4. Napisz test

- Opisz go w `specs/001-biblioteka/08-tests/contracts` i dopisz w obu plikach `traceability.md`.
- Uruchom go. Ma się nie udać, bo kodu jeszcze nie ma.

## 5. Napisz kod

- Najprostszy, który spełnia wymaganie.
- Opis „Po co” i „Gdzie i w jakim celu” przy każdej klasie i metodzie oraz komentarz przy każdej linijce, prostym językiem.
- Nowy adres API dopisz do list w `AccessTests` i do kolekcji Postmana.

## 6. Sprawdź całość

Użyj skilla `sprawdz-projekt`. Gdy wszystko przechodzi, zaznacz zadanie jako zrobione i powiedz użytkownikowi, co się zmieniło. Commit rób tylko wtedy, gdy o niego poprosi.
