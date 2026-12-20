# Szybki start modułu 01: dane (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

## Sprawdzenie ręczne

1. Uruchom program i zaloguj się jako bibliotekarz. Na liście jest 20 książek.
2. Dodaj książkę, wyłącz program i włącz go znowu. Książki nie ma, a bibliotekarza trzeba dodać od nowa.

## Testy tego modułu

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-method *LibraryStartsWithTwentyBooks* *FirstAdminExistsFromTheStart* *ProductionNeedsItsOwnFirstAdmin* *DatabaseKeepsOnlyTheHash*
```
