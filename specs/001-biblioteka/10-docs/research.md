# Decyzje modułu 10: dokumentacja HTML (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-1001 Dokumentacja HTML obok spec-kit, a nie zamiast niego

- **Decyzja (Decision)**: strony z folderu `docs` to wynik pracy, tak samo jak kod. Spec-kit zostaje w Markdownie i je opisuje.
- **Dlaczego (Rationale)**: wymaganie [10.1](../../requirements.md#p10-1) chce ładnej stronki do przeglądania, a [decyzja R-8](../research.md#r-8) wylicza, co by się popsuło, gdyby w HTML-u był sam spec-kit. Osobny folder daje jedno i drugie.
- **Odrzucone (Alternatives considered)**: spec-kit w HTML-u (psuje narzędzia), same pliki Markdown (przeglądarka nie pokaże ich jako strony).

## R-1002 Treść stoi w spec-kit, a test porównuje z nią stronę

- **Decyzja**: treść stron jest w kontraktach, zapisana w Markdownie. Test zamienia stronę na Markdown i porównuje linijka po linijce.
- **Dlaczego**: wymaganie [10.6](../../requirements.md#p10-6) chce odtworzyć taką samą dokumentację. Opis własnymi słowami dałby tylko podobną.
- **Odrzucone**: program, który sam tworzy strony ze spec-kit (dodatkowe narzędzie dla pięciu stron, o którego uruchomieniu łatwo zapomnieć), gotowa biblioteka do Markdownu (nowy pakiet, a wystarczy krótka tabela zamian).

## R-1003 Numery linii pilnowane testem

- **Decyzja**: opis plików podaje numery linii, a [tabela w kontrakcie](contracts/opis-plikow.md#numery-linii) mówi, co w tych liniach stoi.
- **Dlaczego**: z numerem szybciej znajduje się miejsce w kodzie, ale każda dopisana linijka przesuwa następne. Test od razu mówi, który numer przestał być prawdziwy.
- **Odrzucone**: strona bez numerów (trudniej coś znaleźć), numery bez testu (po pierwszej zmianie kodu strona mówiłaby nieprawdę).

## R-1004 Wspólny plik CSS i reguły tylko dla jednej strony

- **Decyzja**: wspólny wygląd jest w `dokumentacja.css`, a reguły potrzebne jednej stronie w jej elemencie `<style>`.
- **Dlaczego**: strona z wymaganiami inaczej układa wszystkie listy i nagłówki, żeby zmieścić numery punktów. We wspólnym pliku te reguły zepsułyby pozostałe strony. Zakaz stylów w HTML-u z [modułu 06](../06-web-page/plan.md#zasady) wynika z nagłówka CSP, a tutaj nie ma serwera, który by go wysłał.

## R-1005 Nazwa przy każdej tabeli

- **Decyzja**: tabela ma `aria-label` z nazwą nagłówka, pod którym stoi. Wyróżnione słowa mają znacznik `<strong>`, a nie `<b>`.
- **Dlaczego**: czytnik ekranu mówi wtedy, co jest w tabeli. Prosi też o to SonarQube (wymaganie [7.2](../../requirements.md#p7-2)), gdy sprawdza pliki HTML.

## R-1006 Nazwa `readme.md` małymi literami

- **Decyzja**: plik z opisem projektu w głównym folderze nazywa się `readme.md`, a nie `README.md`.
- **Dlaczego**: wymaganie [10.9](../../requirements.md#p10-9) chce małych liter, o ile nie zabrania tego rygorystyczna konwencja. Takiej nie ma. GitHub pokazuje `readme.md` na stronie projektu tak samo jak `README.md`, a żadne narzędzie, z którego korzysta projekt, nie szuka tego pliku po nazwie. Wielkie litery to tylko zwyczaj. Wymagają ich poradniki, których nie trzeba stosować, na przykład [standard-readme](https://github.com/RichardLitt/standard-readme/blob/main/spec.md).
- **Uwaga**: Windows nie rozróżnia wielkości liter, a GitHub tak. Taką zmianę nazwy robi się poleceniem `git mv`, bo inaczej Git jej nie zauważy.
- **Czego to nie dotyczy**: plików `CLAUDE.md` i `SKILL.md`, bo właśnie takich nazw szuka Claude Code. Także plików `README.md` w folderach spec-kit: do mapy dokumentów prowadzi odnośnik z konstytucji, a ją zmienia tylko właściciel projektu.

## R-1007 Serwer wyłącza się skrótem Ctrl + C

- **Decyzja**: strona „Uruchamianie i wyłączanie” każe wyłączać serwer skrótem Ctrl + C i mówi wprost, że Ctrl + Z tego nie robi.
- **Dlaczego**: w prośbie, z której powstało wymaganie [10.10](../../requirements.md#p10-10), przy Ctrl + Z stał znak zapytania. Sprawdziliśmy to w prawdziwym oknie CMD. Po Ctrl + Z serwer dalej odpowiada, bo w CMD to tylko znak końca danych. Po Ctrl + C kończy pracę od razu i zwalnia port.
- **Odrzucone**: zamykanie okna krzyżykiem jako główny sposób. Też wyłącza serwer, ale razem z oknem znika wszystko, co program w nim napisał.
