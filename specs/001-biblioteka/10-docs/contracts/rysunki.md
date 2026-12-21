# Rysunki do lekcji (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Zamiana Markdownu na HTML](zamiana.md)

Dziesięć rysunków leży w folderze `docs/rysunki`. Lekcja pokazuje rysunek tak, jak mówi [tabela zamian](zamiana.md#lekcje). Opis dla czytnika ekranu i podpis pod rysunkiem stoją w treści lekcji, a kod rysunku w osobnym dokumencie z tabeli na dole.

## Zasady

- Rysunek to plik SVG bez elementu `<style>`. Kolory, czcionki i grubości linii są w atrybutach, więc rysunek nie potrzebuje reguł z [kontraktu wyglądu](styles.md) ([decyzja R-1009](../research.md#r-1009-rysunki-w-plikach-svg)).
- Rysunek ma 760 pikseli szerokości, mniej więcej tyle, co kartka strony z treścią. Na węższym ekranie się zmniejsza, a po kliknięciu otwiera się w pełnym rozmiarze.
- Pierwsza linijka pliku to komentarz „Po co” i „Gdzie i w jakim celu”. Nad każdą następną linijką ze znacznikiem stoi komentarz, który mówi, co ta linijka rysuje (zasada IV konstytucji). Jedna linijka to jedna rzecz na rysunku, na przykład prostokąt razem z napisem albo strzałka razem z podpisem.
- Na początku każdego rysunku są nazwa w znaczniku `<title>`, groty strzałek i białe tło.
- Napisy mają czcionkę Segoe UI albo Arial, a kod czcionkę Consolas.
- Na diagramach sekwencji ciągła strzałka z pełnym grotem to wywołanie albo żądanie, a przerywana z pustym grotem to odpowiedź. Napis nad strzałką ma białą obwódkę, żeby linie życia go nie przekreślały.

## Kolory

| Kolor | Co znaczy |
|---|---|
| `#0f4761` | linie, strzałki i ramki, tak jak akcent stron z treścią |
| `#e7f0f5` | tło prostokątów, stanów i owali |
| `#a3263f`, `#5b3f9e`, `#0b6078` | nagłówek, treść i podpis JWT, tak samo jak w ramce „Twój JWT” na stronie aplikacji |
| `#b3261e` | oszust, błąd i odmowa |
| `#1e7b34` | sukces |

## Spis rysunków

| Plik | Lekcja | Rodzaj | Kod |
|---|---|---|---|
| `budowa_jwt.svg` | [2](lekcja-2.md#budowa) | schemat | [budowa-jwt.md](rysunki/budowa-jwt.md) |
| `mapa_klas.svg` | [3](lekcja-3.md#mapa) | schemat | [mapa-klas.md](rysunki/mapa-klas.md) |
| `os_czasu_sesji.svg` | [3](lekcja-3.md#odswiezanie) | oś czasu | [os-czasu-sesji.md](rysunki/os-czasu-sesji.md) |
| `stany_sesji.svg` | [3](lekcja-3.md#uniewaznianie) | diagram stanów UML | [stany-sesji.md](rysunki/stany-sesji.md) |
| `przypadki_uzycia.svg` | [4](lekcja-4.md#przypadki) | diagram przypadków użycia UML | [przypadki-uzycia.md](rysunki/przypadki-uzycia.md) |
| `wejscie_na_strone.svg` | [4](lekcja-4.md#wejscie) | diagram BPMN | [wejscie-na-strone.md](rysunki/wejscie-na-strone.md) |
| `logowanie.svg` | [4](lekcja-4.md#udane) | diagram sekwencji UML | [logowanie.md](rysunki/logowanie.md) |
| `odswiezanie.svg` | [5](lekcja-5.md#odswiezanie) | diagram sekwencji UML | [odswiezanie.md](rysunki/odswiezanie.md) |
| `straznik.svg` | [6](lekcja-6.md#straznik) | schemat blokowy | [straznik.md](rysunki/straznik.md) |
| `kradziez_kwitu.svg` | [6](lekcja-6.md#kwit) | diagram sekwencji UML | [kradziez-kwitu.md](rysunki/kradziez-kwitu.md) |
