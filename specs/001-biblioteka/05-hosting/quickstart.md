# Szybki start modułu 05: serwer (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

## Sprawdzenie ręczne

Uruchom program, a w drugim oknie konsoli wpisz:

```powershell
curl.exe -k -i https://localhost:7443/api/books
```

Zobaczysz kod 401, wyjaśnienie po polsku i nagłówki bezpieczeństwa. Przełącznik `-k` pozwala użyć lokalnego certyfikatu, któremu jeszcze nie zaufano. W oknie programu pojawi się wpis o odmowie.

Zobacz też, jak program odmawia startu bez pierwszego admina:

```powershell
dotnet run --project src/Biblioteka.Api --no-launch-profile
```

Bez profilu nie ma trybu Development, więc program kończy się wiadomością „Ustaw FirstAdmin:Login, czyli login pierwszego admina.”.

## Testy tego modułu

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-namespace Biblioteka.Tests.Hosting
```
