# Zadania: cała aplikacja (Tasks)

↑ [Plan](plan.md) · [Specyfikacja](spec.md) · [Mapa dokumentów](../README.md)

Ta lista prowadzi przez cały projekt. Szczegółowe zadania są w modułach. `[x]` znaczy „zrobione”, a `[P]`, że zadanie można robić równolegle z innymi. Zadania pisze się tak, żeby projekt dało się według nich zbudować od nowa.

Każde zadanie kończy się dopiero wtedy, gdy kod ma komentarze, testy przechodzą, a budowanie nie zgłasza ostrzeżeń.

## Etap 1: przygotowanie (Setup)

- [x] T001 Utwórz pliki w głównym folderze według [planu](plan.md#pliki-w-głównym-folderze): `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig`, `.gitignore`, `.gitattributes`, `CS_AUTH_EXAMPLE.slnx`
- [x] T002 Utwórz puste projekty `src/Biblioteka.Api`, `tests/Biblioteka.Tests` i `tests/Biblioteka.E2E` oraz sprawdź, że się budują
- [x] T003 Zrób zadania T501–T504 z modułu [05-hosting](05-hosting/tasks.md): ustawienia i nazwy

## Etap 2: fundamenty (Foundational)

- [x] T004 Zrób moduł [01-data](01-data/tasks.md): tabele, baza, pierwszy admin, 20 książek
- [x] T005 Zrób narzędzia testów z modułu [08-tests](08-tests/tasks.md): T801–T803
- [x] T006 Zrób resztę modułu [05-hosting](05-hosting/tasks.md): serwer, nagłówki, błędy, dziennik, `Program.cs`

## Etap 3: historie 1 i 2, czyli tokeny (User Stories 1–2) 🎯 MVP

- [x] T007 [US1] [US2] Zrób moduł [02-auth](02-auth/tasks.md)

**Punkt kontrolny**: można się zalogować, odświeżyć JWT i wylogować. Testy z folderu `Auth` przechodzą.

## Etap 4: historie 3–6, czyli biblioteka (User Stories 3–6)

- [x] T008 [P] [US4] [US5] [US6] Zrób moduł [03-accounts](03-accounts/tasks.md)
- [x] T009 [P] [US3] [US6] Zrób moduł [04-books](04-books/tasks.md)
- [x] T010 [US1] [US2] [US3] [US4] [US5] [US6] Zrób moduł [06-web-page](06-web-page/tasks.md)

**Punkt kontrolny**: wszystkie zabawy z [quickstart.md](quickstart.md) działają w przeglądarce.

## Etap 5: historia 7, czyli Postman (User Story 7)

- [x] T011 [US7] Zrób moduł [07-postman](07-postman/tasks.md)

## Etap 6: historia 8 i wykończenie (User Story 8, Polish)

- [x] T012 [US8] Zrób resztę modułu [08-tests](08-tests/tasks.md): testy strony i testy zgodności ze spec-kit
- [x] T013 [P] [US8] Zrób moduł [09-skills](09-skills/tasks.md)
- [x] T014 [P] Napisz `readme.md`: jak uruchomić, czym się pobawić, gdzie czytać dalej
- [x] T015 Porównaj wynik z [wymaganiami](../requirements.md) punkt po punkcie i uzupełnij [śledzenie wymagań](../traceability.md)
- [x] T016 Uruchom wszystkie testy i przejdź [quickstart.md](quickstart.md) ręcznie

## Etap 7: historia 9, czyli dokumentacja HTML (User Story 9)

- [x] T017 [US9] Zrób moduł [10-docs](10-docs/tasks.md)

**Punkt kontrolny**: z `docs/index.html` można wejść na każdą stronę i wrócić, a wszystkie testy przechodzą.

## Kolejność i zależności (Dependencies)

T001 → T002 → T003 → T004 → T005 → T006 → T007 → (T008, T009) → T010 → T011 → T012 → T013, T014 → T015 → T016 → T017.
