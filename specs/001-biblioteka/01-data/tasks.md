# Zadania modułu 01: dane (Tasks)

↑ [Plan modułu](plan.md) · [Zadania całości](../tasks.md)

- [x] T101 [P] Napisz wyliczenia `Role` i `ClientStatus`
- [x] T102 [P] Napisz klasy tabel `Account`, `Session`, `Book` i `Loan` według [modelu danych](data-model.md)
- [x] T103 Napisz `LibraryDb` z czterema tabelami i trzema zasadami unikalności
- [x] T104 [P] Napisz `FirstAdminSettings` z wiadomościami o brakujących ustawieniach
- [x] T105 [P] Napisz `StartingBooks` z listą 20 książek
- [x] T106 Napisz `DatabaseSetup.AddDatabase` i dopisz sekcję `FirstAdmin` do `appsettings.Development.json`
- [x] T107 Napisz `DatabaseSetup.FillDatabaseAsync` (potrzebuje `PasswordService` z T201)
- [x] T108 Testy: `LibraryStartsWithTwentyBooks`, `FirstAdminExistsFromTheStart`, `ProductionNeedsItsOwnFirstAdmin`, `DatabaseKeepsOnlyTheHash`

**Zależności**: T101 → T102 → T103 → T106 → T107 → T108.
