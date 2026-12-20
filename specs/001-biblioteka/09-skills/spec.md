# Moduł 09: skille i instrukcja dla Claude (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Pliki: `.claude/skills`, `CLAUDE.md`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [treść skilli](contracts/skills.md)

Skill to przepis na powtarzalną pracę, który AI otwiera, gdy jest potrzebny. Dzięki tym plikom Claude pracuje w tym projekcie tak, jak chce konstytucja. Opisują [historię 8](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

- **FR-901**: Skill `nowe-wymaganie` prowadzi przez dodanie albo zmianę wymagania w kolejności: wymaganie, dokumenty, test, kod, sprawdzenie. Każde wymaganie każe zapisać i w HTML-u, i w spec-kit ([FR-1011](../10-docs/spec.md)).
- **FR-902**: Skill `sprawdz-projekt` mówi, jak sprawdzić cały projekt i jak uczciwie opisać wynik.
- **FR-903**: Plik `CLAUDE.md` podaje w kilku zdaniach zasady, polecenia i to, który moduł opisuje który folder. Claude czyta go na początku każdej rozmowy, więc jest krótki.

## Przypadki brzegowe (Edge Cases)

- Nowa prośba kłóci się ze starszym wymaganiem albo z konstytucją: skill każe zapytać użytkownika, zanim coś się zmieni.
- Sprawdzenie wymaga pobrania czegoś z internetu: najpierw trzeba zapytać.
- Czegoś nie dało się sprawdzić: wynik mówi o tym wprost.

## Po czym poznać sukces (Success Criteria)

- **SC-901**: Prośba „dodaj do książki rok wydania” uruchamia skill `nowe-wymaganie`, a pierwszą zmianą jest wpis w spec-kit, a nie w kodzie.
- **SC-902**: Po użyciu `sprawdz-projekt` wiadomo, co działa, co nie działa i czego nie sprawdzono.

## Założenia (Assumptions)

- Skille są dla Claude Code. Inne AI albo człowiek mogą je czytać jak zwykłą instrukcję.
- Ogólne narzędzia spec-kit, na przykład `/speckit.plan`, nie są częścią projektu. Dokumenty mają układ, który te narzędzia rozumieją, więc można je dołożyć później.
