# Model danych modułu 09 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

Skille nie mają własnych danych. Opisem jest sam układ pliku `SKILL.md`:

| Część | Zasady |
|---|---|
| folder | `.claude/skills/nazwa-skilla`, małe litery, cyfry i myślniki, bez polskich znaków |
| nagłówek | między dwiema linijkami `---`, w formacie YAML |
| `name` | taka sama jak nazwa folderu |
| `description` | najpierw co skill robi, a potem kiedy go użyć, najwyżej 1024 znaki |
| treść | tytuł, odnośniki do dokumentów i kroki z numerami jako nagłówki drugiego stopnia |
