# Szybki start modułu 04: książki i wypożyczenia (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

## Sprawdzenie ręczne

Na stronie klienta:

1. Wypożycz trzy książki i spróbuj wypożyczyć czwartą. Serwer odmówi i poda limit.
2. Oddaj jedną. Znów możesz wypożyczyć inną.
3. Poproś admina albo bibliotekarza o status silver. Najpóźniej po 15 sekundach limit wzrośnie do 5.

W Postmanie: kolekcja „Biblioteka: klient”, foldery 2 i 3.

## Testy tego modułu

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-namespace Biblioteka.Tests.Books
```
