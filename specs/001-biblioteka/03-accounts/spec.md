# Moduł 03: konta (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Kod: `src/Biblioteka.Api/Accounts`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [adresy API](contracts/api.md), [klasy i metody](contracts/code.md)

Zarządzanie ludźmi: admin dodaje i kasuje pracowników oraz ustawia hasła, a admin i bibliotekarz zmieniają statusy klientów. Opisuje historie 4, 5 i 6 z [całej specyfikacji](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

### Co robi admin

- **FR-301**: Admin widzi listę wszystkich kont: numer, login, rolę i status. Nigdy nie widzi haseł ani ich skrótów. Kolejność: admini, bibliotekarze, klienci, a w każdej grupie według loginu.
- **FR-302**: Admin dodaje adminów.
- **FR-303**: Admin dodaje bibliotekarzy.
- **FR-304**: Admin kasuje adminów i bibliotekarzy. Skasowana osoba natychmiast traci dostęp, nawet jeśli ma jeszcze ważny JWT. Admin może skasować także własne konto, jeśli jest inny admin.
- **FR-305**: Ostatniego admina nie da się skasować, także wtedy, gdy dwóch ostatnich kasuje się nawzajem w tej samej chwili.
- **FR-306**: Konta klientów admin nie kasuje. Wymagania mówią tylko o kasowaniu pracowników.
- **FR-307**: Admin ustawia nowe hasło dowolnemu innemu kontu: adminowi, bibliotekarzowi i klientowi. Nie musi znać starego. Nowe hasło od razu kończy wszystkie sesje tej osoby.
- **FR-308**: Własne hasło admin zmienia tak jak wszyscy, czyli podając dotychczasowe ([FR-216](../02-auth/spec.md)).

### Co robi bibliotekarz

- **FR-309**: Bibliotekarz widzi listę klientów według loginu i książki, które każdy z nich ma. Innych kont nie widzi.
- **FR-311**: Bibliotekarz nie dodaje ani siebie, ani innych pracowników. Robi to tylko admin.

### Co robią obaj

- **FR-310**: Admin i bibliotekarz zmieniają status klienta na bronze, silver, gold albo platinum. Zmiana nie kończy sesji klienta. Zobaczy ją z następnym JWT ([FR-209](../02-auth/spec.md)).
- **FR-312**: Nowe konto musi mieć wolny login i [dobre hasło](../02-auth/data-model.md#hasło). Zajęty login daje kod 409.

## Przypadki brzegowe (Edge Cases)

- Konto o podanym numerze nie istnieje: 404.
- Ktoś próbuje nadać status pracownikowi: 404, bo takiego klienta nie ma.
- Ktoś wpisuje status, którego nie ma, albo liczbę zamiast słowa: 400.

## Po czym poznać sukces (Success Criteria)

- **SC-301**: Skasowany bibliotekarz z ważnym JWT dostaje 401 już przy następnym żądaniu.
- **SC-302**: W bibliotece zawsze jest co najmniej jeden admin.

## Założenia (Assumptions)

- Pracownik nie musi zmieniać hasła, które ustawił mu admin, choć może.
- Nie ma listy klientów dla admina z ich książkami. Widzi ją tylko bibliotekarz, bo tak mówi wymaganie 3.10.
