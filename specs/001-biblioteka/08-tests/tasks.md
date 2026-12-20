# Zadania modułu 08: testy (Tasks)

↑ [Plan modułu](plan.md) · [Zadania całości](../tasks.md)

Testy logowania, kont, książek, serwera, strony i dokumentacji HTML powstają razem z modułami, które sprawdzają. Tutaj są ich narzędzia i to, co dotyczy całego projektu.

## Narzędzia (Foundational)

- [x] T801 [US8] Wypełnij oba pliki csproj według [planu](plan.md#pliki-project-structure)
- [x] T802 [US8] Napisz narzędzia szybkich testów: `TestApp`, `ApiTest`, `ApiUser`, `MemoryLog`, `SlowReads`
- [x] T803 [US8] Napisz narzędzia testów strony: `EdgeBrowser`, `Website`, `PageTest`

## Testy całego projektu

- [x] T804 [US8] Napisz `RealServerTests`: to, czego nie widać bez prawdziwego serwera
- [x] T805 [US8] Napisz `ProjectFiles`
- [x] T806 [P] [US8] Napisz `DocumentTests`: komplet dokumentów, odnośniki, śledzenie wymagań, opisy testów i skilli
- [x] T807 [P] [US8] Napisz `ContractTests`: pliki, adresy, sygnatury, style, wiadomości, książki, ustawienia, pakiety
- [x] T808 [P] [US8] Napisz `CommentTests` i `PostmanTests`
- [x] T809 [US8] Psuj kod w jednym miejscu naraz i sprawdzaj, czy któryś test to zauważa. Gdy żaden, dopisz test

**Zależności**: T801 → T802, T803 → testy w modułach → T804. T805 → T806–T808 → T809.
