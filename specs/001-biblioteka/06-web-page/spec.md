# Moduł 06: strona (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Kod: `src/Biblioteka.Api/wwwroot`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [wygląd i teksty](contracts/ui.md), [funkcje](contracts/code.md), [reguły CSS](contracts/styles.md)

Strona w przeglądarce, na której można robić wszystko, na co pozwala rola, i na żywo oglądać swój JWT. Opisuje historie od 1 do 6 z [całej specyfikacji](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

### Cała strona

- **FR-601**: Całe UI jest pod jednym adresem. Rolę wybiera się w menu, czyli w końcówce adresu: `?rola=klient`, `?rola=bibliotekarz` albo `?rola=admin`. Bez niej działa strona klienta.
- **FR-602**: W lewym górnym rogu zawsze widać status zalogowanego klienta, na przykład „Status: gold”. U pracownika stoi tam nazwa roli, a bez zalogowania „Nie zalogowano”. Status pochodzi z JWT.
- **FR-612**: Każdy zalogowany może się wylogować i zmienić własne hasło.
- **FR-613**: Po wylogowaniu albo końcu sesji ze strony znikają JWT i wszystkie listy.
- **FR-614**: Po każdej czynności na górze strony pojawia się wiadomość, czy się udało, a jeśli nie, to dlaczego.
- **FR-615**: Dane od użytkowników, na przykład loginy i tytuły, strona pokazuje tylko jako zwykły tekst, nigdy jako HTML.
- **FR-616**: Strona działa na telefonie, da się jej używać samą klawiaturą i jest zrozumiała dla czytnika ekranu. Nawet na wąskim ekranie napisy na przyciskach i nazwy ról nie są łamane w środku słowa.
- **FR-618**: Wszystkie napisy są po polsku.

### Tokeny

- **FR-603**: Gdy JWT straci ważność, strona sama wymienia refresh token na nowy JWT i odświeża listy. Można to wyłączyć polem wyboru albo zrobić od razu przyciskiem.
- **FR-604**: Gdy serwer odpowie kodem 401, strona odświeża JWT i próbuje jeszcze raz. Robi to tylko raz.
- **FR-605**: Panel „Twój JWT” pokazuje cały bilet w trzech kolorach, odliczanie sekund i tabelę napisów z wyjaśnieniami.
- **FR-606**: Dziennik „Co się dzieje” pokazuje ostatnie 30 zdarzeń: każde żądanie z kodem odpowiedzi i wszystko, co dzieje się z tokenami.
- **FR-607**: JWT jest tylko w pamięci strony. Po ponownym otwarciu strona odzyskuje sesję dzięki refresh tokenowi z ciasteczka.
- **FR-608**: Dwie karty tej samej roli nie psują sobie sesji. Odświeżają JWT po kolei.
- **FR-617**: Gdy nowy JWT przynosi inny status, strona mówi o tym wprost: „Nowy JWT przyniósł zmianę statusu: bronze → gold.”.

### Strony ról

- **FR-609**: Klient widzi formularz zakładania konta, swoje książki z limitem i listę wszystkich książek. Wypożycza i oddaje jednym kliknięciem.
- **FR-610**: Bibliotekarz widzi klientów z ich książkami i statusami, które może zmieniać, formularz dodawania książki i listę książek.
- **FR-611**: Admin widzi wszystkie konta, zmienia statusy klientów, dodaje i kasuje pracowników oraz ustawia innym hasła. Kasowanie wymaga drugiego kliknięcia.

## Przypadki brzegowe (Edge Cases)

- Serwer nie odpowiada przez 10 sekund albo jest wyłączony: „Serwer nie odpowiada. Sprawdź, czy program działa.”.
- Przeglądarka ma wyłączony JavaScript: strona prosi o włączenie.
- Ktoś podmienia napisy w JWT w przeglądarce: zobaczy inny napis u siebie, ale serwer odrzuci taki bilet.

## Po czym poznać sukces (Success Criteria)

- **SC-601**: Po zmianie statusu przez admina klient widzi nowy napis w rogu bez żadnego kliknięcia.
- **SC-602**: Strona nie pobiera niczego spoza własnego serwera.
- **SC-603**: Każdy tekst ma kontrast co najmniej 4,5 do 1.

## Założenia (Assumptions)

- Strona zapisuje dane dopiero po kliknięciu. Nie ma szkiców ani cofania.
- Listy odświeżają się po każdej czynności i przy każdym nowym JWT, więc najrzadziej co 15 sekund.
- Przeglądarka jest aktualna: strona używa `Uint8Array.fromBase64`, Web Locks i `toSorted`.
