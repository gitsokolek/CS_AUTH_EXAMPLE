# Model danych modułu 04 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

Tabele `Books` i `Loans` oraz listę 20 książek opisuje [moduł 01](../01-data/data-model.md#tabela-books-klasa-book). Tutaj są dane, które wchodzą i wychodzą przez API. W JSON nazwy pól zaczynają się małą literą.

| Rekord | Kierunek | Pola |
|---|---|---|
| `NewBook` | wchodzi | `Title`, `Author`: wymagane, najwyżej 200 znaków |
| `NewLoan` | wchodzi | `BookId`: numer książki |
| `BookResponse` | wychodzi | `Id`, `Title`, `Author` |
| `LoanResponse` | wychodzi | `Id` (numer wypożyczenia, potrzebny przy oddawaniu), `BookId`, `Title`, `Author` |
| `LoansResponse` | wychodzi | `Limit`, `Items` (lista rekordów `LoanResponse`) |

## Limity

Klasa `LoanLimits` zamienia status na liczbę książek według tabeli z [FR-405](spec.md#wypożyczenia). To jedyne miejsce w kodzie, w którym są te liczby. Strona dostaje gotowy limit od serwera.

## Zasady

- Wypożyczenie łączy jedno konto z jedną książką i istnieje tylko do oddania.
- Liczba wypożyczeń może być większa od limitu tylko wtedy, gdy status został obniżony.
