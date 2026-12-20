# Lista kontrolna jakości specyfikacji (Requirements Checklist)

↑ [Specyfikacja](../spec.md) · [Mapa dokumentów](../../README.md)

**Cel (Purpose)**: sprawdzić, czy opis jest dość dobry, żeby według niego pracować. Nie sprawdza kodu, bo to robią testy.
**Utworzono (Created)**: 2026-12-19 | **Dotyczy (Feature)**: [spec.md](../spec.md) i dziesięciu modułów

## Treść

- [x] CHK001 Specyfikacja mówi, co program ma robić, a nie jak jest napisany. To drugie jest w planach.
- [x] CHK002 Zrozumie ją zdolny uczeń szkoły podstawowej. Trudne słowa są w [słowniczku](../../glossary.md).
- [x] CHK003 Każdy dokument ma wszystkie obowiązkowe części.

## Kompletność

- [x] CHK004 Nie ma ani jednego miejsca oznaczonego „NEEDS CLARIFICATION”.
- [x] CHK005 Każde wymaganie użytkownika ma wiersz w [śledzeniu wymagań](../../traceability.md).
- [x] CHK006 Każde wymaganie da się sprawdzić testem albo w opisany sposób.
- [x] CHK007 Przypadki brzegowe są opisane i mają testy.
- [x] CHK008 Założenia i rzeczy, których celowo nie ma, są wypisane.

## Odtwarzanie projektu

- [x] CHK009 Każdy plik projektu jest opisany w planie któregoś modułu.
- [x] CHK010 Każda klasa i metoda jest w kontraktach, a każdy adres API w [tabeli adresów](../contracts/README.md).
- [x] CHK011 W dokumentach są wszystkie teksty, które widzi użytkownik, wszystkie ustawienia i wersje pakietów.
- [x] CHK012 Każdy dokument ma najwyżej 12 000 znaków.
- [x] CHK013 Strony z folderu `docs` mają w [module 10](../10-docs/spec.md) całą treść, budowę i wygląd.
- [x] CHK014 Każde wymaganie użytkownika jest w dwóch miejscach: na stronie z wymaganiami w folderze `docs` i w spec-kit.

## Uwagi (Notes)

Punkty CHK009–CHK014 oraz CHK005 sprawdzają automatycznie testy zgodności z [modułu 08](../08-tests/contracts/tests-project.md).
