# Decyzje modułu 09: skille (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-901 Tylko dwa skille

- **Decyzja (Decision)**: `nowe-wymaganie` i `sprawdz-projekt`.
- **Dlaczego (Rationale)**: wymaganie [9.2](../../requirements.md#p9-2) prosi o skille, które naprawdę się przydadzą. Powtarzają się dwie prace: dodawanie czegoś zgodnie ze spec-kit i sprawdzanie, czy wszystko gra.
- **Odrzucone (Alternatives considered)**: osobne skille do komentarzy, do bezpieczeństwa i do Postmana. Ich zasady są w konstytucji i w testach, więc skill tylko by je powtarzał.

## R-902 Krótki `CLAUDE.md`

- **Decyzja**: najwyżej jedna strona: zasady, polecenia, mapa folderów.
- **Dlaczego**: Claude czyta go w każdej rozmowie, więc długi plik zabierałby miejsce na właściwą pracę. Szczegóły są w module, którego akurat dotyczy zmiana.

## R-903 Nagłówki pilnowane testem

- **Decyzja**: nagłówek i tytuły kroków każdego skilla są przepisane w [kontrakcie](contracts/skills.md), a test porównuje je z plikiem.
- **Dlaczego**: od opisu w nagłówku zależy, czy Claude w ogóle otworzy skill. Przypadkowa zmiana mogłaby go po cichu wyłączyć.
