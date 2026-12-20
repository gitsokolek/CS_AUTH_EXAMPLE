# Plan modułu 09: skille (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Treść skilli](contracts/skills.md)

## Streszczenie (Summary)

Trzy krótkie pliki Markdown. `CLAUDE.md` Claude czyta zawsze, a skill dopiero wtedy, gdy jego opis pasuje do prośby użytkownika.

## Pliki (Project Structure)

| Plik | Co w nim jest |
|---|---|
| [`CLAUDE.md`](../../../CLAUDE.md) | zasady, polecenia, tabela folderów i modułów |
| [`.claude/skills/nowe-wymaganie/SKILL.md`](../../../.claude/skills/nowe-wymaganie/SKILL.md) | jak dodać albo zmienić funkcję |
| [`.claude/skills/sprawdz-projekt/SKILL.md`](../../../.claude/skills/sprawdz-projekt/SKILL.md) | jak sprawdzić cały projekt |

Plik `.claude/settings.local.json` z prywatnymi ustawieniami jednego komputera nie należy do projektu. Git go pomija.

## Jak to działa

1. Claude Code czyta nagłówki wszystkich skilli: nazwę i opis. Opis mówi, kiedy skill się przydaje.
2. Gdy prośba pasuje, otwiera cały plik i idzie krok po kroku. Można go też wywołać samemu, na przykład `/sprawdz-projekt`.
3. Skill nie powtarza zasad z innych dokumentów, tylko do nich odsyła. Dzięki temu nie trzeba poprawiać go przy każdej zmianie.

## Zgodność z konstytucją (Constitution Check)

Zasada I: skill `nowe-wymaganie` pilnuje kolejności. Zasada II: są tylko dwa skille, bo tylko te dwie prace się powtarzają. Odstępstw nie ma.
