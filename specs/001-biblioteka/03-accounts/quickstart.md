# Szybki start modułu 03: konta (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

## Sprawdzenie ręczne

Na stronie admina:

1. Dodaj drugiego admina, a potem spróbuj skasować oba konta. Pierwsze się uda, drugie już nie.
2. Ustaw klientowi nowe hasło. Na swojej stronie klient zobaczy, że musi zalogować się od nowa.
3. Kliknij „Usuń” przy bibliotekarzu. Przycisk zapyta „Na pewno usunąć?”, a drugie kliknięcie skasuje konto.

W Postmanie: kolekcja „Biblioteka: admin”, foldery od 2 do 4.

## Testy tego modułu

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-namespace Biblioteka.Tests.Accounts
```
