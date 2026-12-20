# Szybki start modułu 09: skille (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

1. Otwórz główny folder projektu w Claude Code.
2. Poproś o nową funkcję zwykłymi słowami, na przykład: „Dodaj do książki rok wydania”. Claude otworzy skill `nowe-wymaganie`.
3. Wpisz `/sprawdz-projekt` albo zapytaj: „Czy wszystko działa?”.

Czy skille zgadzają się z opisem, sprawdza test:

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-method *SkillsMatchTheirContract*
```
