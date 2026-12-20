# Szybki start modułu 08: testy (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

Przed testami wyłącz program, jeśli działa. Inaczej Windows nie pozwoli zbudować go od nowa.

## W Visual Studio

Otwórz okno „Eksplorator testów” (menu Test) i kliknij „Uruchom wszystkie”.

## W konsoli

Wszystkie testy, około dwóch minut:

```powershell
dotnet test --solution CS_AUTH_EXAMPLE.slnx
```

Tylko szybkie testy, kilkanaście sekund:

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj
```

Tylko testy strony. Wymagają przeglądarki Microsoft Edge:

```powershell
dotnet test --project tests/Biblioteka.E2E/Biblioteka.E2E.csproj
```

Tylko zgodność ze spec-kit, po zmianie dokumentów albo kodu:

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-namespace Biblioteka.Tests.Project
```

Jedna klasa albo jeden test. Gwiazdka zastępuje dowolny początek lub koniec nazwy:

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-class *RefreshTests
```

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-method *JwtWorksForFifteenSeconds*
```

Żeby zobaczyć nazwy wszystkich testów, dodaj na końcu `--output Detailed`.

## Gdy test się nie uda

1. Przeczytaj opis testu w [contracts](contracts/tests-auth.md). Mówi, jaka zasada została złamana.
2. Przy testach zgodności komunikat wymienia wszystkie braki. Popraw to, co się myli: kod albo dokument.
3. Nie zmieniaj testu tylko po to, żeby przeszedł.
