# Moduł 10: dokumentacja HTML (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Pliki: `docs`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [budowa stron](contracts/pages.md), [zamiana Markdownu na HTML](contracts/zamiana.md), [wygląd](contracts/styles.md), [treść opisu plików](contracts/opis-plikow.md), [treść instrukcji Postmana](contracts/kolekcje-postman.md), [treść strony o serwerze](contracts/uruchamianie.md), [treść lekcji](contracts/lekcja-1.md), [rysunki](contracts/rysunki.md)

Strona główna, cztery strony o projekcie i osiem lekcji o tokenach. Otwiera się je prosto z dysku, bez uruchamiania programu. Spełniają [historię 9](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

- **FR-1001**: W folderze `docs` jest strona główna `index.html` i strony z treścią: cztery o projekcie (wymagania projektu, opis plików, kolekcje Postmana oraz uruchamianie i wyłączanie) i osiem lekcji o tokenach (FR-1013).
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
- **FR-1013**: Osiem lekcji wyjaśnia tokeny JWT i refresh tokeny od zera, po stronie przeglądarki i serwera (wymaganie [10.12](../../requirements.md#p10-12)). Lekcje od 1 do 3 to teoria: rozmowa przeglądarki z serwerem, po co są tokeny oraz jak są wydawane, odświeżane i unieważniane. Lekcje od 4 do 6 mówią, co dzieje się w tej aplikacji: przy wejściu na stronę, przy udanym i nieudanym logowaniu, gdy JWT wygasa i jest odświeżany oraz gdy ktoś podrabia albo kradnie tokeny. Lekcja 7 to przepis na podobną aplikację, a lekcja 8 zbiera częste błędy i pytania z odpowiedziami. Każda lekcja ma kafelek na stronie głównej, spis treści na początku i odnośniki do poprzedniej i następnej lekcji na końcu.
- **FR-1014**: Przy każdym kroku lekcja podaje plik, klasę i metodę, które go wykonują, i mówi, po co się to robi. Ścieżka do pliku jest odnośnikiem, który otwiera kod w przeglądarce ([decyzja R-1010](research.md#r-1010-odnośniki-do-kodu)). Lekcje odsyłają też do dokumentacji w internecie: standardów RFC, OWASP, Microsoft Learn i MDN. Przy stronie po angielsku jest to napisane.
- **FR-1015**: Lekcje mają dziesięć rysunków w plikach SVG w folderze `docs/rysunki`: schematy blokowe, diagramy UML (przypadków użycia, stanów i sekwencji) i diagram BPMN. Każdy rysunek ma opis dla czytnika ekranu i podpis pod spodem, a kliknięty otwiera się w pełnym rozmiarze ([decyzja R-1009](research.md#r-1009-rysunki-w-plikach-svg)).
- **FR-1016**: Lekcje i rysunki nie mają własnych testów kodowych (wymaganie [7.6](../../requirements.md#p7-6)). Pilnują ich testy dokumentacji, które już są, i [przegląd oczami ucznia](quickstart.md#przegląd-lekcji).

## Przypadki brzegowe (Edge Cases)

- Nowe wymaganie dopisano tylko na stronie albo tylko w spec-kit: test pokazuje pierwszą linijkę, w której się różnią.
- Nowe wymaganie nie ma wiersza w śledzeniu albo wiersz nie mówi, gdzie jest opisane i jak je sprawdzić: test się nie udaje.
- Plik `readme.md` znowu nazywa się wielkimi literami: na Windowsie wszystko działa, ale na GitHubie odnośniki do niego by się zepsuły. Test rozróżnia wielkość liter, więc się nie udaje.
- Dopisana linijka kodu przesunęła następne: test podaje plik i numer, który przestał być prawdziwy.
- W kolekcji Postmana doszło żądanie albo zmieniła się jego nazwa: test pokazuje, czego brakuje w instrukcji.
- Zmienił się adres, port albo folder programu: test pokazuje, czego brakuje na stronie o serwerze.
- Doszła nowa strona, ale bez kafelka na stronie głównej albo bez opisu w spec-kit: test się nie udaje.
- Plik z kodem, do którego prowadzi lekcja, zmienił nazwę albo folder: test odnośników pokazuje zepsuty odnośnik w treści lekcji.
- W kodzie zmieniła się nazwa klasy albo metody, o której mówi lekcja: testy tego nie zauważą. Wychwyci to [przegląd lekcji](quickstart.md#przegląd-lekcji).
- W rysunku brakuje komentarza nad znacznikiem: test komentarzy się nie udaje.

## Po czym poznać sukces (Success Criteria)

- **SC-1001**: Ze strony głównej do każdej innej i z powrotem prowadzi jedno kliknięcie.
- **SC-1002**: Po zmianie jednego słowa na dowolnej stronie albo w jej opisie co najmniej jeden test się nie udaje.
- **SC-1003**: Na ekranie szerokości 320 pikseli, czyli na najmniejszym telefonie, żadnej strony nie trzeba przesuwać w bok.
- **SC-1004**: Uczeń, który przeczytał lekcje po kolei, odpowiada na pytania z lekcji 8 i wie, które pliki Biblioteki otworzyć, żeby napisać podobną aplikację.

## Założenia (Assumptions)

- Strony czyta człowiek. Spec-kit czyta człowiek i AI, dlatego zostaje w Markdownie ([decyzja R-1001](research.md)).
- Program nie wydaje tych stron. Wydaje tylko folder `wwwroot`.
- Przeglądarka jest aktualna.
