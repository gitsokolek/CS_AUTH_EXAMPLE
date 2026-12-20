# Decyzje modułu 03: konta (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-301 Admin nie kasuje klientów

- **Decyzja**: próba kończy się kodem 409 i wyjaśnieniem.
- **Dlaczego**: wymagania 3.4 i 3.5 mówią tylko o adminach i bibliotekarzach. Klient może mieć u siebie wypożyczone książki, a razem z kontem zniknęłaby informacja, kto je ma.

## R-302 Ostatni admin zostaje

- **Decyzja**: sprawdzamy to w tej samej transakcji, w której kasujemy.
- **Dlaczego**: nikt nie może sam zostać adminem (wymaganie 3.3), więc bez żadnego admina programem nie dałoby się zarządzać. Transakcja chroni też przed dwoma adminami, którzy kasują się nawzajem w tej samej chwili.

## R-303 Własne hasło admina tylko ze starym

- **Decyzja**: adres do ustawiania cudzych haseł odmawia, gdy admin poda własny numer.
- **Dlaczego**: gdyby ktoś na chwilę usiadł przy komputerze zalogowanego admina, mógłby zmienić mu hasło i przejąć konto. OWASP ASVS 6.2.3 każe pytać o dotychczasowe.

## R-304 Dwa adresy dodawania zamiast roli w treści

- **Decyzja**: `/api/admin/admins` i `/api/admin/librarians`.
- **Dlaczego**: rola nie pochodzi z danych, więc nie da się jej podmienić. Tą drogą nie można też założyć konta klienta, bo klient zakłada je sam.

## R-305 Jedna usługa zamiast wielu warstw

- **Decyzja**: jest `AccountService`, ale nie ma repozytoriów ani interfejsów.
- **Dlaczego**: konstytucja (zasada II) każe wybierać prostotę. Usługa istnieje, bo kont używają aż trzy zestawy adresów. Książki i wypożyczenia mają po jednym, więc ich kod stoi przy adresach.
