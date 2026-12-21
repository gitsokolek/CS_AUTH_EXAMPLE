# Model danych modułu 10 (Data Model)

↑ [Specyfikacja modułu](spec.md) · [Model całości](../data-model.md)

Strony niczego nie zapamiętują. Ważne jest tylko to, skąd pochodzi każda informacja, bo tam trzeba ją zmienić najpierw.

| Co widać na stronie | Skąd się bierze | Kto pilnuje zgodności |
|---|---|---|
| punkty wymagań | [requirements.md](../../requirements.md) | `PageMatchesItsDescription` |
| numery linii w opisie plików | kod programu | `LineNumbersAreTrue` |
| foldery, żądania i ich liczba w instrukcji | pliki z folderu `postman` | `ManualListsEveryRequest` |
| polecenie, adres i port na stronie o serwerze | [ustawienia uruchamiania](../05-hosting/contracts/configuration.md#uruchamianie-propertieslaunchsettingsjson) | `ServerPageTellsTheTruth` |
| pozostała treść | [kontrakty tego modułu](contracts/pages.md#strony) | `PageMatchesItsDescription`, `IndexMatchesTheContract` |
| ścieżki do plików z kodem w lekcjach | pliki z folderów `src` i `tests` | `EveryLinkWorks` sprawdza, czy plik istnieje, a przegląd, czy klasa i metoda się zgadzają |
| rysunki w lekcjach | [kontrakt rysunków](contracts/rysunki.md) | przegląd |
| napisy „10 działów” i „3 kolekcje” na kafelkach | liczba działów w [requirements.md](../../requirements.md) i liczba plików w folderze `postman` | przegląd |
| adres, pierwszy admin, technologia i ważność JWT na stronie głównej | [ustawienia programu](../05-hosting/contracts/configuration.md) i [plan całości](../plan.md#technika-technical-context) | przegląd |

## Adresy na stronie z wymaganiami

| Adres | Dokąd prowadzi |
|---|---|
| `#dzial-5` | dział 5 |
| `#p5-3` | punkt 5.3 |
| `#p7-3a` | podpunkt a) w punkcie 7.3 |

Numerów raz nadanych nie zmieniamy, więc odnośniki nigdy się nie psują.

## Adresy w lekcjach

Spis treści lekcji prowadzi do kotwic, na przykład `lekcja_2_po_co_tokeny.html#budowa`. Nazwy kotwic są krótkie i bez polskich liter, a raz nadane się nie zmieniają.
