# Plan modułu 10: dokumentacja HTML (Implementation Plan)

↑ [Specyfikacja modułu](spec.md) · [Plan całości](../plan.md) · [Decyzje](research.md) · [Budowa stron](contracts/pages.md)

## Streszczenie (Summary)

Pięć zwykłych plików HTML i jeden plik CSS. Nie ma skryptów, obrazków w osobnych plikach ani cudzych bibliotek. Treść każdej strony stoi też w spec-kit, a test porównuje jedno z drugim.

## Pliki (Project Structure)

| Plik | Co w nim jest | Skąd jego treść |
|---|---|---|
| `docs/index.html` | strona główna: kilka faktów i kafelki z odnośnikami | [budowa stron](contracts/pages.md#strona-główna) |
| `docs/tokeny_jwt_-wymagania_projektu.html` | wymagania projektu, źródło wszystkiego | [requirements.md](../../requirements.md) |
| `docs/opis_plików.html` | który plik za co odpowiada | [opis plików](contracts/opis-plikow.md) |
| `docs/kolekcje_postman.html` | instrukcja obsługi kolekcji Postmana | [kolekcje Postmana](contracts/kolekcje-postman.md) |
| `docs/uruchamianie_i_wyłączanie.html` | jak uruchomić i wyłączyć serwer oraz gdzie jest strona programu | [uruchamianie i wyłączanie](contracts/uruchamianie.md) |
| `docs/dokumentacja.css` | wspólny wygląd wszystkich stron | [wygląd](contracts/styles.md) |

O stronach mówi też plik `readme.md` w głównym folderze, w części „Dokumentacja”: że w folderze `docs` jest `index.html` z wyjaśnieniami, co w nich jest i jak je otworzyć. Resztę tego pliku opisuje [plan całości](../plan.md#pliki-w-głównym-folderze).

## Jak powstaje strona z treścią

1. Weź [szkielet](contracts/pages.md#szkielet-strony-z-treścią) i wpisz tytuł i podtytuł z [tabeli stron](contracts/pages.md#strony).
2. Zamień treść z Markdownu na HTML według [tabeli zamian](contracts/pages.md#zamiana-markdownu-na-html).
3. Jeśli strona ma własne reguły w [kontrakcie wyglądu](contracts/styles.md), wstaw je do elementu `<style>`.
4. Dopisz komentarze według zasady IV konstytucji. Sama treść ich nie potrzebuje.
5. W opisie plików sprawdź numery linii w gotowym kodzie. Po odtworzeniu projektu od zera mogą być inne niż w spec-kit. Popraw je wtedy na stronie i w [jej opisie](contracts/opis-plikow.md#numery-linii).

## Jak zmieniać strony

- **Nowe wymaganie**, każde bez wyjątku: dopisz ten sam punkt w [requirements.md](../../requirements.md) i na stronie z wymaganiami, a potem wiersz w [śledzeniu wymagań](../../traceability.md). Popraw dokumenty modułu, którego dotyczy. Gdy zmienia coś, co opisuje inna strona, popraw też ją i jej kontrakt. Gdy dochodzi cały dział, popraw liczbę działów na kafelku. Przez wszystkie kroki prowadzi skill `nowe-wymaganie` ([moduł 09](../09-skills/contracts/skills.md#nowe-wymaganie)).
- **Opis plików, instrukcja Postmana i strona o serwerze**: najpierw zmień treść w kontrakcie, a potem na stronie.
- **Nowa strona**: wiersz w [tabeli stron](contracts/pages.md#strony) i w tabeli plików powyżej, treść w `contracts/` i kafelek na stronie głównej.

## Zgodność z konstytucją (Constitution Check)

Zasada I: strony powstają ze spec-kit, a testy z `DocsTests` pilnują, żeby były z nim zgodne. Zasada II: sam HTML i CSS, bez nowych pakietów i narzędzi. Zasada III: na stronach nie ma prawdziwych haseł ani tokenów, a konto admin/admin to przykład z wymagania 3.3.

## Odstępstwa (Complexity Tracking)

| Zasada | Odstępstwo | Dlaczego |
|---|---|---|
| IV. Każda linijka wyjaśniona | Nagłówki, akapity, listy i tabele z treścią stron nie mają komentarzy. Mają je wszystkie stałe elementy, strona główna i reguły CSS. | To tekst do czytania, a nie kod. Komentarz przy akapicie powtarzałby jego słowa, a tego ta sama zasada zabrania. |
