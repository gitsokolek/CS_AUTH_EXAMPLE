# Moduł 05: serwer (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Kod: `src/Biblioteka.Api/Hosting` i `Program.cs`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [ustawienia](contracts/configuration.md), [odpowiedzi i błędy](contracts/responses.md), [klasy i metody](contracts/code.md)

Wszystko, co jest wspólne dla strony i API: uruchamianie programu, szyfrowane połączenie, nagłówki bezpieczeństwa, zrozumiałe błędy, dziennik zdarzeń i ustawienia.

## Historie i testy (User Scenarios & Testing)

**Dla kogo**: dla osoby, która uruchamia program, i pośrednio dla wszystkich użytkowników.

**Kiedy działa (Acceptance Scenarios)**:

1. **Gdy** nacisnę F5 w Visual Studio, **to** przeglądarka otworzy działającą stronę.
2. **Gdy** wyślę do API zepsute dane, **to** dostanę zrozumiałe wyjaśnienie po polsku, bez nazw klas i bez śladów błędu.
3. **Gdy** w ustawieniach jest bezsensowna wartość, **to** program nie wystartuje i powie, co poprawić.

## Wymagania (Requirements)

- **FR-501**: Program działa tylko pod adresem `https://localhost:7443`. Zwykłego `http` nie obsługuje.
- **FR-502**: Strona i API są pod tym samym adresem. Dzięki temu nie trzeba pozwalać innym stronom na dostęp (CORS).
- **FR-503**: Każda odpowiedź ma [nagłówki bezpieczeństwa](contracts/responses.md#nagłówki).
- **FR-504**: Każdy błąd API ma format `application/problem+json` (RFC 9457) i wyjaśnienie po polsku. Nie zdradza szczegółów technicznych.
- **FR-505**: Żądanie może mieć najwyżej 16 KB. Połączenie jest szyfrowane TLS 1.2 albo 1.3.
- **FR-506**: Dziennik zapisuje logowania, odmowy, błędy i każdą zmianę: kto, co, kiedy i skąd. Nie ma w nim haseł, tokenów ani loginów.
- **FR-507**: Program sprawdza ustawienia przy starcie. Gdy są złe, nie rusza i mówi dlaczego.
- **FR-508**: Serwer wydaje tylko pliki strony: html, css, js i svg. Innych nie wyda, nawet gdyby leżały w folderze strony.
- **FR-509**: Serwer odpowiada tylko pod własną nazwą. Żądania z inną nazwą w nagłówku `Host` odrzuca.
- **FR-510**: Role i statusy w JSON, JWT, adresach i ciasteczkach to słowa pisane małą literą. Liczb serwer nie przyjmuje.
- **FR-511**: Konto admin/admin istnieje tylko w trybie Development. W innym trybie trzeba podać własne dane pierwszego admina.

## Przypadki brzegowe (Edge Cases)

- Niezalogowany pyta o adres, którego nie ma: 401, a nie 404. Serwer nie zdradza, jakie adresy istnieją.
- Ktoś wkłada do adresu znak nowej linii, żeby dopisać do dziennika fałszywe zdarzenie: w dzienniku zostaje jeden wiersz.
- W programie zdarza się niespodziewany błąd: użytkownik widzi „Coś poszło nie tak. Spróbuj ponownie.”, a szczegóły są tylko w dzienniku.

## Po czym poznać sukces (Success Criteria)

- **SC-501**: Nagłówki bezpieczeństwa są w odpowiedziach strony, API i przy błędach.
- **SC-502**: Po pełnym przejściu wszystkich zabaw w dzienniku nie ma żadnego hasła ani tokena.

## Założenia (Assumptions)

- Program działa na komputerze programisty i słucha tylko na nim, więc z innego komputera nie da się go otworzyć.
- Certyfikat https wystawia narzędzie .NET. Trzeba mu raz zaufać ([jak to zrobić](../quickstart.md#uruchomienie)).
