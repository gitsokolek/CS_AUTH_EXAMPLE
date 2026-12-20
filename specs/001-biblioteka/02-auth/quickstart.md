# Szybki start modułu 02: logowanie i tokeny (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

## Sprawdzenie ręczne

Na stronie: „Zabawa 1” z [szybkiego startu całości](../quickstart.md#zabawa-1-bilet-na-15-sekund).

W Postmanie, w kolekcji „Biblioteka: klient”, folder „1. Konto i tokeny”:

1. Załóż konto, zaloguj się i odśwież JWT.
2. Otwórz w odpowiedzi zakładkę „Cookies”. Jest tam `__Host-refresh-client` z cechą `HttpOnly`.
3. Zobacz, co robi kradzież. Skopiuj wartość ciasteczka, odśwież JWT, wpisz z powrotem starą wartość i odśwież jeszcze raz. Dostaniesz 401, a sesja się skończy.

## Testy tego modułu

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-namespace Biblioteka.Tests.Auth
```
