# Moduł 08: testy (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Kod: `tests`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [testy logowania i tokenów](contracts/tests-auth.md), [testy kont, książek i serwera](contracts/tests-library.md), [testy strony](contracts/tests-page.md), [testy zgodności](contracts/tests-project.md), [narzędzia testów](contracts/code.md)

Testy sprawdzają dwie rzeczy: czy program robi to, co obiecuje spec-kit, i czy spec-kit mówi prawdę o programie. Opisują [historię 8](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

- **FR-801**: Szybkie testy działają w pamięci, bez sieci i bez przeglądarki. Każdy test ma własny egzemplarz prawdziwego programu, własną bazę i własny zegar. Nie czeka 15 sekund, tylko przesuwa zegar.
- **FR-802**: Testy strony klikają w prawdziwej przeglądarce Microsoft Edge, niewidocznej na ekranie, i łączą się z prawdziwym serwerem. Błąd w skrypcie albo plik zablokowany przez zasady bezpieczeństwa też oznacza nieudany test. Dokumentację HTML otwierają prosto z dysku.
- **FR-803**: Testy zgodności porównują spec-kit z kodem, stroną, ustawieniami, kolekcjami Postmana i dokumentacją HTML, i to w obie strony. Pilnują też komentarzy w kodzie oraz odnośników i długości dokumentów.
- **FR-804**: Test musi wykrywać błąd. Gdy zepsuje się zachowanie, które opisuje, nie udaje się za każdym razem, a nie tylko czasem.
- **FR-805**: Wszystkie testy uruchamia jedno polecenie albo okno testów w Visual Studio.
- **FR-806**: Reguły SonarQube działają przy każdym budowaniu, w programie i w testach. Jedno ostrzeżenie zatrzymuje budowanie.

## Przypadki brzegowe (Edge Cases)

- Program już działa pod adresem `https://localhost:7443`: testy wybierają własne, wolne porty, więc sobie nie przeszkadzają. Trzeba go tylko wyłączyć na czas budowania, bo Windows nie pozwala podmienić pliku działającego programu.
- Nie ma przeglądarki Edge: nie udają się tylko testy strony. Komunikat mówi, czego brakuje.
- Kilka osób robi coś w tej samej chwili: test nie liczy na szczęście, tylko celowo spowalnia bazę.

## Po czym poznać sukces (Success Criteria)

- **SC-801**: Szybkie testy trwają mniej niż minutę, a wszystkie razem mniej niż trzy minuty.
- **SC-802**: Po celowym zepsuciu jednej zasady w kodzie co najmniej jeden test się nie udaje, a jego nazwa podpowiada, co jest nie tak.
- **SC-803**: Po dopisaniu do kodu pliku, adresu, metody albo wiadomości, której nie ma w spec-kit, test zgodności mówi, czego brakuje.

## Założenia (Assumptions)

- Testy działają na Windowsie z przeglądarką Microsoft Edge.
- Skrypty strony sprawdzają testy w przeglądarce. Osobnych testów JavaScriptu nie ma, bo wymagałyby Node.js.
- Testy sprawdzają, czy kolekcje Postmana są kompletne i opisane. Żądania z kolekcji wysyła dopiero Postman.
