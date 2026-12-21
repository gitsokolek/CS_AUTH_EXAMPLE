# Specyfikacja: Biblioteka, demo JWT i refresh tokenów (Feature Specification)

↑ [Mapa dokumentów](../README.md) · [Wymagania użytkownika](../requirements.md)

Na tym piętrze: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · [śledzenie wymagań](traceability.md) · [lista kontrolna](checklists/requirements.md) · kontrakty: [adresy API](contracts/README.md), [bezpieczeństwo](contracts/security.md)

**Gałąź (Feature Branch)**: `develop` | **Utworzono (Created)**: 2026-12-19 | **Stan (Status)**: zrobione

Mała biblioteka z książkami, na której widać, jak działa logowanie za pomocą JWT i jak JWT odświeża się za pomocą refresh tokena. To program do nauki, a nie do prawdziwej pracy. Ten dokument opisuje całość. Szczegóły są w modułach na [mapie](../README.md#trzy-piętra).

## Historie użytkowników i testy (User Scenarios & Testing)

### Historia 1 (User Story 1): logowanie i bilet na 15 sekund (Priority: P1)

Użytkownik loguje się na stronie swojej roli i dostaje JWT. Widzi, co jest na nim napisane i ile sekund jeszcze działa.

**Dlaczego tak ważne (Why this priority)**: bez tego nie ma czego pokazywać.
**Jak sprawdzić osobno (Independent Test)**: zaloguj się jako admin i obejrzyj panel „Twój JWT”.

**Kiedy działa (Acceptance Scenarios)**:

1. **Mając** konto admina, **gdy** podam dobry login i hasło na stronie admina, **to** dostanę JWT ważny 15 sekund.
2. **Mając** konto klienta, **gdy** spróbuję zalogować się na stronie admina, **to** usłyszę „Zły login lub hasło.”.
3. **Mając** JWT starszy niż 15 sekund, **gdy** wyślę go do serwera, **to** dostanę odmowę z kodem 401.

### Historia 2 (User Story 2): odświeżanie za pomocą refresh tokena (Priority: P1)

Gdy JWT straci ważność, strona sama wymienia refresh token na nowy JWT. Użytkownik nie podaje hasła drugi raz.

**Dlaczego tak ważne (Why this priority)**: to główny temat projektu.
**Jak sprawdzić osobno (Independent Test)**: zaloguj się, poczekaj 15 sekund i popatrz na dziennik „Co się dzieje”.

**Kiedy działa (Acceptance Scenarios)**:

1. **Mając** otwartą sesję, **gdy** minie 15 sekund, **to** strona pokaże nowy JWT.
2. **Mając** wyłączone automatyczne odświeżanie, **gdy** kliknę coś po 15 sekundach, **to** w dzienniku zobaczę kod 401, odświeżenie i drugą, udaną próbę.
3. **Mając** zużyty refresh token, **gdy** ktoś użyje go drugi raz, **to** cała sesja się skończy.
4. **Gdy** się wyloguję, **to** od razu przestaną działać i JWT, i refresh token.

### Historia 3 (User Story 3): klient wypożycza książki (Priority: P1)

Klient sam zakłada konto, wybiera książki z listy i oddaje je bez pomocy bibliotekarza.

**Dlaczego tak ważne (Why this priority)**: to przykład, na którym widać działanie uprawnień.
**Jak sprawdzić osobno (Independent Test)**: załóż konto i wypożycz trzy książki. Czwartej serwer nie da.

**Kiedy działa (Acceptance Scenarios)**:

1. **Gdy** podam nowy login i dobre hasło, **to** konto powstanie ze statusem bronze, a strona od razu mnie zaloguje.
2. **Mając** status bronze i trzy książki, **gdy** spróbuję wypożyczyć czwartą, **to** zobaczę, że limit to 3.
3. **Gdy** oddam książkę, **to** zniknie z mojej listy i znów można coś wypożyczyć.

### Historia 4 (User Story 4): admin zmienia uprawnienia, klient widzi efekt (Priority: P1)

Admin zmienia klientowi status w jednej karcie, a klient widzi zmianę w drugiej, gdy odświeży się jego JWT.

**Dlaczego tak ważne (Why this priority)**: użytkownik napisał wprost, że chodzi o taką zabawę.
**Jak sprawdzić osobno (Independent Test)**: otwórz obok siebie stronę admina i stronę klienta, zmień status i poczekaj do 15 sekund.

**Kiedy działa (Acceptance Scenarios)**:

1. **Mając** zalogowanego klienta ze statusem bronze, **gdy** admin ustawi gold, **to** najpóźniej po 15 sekundach klient zobaczy w lewym górnym rogu „Status: gold” i nowy limit 10.
2. **Gdy** klient ma jeszcze stary JWT, **to** działa stary limit.

### Historia 5 (User Story 5): admin zarządza kontami (Priority: P2)

Admin dodaje i kasuje adminów i bibliotekarzy oraz ustawia innym nowe hasła.

**Dlaczego tak ważne (Why this priority)**: bez admina nie powstanie konto bibliotekarza.
**Jak sprawdzić osobno (Independent Test)**: dodaj bibliotekarza, zaloguj się na jego konto, a potem je skasuj.

**Kiedy działa (Acceptance Scenarios)**:

1. **Gdy** program rusza pierwszy raz, **to** istnieje już konto admin z hasłem admin.
2. **Gdy** admin skasuje bibliotekarza, **to** bibliotekarz natychmiast traci dostęp.
3. **Gdy** admin próbuje skasować ostatniego admina, **to** serwer odmawia.

### Historia 6 (User Story 6): bibliotekarz pracuje z klientami i książkami (Priority: P2)

Bibliotekarz widzi klientów z ich książkami, zmienia im status, dodaje książki i zmienia własne hasło.

**Dlaczego tak ważne (Why this priority)**: pokazuje trzecią rolę, z innymi uprawnieniami niż admin i klient.
**Jak sprawdzić osobno (Independent Test)**: zaloguj się jako bibliotekarz i dodaj książkę. Klient od razu ją zobaczy.

**Kiedy działa (Acceptance Scenarios)**:

1. **Mając** klienta z dwiema książkami, **gdy** bibliotekarz otworzy stronę, **to** zobaczy ich tytuły przy tym kliencie.
2. **Gdy** bibliotekarz doda książkę, podając tytuł i autora, **to** pojawi się ona na liście.

### Historia 7 (User Story 7): to samo w Postmanie (Priority: P2)

Każdy adres API można wywołać z gotowych kolekcji Postmana, po jednej dla każdej roli.

**Dlaczego tak ważne (Why this priority)**: w Postmanie widać same żądania i odpowiedzi, bez strony.
**Jak sprawdzić osobno (Independent Test)**: uruchom całą kolekcję przyciskiem „Run”. Wszystkie testy mają być zielone.

**Kiedy działa (Acceptance Scenarios)**:

1. **Gdy** uruchomię dowolną kolekcję na świeżo włączonym programie, **to** wszystkie żądania się udadzą.
2. **Gdy** uruchomię ją drugi raz, **to** znowu się udadzą.

### Historia 8 (User Story 8): nauka z kodu i odtwarzanie projektu (Priority: P3)

Uczeń czyta kod i rozumie każdą linijkę. Programista albo AI odtwarza projekt z samego spec-kit.

**Dlaczego tak ważne (Why this priority)**: projekt ma uczyć, a spec-kit ma przetrwać kod.
**Jak sprawdzić osobno (Independent Test)**: uruchom testy zgodności z folderu `tests/Biblioteka.Tests/Project`.

### Historia 9 (User Story 9): dokumentacja w przeglądarce (Priority: P3)

Czytelnik wie z pliku `readme.md`, że w folderze `docs` jest `index.html` z wyjaśnieniami. Otwiera go i przegląda wymagania, opis plików, instrukcję Postmana, opis uruchamiania serwera i lekcje o tokenach jak małą stronę internetową. Programu nie musi uruchamiać.

**Dlaczego tak ważne (Why this priority)**: program działa i bez niej, ale strona z wymaganiami to źródło całego projektu, więc musi być wygodna w czytaniu i zgodna ze spec-kit.
**Jak sprawdzić osobno (Independent Test)**: otwórz `docs/index.html`, wejdź na każdą stronę i wróć strzałką.

**Kiedy działa (Acceptance Scenarios)**:

1. **Gdy** otworzę `docs/index.html`, **to** zobaczę kafelki czterech stron o projekcie i ośmiu lekcji, a każdy prowadzi do jednej strony.
2. **Mając** otwartą jedną z tych stron, **gdy** kliknę strzałkę powrotu, **to** wrócę na stronę główną.
3. **Mając** same pliki spec-kit, **gdy** odtworzę z nich projekt, **to** powstanie też taka sama dokumentacja.

### Przypadki brzegowe (Edge Cases)

- Dwie osoby zakładają naraz konto z tym samym loginem: konto dostaje tylko jedna.
- Klient klika „Wypożycz” kilka razy naraz: limit i tak obowiązuje.
- Dwóch ostatnich adminów kasuje się nawzajem: jeden zostaje.
- Dwie karty przeglądarki chcą odświeżyć JWT w tej samej chwili: robią to po kolei i żadna nie traci sesji.
- Admin obniża status klientowi, który ma więcej książek, niż pozwala nowy limit: książki zostają, ale nowych nie wypożyczy.
- Program zostaje wyłączony: baza, konta i sesje znikają, a przy następnym starcie wszystko zaczyna się od nowa.

## Wymagania (Requirements)

### Wymagania techniczne wspólne dla całości (Functional Requirements)

- **FR-001**: Program jest demo JWT i refresh tokenów na przykładzie prostej biblioteki. Nie ma funkcji, o które nikt nie prosił.
- **FR-002**: Są trzy role: admin, bibliotekarz (`librarian`) i klient (`client`). Co wolno każdej z nich, mówi [tabela uprawnień](contracts/README.md#kto-co-może).
- **FR-003**: Program nigdzie nie pyta o adres e-mail ani go nie sprawdza.
- **FR-004**: Wszystko działa po otwarciu rozwiązania w Visual Studio Community i naciśnięciu startu. Nie trzeba instalować bazy ani innych programów.
- **FR-005**: Zmiana uprawnień klienta jest u niego widoczna bez ponownego logowania, gdy dostanie następny JWT.
- **FR-006**: Program spełnia zasady z [dokumentu o bezpieczeństwie](contracts/security.md).
- **FR-007**: Reguły SonarQube działają przy każdym budowaniu i nie zgłaszają żadnego zastrzeżenia.
- **FR-008**: Każda klasa, metoda i linijka kodu ma komentarz zgodny z zasadą IV [konstytucji](../../.specify/memory/constitution.md).
- **FR-009**: Spec-kit opisuje cały projekt, a testy pilnują, żeby był zgodny z kodem. Każde nowe wymaganie trafia i do niego, i do dokumentacji HTML ([FR-1011](10-docs/spec.md)).

Wymagania szczegółowe: [FR-1xx](01-data/spec.md), [FR-2xx](02-auth/spec.md), [FR-3xx](03-accounts/spec.md), [FR-4xx](04-books/spec.md), [FR-5xx](05-hosting/spec.md), [FR-6xx](06-web-page/spec.md), [FR-7xx](07-postman/spec.md), [FR-8xx](08-tests/spec.md), [FR-9xx](09-skills/spec.md), [FR-10xx](10-docs/spec.md).

### Najważniejsze rzeczy (Key Entities)

Konto, sesja, książka, wypożyczenie, JWT i refresh token. Opisuje je [model danych](data-model.md).

## Po czym poznać sukces (Success Criteria)

- **SC-001**: Od otwarcia projektu do zalogowania się na stronie mija mniej niż pięć minut, bez instalowania czegokolwiek poza Visual Studio.
- **SC-002**: Zmiana statusu zrobiona przez admina jest widoczna u klienta najpóźniej po 15 sekundach.
- **SC-003**: JWT działa najwyżej 15 sekund, a po wylogowaniu ani chwili dłużej.
- **SC-004**: Budowanie kończy się bez jednego ostrzeżenia, a wszystkie testy przechodzą.
- **SC-005**: Każde z wymagań użytkownika ma wskazane miejsce w spec-kit i test albo inny sposób sprawdzenia.

## Założenia (Assumptions)

- Program działa na jednym komputerze, pod adresem `https://localhost:7443`, dla jednej osoby, która się uczy.
- Na komputerze jest Windows z Visual Studio Community i .NET 11. Testy strony potrzebują przeglądarki Microsoft Edge.
- Przeglądarka jest aktualna. Starych wersji nie obsługujemy.
- Klient może zmienić własne hasło, choć wymagania mówią tylko o bibliotekarzu. Wymaga tego OWASP ASVS 6.2.2.
- Admin nie kasuje kont klientów, bo wymagania na to nie pozwalają.
