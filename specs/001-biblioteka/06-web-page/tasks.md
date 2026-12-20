# Zadania modułu 06: strona (Tasks)

↑ [Plan modułu](plan.md) · [Zadania całości](../tasks.md)

## Fundamenty

- [x] T601 [P] Skopiuj Alpine.js i jego licencję do `lib/alpinejs-csp-3.17.6` i sprawdź [sumę kontrolną](plan.md#skąd-jest-alpinejs)
- [x] T602 [P] Narysuj `favicon.svg`
- [x] T603 [P] Napisz `css/site.css` według [kontraktu stylów](contracts/styles.md)

## Tokeny

- [x] T604 [P] [US1] Napisz `js/jwt.js`
- [x] T605 [US1] [US2] Napisz klasę `Session` w `js/session.js`
- [x] T606 [US1] [US2] Napisz w `js/app.js` stan strony, odliczanie, odświeżanie i dziennik
- [x] T607 [US1] [US2] Napisz w `index.html` nagłówek, logowanie, panel „Twój JWT” i dziennik według [kontraktu](contracts/ui.md)

## Role

- [x] T608 [US3] Dodaj stronę klienta: zakładanie konta, książki, wypożyczenia
- [x] T609 [US4] [US6] Dodaj stronę bibliotekarza: klienci, statusy, nowe książki
- [x] T610 [US4] [US5] Dodaj stronę admina: konta, statusy, pracownicy, hasła
- [x] T611 [US5] [US6] Dodaj zmianę własnego hasła dla każdej roli

## Testy

- [x] T612 [US1] [US2] [US4] Testy `TokenTests`
- [x] T613 [US3] [US5] [US6] Testy `RoleTests`

**Zależności**: T601–T604 → T605 → T606 → T607 → T608–T611 → T612, T613.
