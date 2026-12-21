# Wymagania użytkownika (słowo w słowo)

↑ [Mapa dokumentów](README.md) · Gdzie co zrobiono: [śledzenie wymagań](traceability.md)

To oryginalna specyfikacja „Biblioteka – demo JWT i refresh tokenów”, przepisana bez żadnych zmian ze strony [docs/tokeny_jwt_-wymagania_projektu.html](../docs/tokeny_jwt_-wymagania_projektu.html). Wszystkie inne dokumenty tylko ją uszczegóławiają. Gdy dochodzi nowe wymaganie, dopisz je w obu miejscach z kolejnym numerem, a istniejących numerów nie zmieniaj. Wszystko, co jest pod kreską, musi być takie samo jak na stronie. Pilnuje tego test.

---

## 1. Cel projektu

<a id="p1-1"></a>**1.1** Chcę stworzyć przykładowy web service w C#, który pokazuje uwierzytelnianie i autoryzację przy użyciu JWT.

<a id="p1-2"></a>**1.2** To ma być demo JWT i refresh tokenów: jak działa uwierzytelnianie i autoryzacja oraz jak odświeża się JWT za pomocą refresh tokenów.

<a id="p1-3"></a>**1.3** Przykładem jest bardzo prosta biblioteka, w której zwykli użytkownicy (klienci) mogą wypożyczać książki i je oddawać.

<a id="p1-4"></a>**1.4** To projekt dydaktyczny, nie komercyjny, i ma być minimalistyczny.

## 2. Technologia

<a id="p2-1"></a>**2.1** Web service: C#, Visual Studio Community.

<a id="p2-2"></a>**2.2** Baza danych: prosta baza SQL typu in-memory, coś w rodzaju H2 w Spring Boot.

<a id="p2-3"></a>**2.3** Front end: framework najprostszy do implementacji. Może to być Node.js albo coś lepszego i prostszego.

## 3. Konta i uprawnienia

<a id="p3-1"></a>**3.1** Są trzy podstawowe typy kont: admin, bibliotekarz i klient.

<a id="p3-2"></a>**3.2** Dla uproszczenia nigdzie nie ma weryfikacji e-mail.

### Admin

<a id="p3-3"></a>**3.3** Admin nie może sam założyć sobie konta. Dlatego w konfiguracji projektu i w bazie musi już być przykładowy pierwszy admin (np. user: admin, password: admin).

<a id="p3-4"></a>**3.4** Admin może dodawać i kasować adminów oraz zmieniać im hasła.

<a id="p3-5"></a>**3.5** Admin może dodawać i kasować bibliotekarzy.

<a id="p3-6"></a>**3.6** Admin może zmieniać hasło dowolnemu klientowi i bibliotekarzowi.

