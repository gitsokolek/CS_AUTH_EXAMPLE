# Decyzje modułu 04: książki i wypożyczenia (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-401 Limit ze statusu w JWT, a nie z bazy

- **Decyzja**: `BorrowAsync` i `ListAsync` czytają status z biletu.
- **Dlaczego**: to sedno demo. Widać, że uprawnienia są zapisane w JWT i zmieniają się dopiero z nowym biletem (wymaganie 4.5).
- **Koszt**: przez najwyżej 15 sekund działa stary limit. W zwykłej bibliotece to niegroźne. Gdyby chodziło o pieniądze, status trzeba by czytać z bazy.

## R-402 Książki zostają po obniżeniu statusu

- **Decyzja**: obniżenie statusu nie zabiera książek. Blokuje tylko nowe wypożyczenia.
- **Dlaczego**: program nie może oddać książki, którą ktoś ma w domu.

## R-403 Cudze wypożyczenie to 404, a nie 403

- **Decyzja**: szukamy wypożyczenia od razu razem z numerem konta.
- **Dlaczego**: odpowiedź „nie wolno” zdradziłaby, że takie wypożyczenie istnieje. Jedno zapytanie z dwoma warunkami jest też prostsze niż osobne sprawdzanie właściciela.

## R-404 Transakcja przy wypożyczaniu

- **Decyzja**: liczenie książek i zapis są w jednej transakcji.
- **Dlaczego**: bez niej dwa kliknięcia w tej samej chwili policzyłyby po dwie książki i oba dodałyby trzecią i czwartą. Więcej o transakcjach: [R-105](../01-data/research.md#r-105-transakcje-zamiast-własnych-blokad).

## R-405 Lista książek w całości

- **Decyzja**: bez stronicowania i wyszukiwania.
- **Dlaczego**: książek jest około dwudziestu, a projekt ma być minimalistyczny.
