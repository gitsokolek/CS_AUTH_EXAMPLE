# Moduł 01: dane (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Kod: `src/Biblioteka.Api/Data`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [klasy i metody](contracts/code.md)

Baza danych, która mieszka w pamięci komputera. Nie trzeba jej instalować. Powstaje przy starcie programu, dostaje pierwszego admina i 20 książek, a znika po wyłączeniu.

## Historie i testy (User Scenarios & Testing)

**Dla kogo**: pośrednio dla wszystkich. Bez danych nie ma logowania ani książek.

**Kiedy działa (Acceptance Scenarios)**:

1. **Gdy** program wystartuje, **to** można zalogować się jako admin z hasłem admin, a na liście jest 20 książek.
2. **Gdy** program zostanie wyłączony i włączony, **to** po dawnych kontach i wypożyczeniach nie ma śladu.
3. **Gdy** w ustawieniach brakuje pierwszego admina, **to** program nie wystartuje i powie, czego brakuje.

## Wymagania (Requirements)

- **FR-101**: Dane są w prawdziwej bazie SQL (SQLite), która działa w pamięci programu i nie wymaga instalacji.
- **FR-102**: Są cztery tabele: konta, sesje, książki i wypożyczenia, dokładnie takie jak w [modelu danych](data-model.md).
- **FR-103**: Dwa konta nie mogą mieć tego samego loginu. Wielkość liter nie ma znaczenia: „Kasia” i „kasia” to ten sam login.
- **FR-104**: Klient nie może mieć dwa razy tej samej książki naraz.
- **FR-105**: Na start w bazie jest 20 książek z [listy](data-model.md#książki-na-start).
- **FR-106**: Na start w bazie jest jeden admin. Jego login i hasło pochodzą z ustawień `FirstAdmin:Login` i `FirstAdmin:Password`. Bez nich program nie startuje.
- **FR-107**: W bazie nigdy nie ma hasła ani refresh tokena. Są tylko ich skróty.
- **FR-108**: Książka nie ma liczby egzemplarzy i nikt jej nie sprawdza.
- **FR-109**: Każdy uruchomiony program ma własną bazę. Dwa programy naraz nie wchodzą sobie w drogę.

## Po czym poznać sukces (Success Criteria)

- **SC-101**: Program startuje bez żadnej bazy zainstalowanej na komputerze.
- **SC-102**: Nawet dwa żądania wysłane w tej samej chwili nie zrobią dwóch kont z tym samym loginem.

## Założenia (Assumptions)

- Danych nie trzeba zachowywać. Prawdziwa biblioteka potrzebowałaby bazy na dysku.
- Przeterminowana sesja, której nikt już nie odświeża, zostaje w bazie do wyłączenia programu. To mały wiersz, który nic nie otwiera.
