# Moduł 10: dokumentacja HTML (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Pliki: `docs`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [budowa stron](contracts/pages.md), [wygląd](contracts/styles.md), [treść opisu plików](contracts/opis-plikow.md), [treść instrukcji Postmana](contracts/kolekcje-postman.md), [treść strony o serwerze](contracts/uruchamianie.md)

Pięć stron do czytania o projekcie. Otwiera się je prosto z dysku, bez uruchamiania programu. Spełniają [historię 9](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

- **FR-1001**: W folderze `docs` jest strona główna `index.html` i cztery strony z treścią: wymagania projektu, opis plików, kolekcje Postmana oraz uruchamianie i wyłączanie.
- **FR-1002**: Na stronie głównej każda strona z treścią ma kafelek, który do niej prowadzi. Z każdej strony z treścią wraca się strzałką: w pasku na górze albo w stopce.
- **FR-1003**: Strona z wymaganiami jest źródłem całego projektu. Ma te same punkty, numery i słowa co [requirements.md](../../requirements.md).
- **FR-1004**: Opis plików mówi, który plik za co odpowiada przy logowaniu i tokenach. Numery linii, które podaje, są prawdziwe.
- **FR-1005**: Strona o kolekcjach Postmana to instrukcja obsługi: gdzie leżą pliki, jak je uruchomić, jak działa w nich JWT i co zrobić, gdy coś nie działa. Wymienia wszystkie foldery i żądania pod ich prawdziwymi nazwami.
- **FR-1006**: Strony wyglądają jednakowo, bo mają wspólny plik CSS. Mieszczą się na ekranie telefonu, a strony z treścią dają się wydrukować.
- **FR-1007**: Strony nie potrzebują serwera, internetu ani JavaScriptu.
- **FR-1008**: Każdą stronę da się odtworzyć ze spec-kit: te same znaczniki, te same reguły wyglądu i te same słowa.
- **FR-1009**: Każda linijka CSS i każdy stały element strony ma komentarz. Nie ma go tylko sama treść do czytania ([odstępstwo](plan.md#odstępstwa-complexity-tracking)).
- **FR-1010**: Plik [readme.md](../../../readme.md) w głównym folderze mówi, że w folderze `docs` jest `index.html` z wyjaśnieniami, i prowadzi do niego odnośnikiem. Jego nazwa jest zapisana małymi literami ([decyzja R-1006](research.md)).
- **FR-1011**: Każde nowe wymaganie trafia w dwa miejsca: do HTML-a i do spec-kit. W HTML-u zawsze na stronę z wymaganiami, a gdy zmienia coś, co opisuje inna strona, to także na nią. W spec-kit do [listy wymagań](../../requirements.md), do [śledzenia wymagań](../../traceability.md) i do dokumentów modułu, którego dotyczy.
- **FR-1012**: Strona „Uruchamianie i wyłączanie” mówi krok po kroku, jak uruchomić serwer w oknie CMD i jak go wyłączyć. Podaje też adres i port, pod którym strona programu jest w przeglądarce. Instrukcja Postmana tylko do niej odsyła. Polecenie, adres i port są takie same jak w [ustawieniach uruchamiania](../05-hosting/contracts/configuration.md#uruchamianie-propertieslaunchsettingsjson).

## Przypadki brzegowe (Edge Cases)

- Nowe wymaganie dopisano tylko na stronie albo tylko w spec-kit: test pokazuje pierwszą linijkę, w której się różnią.
- Nowe wymaganie nie ma wiersza w śledzeniu albo wiersz nie mówi, gdzie jest opisane i jak je sprawdzić: test się nie udaje.
- Plik `readme.md` znowu nazywa się wielkimi literami: na Windowsie wszystko działa, ale na GitHubie odnośniki do niego by się zepsuły. Test rozróżnia wielkość liter, więc się nie udaje.
- Dopisana linijka kodu przesunęła następne: test podaje plik i numer, który przestał być prawdziwy.
- W kolekcji Postmana doszło żądanie albo zmieniła się jego nazwa: test pokazuje, czego brakuje w instrukcji.
- Zmienił się adres, port albo folder programu: test pokazuje, czego brakuje na stronie o serwerze.
- Doszła nowa strona, ale bez kafelka na stronie głównej albo bez opisu w spec-kit: test się nie udaje.

## Po czym poznać sukces (Success Criteria)

- **SC-1001**: Ze strony głównej do każdej innej i z powrotem prowadzi jedno kliknięcie.
- **SC-1002**: Po zmianie jednego słowa na dowolnej stronie albo w jej opisie co najmniej jeden test się nie udaje.
- **SC-1003**: Na ekranie szerokości 320 pikseli, czyli na najmniejszym telefonie, żadnej strony nie trzeba przesuwać w bok.

## Założenia (Assumptions)

- Strony czyta człowiek. Spec-kit czyta człowiek i AI, dlatego zostaje w Markdownie ([decyzja R-1001](research.md)).
- Program nie wydaje tych stron. Wydaje tylko folder `wwwroot`.
- Przeglądarka jest aktualna.