<a id="p3-7"></a>**3.7** Admin może zmieniać status klientom ([pkt 5.3](#p5-3)).

### Bibliotekarz

<a id="p3-8"></a>**3.8** Bibliotekarz nie może sam siebie dodać. Robi to admin ([pkt 3.5](#p3-5)).

<a id="p3-9"></a>**3.9** Bibliotekarz może też sam zmienić sobie hasło.

<a id="p3-10"></a>**3.10** Bibliotekarz widzi listę klientów i to, jakie książki każdy z nich ma wypożyczone.

<a id="p3-11"></a>**3.11** Bibliotekarz też może zmieniać status klientom ([pkt 5.3](#p5-3)).

<a id="p3-12"></a>**3.12** Bibliotekarz może dodawać książki do kolekcji ([pkt 5.2](#p5-2)).

### Klient

<a id="p3-13"></a>**3.13** Klient może sam założyć sobie konto: zwykłe „załóż konto” z hasłem ([pkt 4.2](#p4-2)).

<a id="p3-14"></a>**3.14** Klient widzi listę książek do wypożyczenia i listę książek, które ma wypożyczone.

<a id="p3-15"></a>**3.15** Klient sam wypożycza książki z listy i je oddaje, bez udziału bibliotekarza.

<a id="p3-16"></a>**3.16** Klient ma status, od którego zależy, ile książek może mieć wypożyczonych ([pkt 5.3](#p5-3)).

## 4. Logowanie i tokeny

<a id="p4-1"></a>**4.1** Są trzy oddzielne endpointy logowania: dla klienta, dla admina i dla bibliotekarza.

<a id="p4-2"></a>**4.2** Endpoint logowania klientów daje też możliwość założenia sobie konta.

<a id="p4-3"></a>**4.3** Tokeny JWT mają być ważne 15 sekund. Jeśli ważność nie może być krótsza niż minuta, niech wynosi minutę.

<a id="p4-4"></a>**4.4** Po upływie ważności tokeny mają się odświeżać za pomocą refresh tokenów, jeśli mogą.

<a id="p4-5"></a>**4.5** Chodzi o to, by można było się tym bawić: jako admin zmieniać uprawnienia zwykłych użytkowników, a jako zwykły użytkownik widzieć efekty.

## 5. Książki i wypożyczenia

<a id="p5-1"></a>**5.1** Baza ma domyślnie zawierać na start około 20 książek.

<a id="p5-2"></a>**5.2** Dla uproszczenia bibliotekarz, dodając książkę, nie musi podawać liczby egzemplarzy, a system nie musi sprawdzać, czy pula danej książki się wyczerpała.

<a id="p5-3"></a>**5.3** Status klienta określa, ile książek może on mieć wypożyczonych:

| Status klienta | Maks. liczba wypożyczonych książek |
|---|---|
| bronze | 3 |
| silver | 5 |
| gold | 10 |
| platinum | 15 |

## 6. Interfejs użytkownika i API

<a id="p6-1"></a>**6.1** Całe UI ma być dostępne w przeglądarce, pod adresem URL.

<a id="p6-2"></a>**6.2** Status użytkownika ([pkt 5.3](#p5-3)) ma być wyświetlany w lewym górnym rogu.

<a id="p6-3"></a>**6.3** Endpointy mają być zrobione tak, by można było je wywoływać z Postmana.

<a id="p6-4"></a>**6.4** Stwórz do projektu w pełni funkcjonalne kolekcje Postmana, tak by można było się logować na dowolnym endpoincie logowania ([pkt 4.1](#p4-1)).

## 7. Kod i testy

<a id="p7-1"></a>**7.1** Kod ma być prosty, elegancki i zgodny z najnowszymi standardami OWASP.

<a id="p7-2"></a>**7.2** Kod ma być zgodny z SonarQube i napisany tak, żeby SonarQube nie zgłaszał zastrzeżeń.

<a id="p7-3"></a>**7.3** Cały kod ma być dokładnie opisany i obkomentowany, bo ma cele edukacyjne. Komentarze mają wyjaśniać:

- a) przy każdej klasie, metodzie i funkcji: po co jest oraz gdzie i w jakim celu jest używana;
- b) przy każdej sekcji i linijce kodu, także wewnątrz metod i funkcji: po co jest, co robi i w jakim celu.

<a id="p7-4"></a>**7.4** Wszystko ma być wyjaśnione tak, by bez trudności zrozumiał to zdolny uczeń szkoły podstawowej.

<a id="p7-5"></a>**7.5** Napisz testy do wszystkiego, co powinno podlegać testowaniu w profesjonalnym projekcie.

<a id="p7-6"></a>**7.6** Do rysunków i lekcji z [pkt 10.12](#p10-12) nie trzeba pisać testów kodowych. Testy mają tylko testować aplikację, a nie dokumentację. Testy dokumentacji, które już są, zostają.

## 8. Dokumentacja spec-kit

<a id="p8-1"></a>**8.1** Projekt ma być zgodny ze standardem spec-kit. Musi więc mieć konstytucję, specyfikacje, plany, research, data-model, kontrakty, quickstart, tasks itp.

<a id="p8-2"></a>**8.2** Pliki spec-kit mają być ułożone hierarchicznie: nadrzędne bardziej ogólne, a w każdym podfolderze czy module projektu bardziej szczegółowe. Dzięki temu nie urosną zbyt wielkie i zmieszczą się w kontekście nawet skromnego AI.

<a id="p8-3"></a>**8.3** Jako całość pliki spec-kit mają zawierać absolutnie wszystko, co ma zawierać ta aplikacja / usługa. Opis ma być tak dokładny, by z samych tych plików dało się dokładnie odtworzyć projekt od zera, z zachowaniem wszystkich jego wymagań.

<a id="p8-4"></a>**8.4** Gdy dochodzą nowe wymagania, uzupełniaj pliki spec-kit. Dopasowuj pliki spec-kit do projektu, a projekt do plików spec-kit. Pamiętaj, że spec-kit to świętość: to z niego ma się dać odtworzyć cały projekt ([pkt 8.3](#p8-3)).

<a id="p8-5"></a>**8.5** Pliki spec-kit mogą być plikami \*.html, nie muszą być plikami \*.md. Może nawet lepiej, jeśli będą plikami \*.html, chyba że pliki \*.html coś popsują.

<a id="p8-6"></a>**8.6** Twórz pliki spec-kit dla wszystkiego, dla czego się da, także dla skilli ([pkt 9.2](#p9-2)).

## 9. Sposób pracy

<a id="p9-1"></a>**9.1** Projekt możesz robić etapami / fazami.

<a id="p9-2"></a>**9.2** Jeśli trzeba, stwórz w tym projekcie skille, które będą dla ciebie przydatne.

## 10. Dokumentacja HTML

<a id="p10-1"></a>**10.1** W folderze docs ma powstać dokumentacja HTML: ładna stronka do przeglądania dokumentacji projektu, odpalana plikiem index.html.

<a id="p10-2"></a>**10.2** W index.html mają być odnośniki do trzech stron: wymagań projektu, opisu plików i kolekcji Postmana. Na każdej z nich ma być strzałeczka powrotu do index.html.

<a id="p10-3"></a>**10.3** Wymagania projektu to oryginalny dokument, na podstawie którego powstało dosłownie wszystko, nawet specyfikacja spec-kit. Nowe wymagania trzeba więc dopisywać i do niego, i do plików spec-kit ([pkt 8.4](#p8-4)).

<a id="p10-4"></a>**10.4** Opis plików ma mówić, który plik za co odpowiada, i ma być zgodny z faktami.

<a id="p10-5"></a>**10.5** Strona o kolekcjach Postmana ma być instrukcją obsługi: gdzie leżą kolekcje i jak działają.

<a id="p10-6"></a>**10.6** Dokumentacja HTML ma być właśnie taka, jaką już zrobiliśmy. Na podstawie plików spec-kit ma się dać ją odtworzyć tak samo jak cały projekt ([pkt 8.3](#p8-3)).

<a id="p10-7"></a>**10.7** W pliku readme.md ma być informacja, że w folderze docs jest index.html z wyjaśnieniami.

<a id="p10-8"></a>**10.8** Każde dodane wymaganie musi trafić do odpowiedniego pliku HTML i do odpowiednich plików spec-kit. To wymaganie też ma być opisane i w HTML, i w spec-kit ([pkt 10.3](#p10-3)).

<a id="p10-9"></a>**10.9** Nazwa pliku readme.md ma być zapisana małymi literami, chyba że to zaprzecza jakiejś rygorystycznej konwencji.

<a id="p10-10"></a>**10.10** Tylko w instrukcji kolekcji Postmana ([pkt 10.5](#p10-5)) ma być opisane, jak uruchomić serwer z palca z CMD i jak go wyłączyć. Ma tam też być informacja, pod jakim adresem i na jakim porcie usługa jest w przeglądarce.

<a id="p10-11"></a>**10.11** Ma być też oddzielny plik HTML zatytułowany „Uruchamianie i wyłączanie”, dostępny z index.html. Ma w nim być napisane, jak uruchomić i wyłączyć serwer oraz pod jakim adresem i na jakim porcie jest strona. Ten punkt zastępuje [pkt 10.10](#p10-10).

<a id="p10-12"></a>**10.12** Do instrukcji HTML mają dojść lekcje, które wyjaśniają działanie tokenów JWT i refresh tokenów ze wskazaniem na kod. Mają być przejrzystym kompendium wiedzy o JWT po stronie front endu i back endu, dostępnym z index.html, a gdy będą długie, podzielonym na podstrony ze spisem treści i odnośnikami do rozdziałów. Lekcje mają:

- a) zaczynać się od wstępu teoretycznego: co to są tokeny JWT i refresh tokeny, po co są, jak są wydawane, jak są odświeżane i jak są unieważniane, z odnośnikami do profesjonalnej dokumentacji w internecie, do miejsc w kodzie i do innych stron dokumentacji HTML;
- b) wyjaśniać, co dzieje się z tokenami podczas używania tej aplikacji: gdy użytkownik wchodzi na stronę usługi, gdy nie uda mu się zalogować, gdy token wygaśnie, gdy token jest odświeżany (gdzie i w jaki sposób) oraz jak, kiedy i w jaki sposób wykrywane są fałszywe tokeny i jak tokeny są unieważniane;
- c) przy każdym kroku podawać folder, klasę i metodę, które za niego odpowiadają, oraz ideę teoretyczną, czyli po co się to robi;
- d) pokazywać cały mechanizm po kolei, co najpierw, a co później, także na diagramach przepływów, przypadków użycia, UML i BPMN umieszczonych w HTML;
- e) być napisane profesjonalnie i dydaktycznie, dla zdolnego ucznia szkoły podstawowej, z analogiami z życia, na przykład dlaczego ktoś mógłby chcieć użyć fałszywego tokena, i bez enigmatycznych skrótów myślowych. Wszystkie zdania i diagramy mają być kompletne, spójne i jednoznaczne;
- f) zostać sprawdzone oczami zdolnego ucznia, który nic nie wie o JWT: czy wystarczą do napisania podobnej aplikacji, na przykład wypożyczalni kaset wideo albo sklepu internetowego. Luki trzeba poprawić. Sprawdza się i tekst, i diagramy.
