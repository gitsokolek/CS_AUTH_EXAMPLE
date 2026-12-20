# Model danych modułu 03 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

Tabelę `Accounts` opisuje [moduł 01](../01-data/data-model.md#tabela-accounts-klasa-account). Tutaj są dane, które wchodzą i wychodzą przez API. W JSON nazwy pól zaczynają się małą literą.

| Rekord | Kierunek | Pola |
|---|---|---|
| `AccountResponse` | wychodzi | `Id`, `Login`, `Role`, `Status` (u pracowników `null`) |
| `ClientResponse` | wychodzi | `Id`, `Login`, `Status`, `Books` (lista rekordów `BookResponse`) |
| `StatusChange` | wchodzi | `Status`, wymagany |
| `NewAccount` | wchodzi | `Login`, `Password`. Rekord należy do [modułu 02](../02-auth/contracts/api.md), bo używa go też zakładanie konta. |
| `NewPassword` | wchodzi | `Password`. Też z modułu 02. |

## Wynik kasowania (wyliczenie `DeleteResult`)

| Wartość | Kiedy | Kod odpowiedzi |
|---|---|---|
| `Deleted` | konto skasowane | 204 |
| `NotFound` | nie ma takiego konta | 404 |
| `IsClient` | to konto klienta | 409 |
| `IsLastAdmin` | to jedyny admin | 409 |

## Jak zmienia się konto

```text
                    ┌── zmiana statusu (tylko klient) ──┐
                    ▼                                   │
założenie ──► konto istnieje ───────────────────────────┘
                    │  nowe hasło ──► koniec wszystkich sesji, konto zostaje
                    ▼
        skasowanie (tylko pracownik) ──► koniec wszystkich sesji, konta nie ma
```
