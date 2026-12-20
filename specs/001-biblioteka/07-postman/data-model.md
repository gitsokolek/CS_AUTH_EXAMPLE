# Model danych modułu 07 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

Kolekcje niczego nie zapisują na serwerze poza tym, co robi API. Między żądaniami pamiętają tylko zmienne. Wartości na początku są w kontraktach: [klient](contracts/klient.md#zmienne), [bibliotekarz](contracts/bibliotekarz.md#zmienne), [admin](contracts/admin.md#zmienne).

| Zmienna | Skąd się bierze | Kto jej używa |
|---|---|---|
| `baseUrl` | wpisana na stałe | każde żądanie |
| `autoRefresh` | ustawia użytkownik | skrypt odświeżający JWT |
| `login`, `password` | z odpowiedzi po założeniu konta albo wpisane na stałe | logowanie |
| `newPassword` | wpisana na stałe | zmiana hasła |
| `accessToken` | z logowania i odświeżania | nagłówek `Authorization` |
| `adminLogin`, `adminPassword`, `adminToken` | jak wyżej, ale dla admina | żądania, które w cudzej kolekcji robi admin |
| `clientId`, `accountId`, `bookId`, `loanId` | z odpowiedzi serwera | adresy i treść następnych żądań |

Refresh token nie jest zmienną. Postman trzyma go w swoim pudełku na ciasteczka (przycisk „Cookies”) i sam dołącza.
