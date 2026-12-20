# Moduł 07: kolekcje Postmana (Feature Specification)

↑ [Cała aplikacja](../spec.md) · Pliki: `postman`

W tym module: [plan](plan.md) · [decyzje](research.md) · [model danych](data-model.md) · [szybki start](quickstart.md) · [zadania](tasks.md) · kontrakty: [klient](contracts/klient.md), [bibliotekarz](contracts/bibliotekarz.md), [admin](contracts/admin.md), [budowa kolekcji](contracts/format.md)

Gotowe zestawy żądań, po jednym dla każdej roli. Widać w nich same żądania i odpowiedzi, bez strony. Opisują [historię 7](../spec.md#historie-użytkowników-i-testy-user-scenarios--testing).

## Wymagania (Requirements)

- **FR-701**: Są trzy kolekcje: klient, bibliotekarz i admin. Każda loguje się pod adresem swojej roli.
- **FR-702**: Każdą kolekcję można uruchomić w całości na świeżo włączonym programie, a potem jeszcze raz. Wszystkie testy muszą przejść. Trzy kolekcje mogą też działać jednocześnie.
- **FR-703**: Razem kolekcje wywołują każdy adres API.
- **FR-704**: JWT dołącza się sam. Gdy straci ważność, kolekcja odświeża go przed następnym żądaniem. Dotyczy to też JWT admina, którego potrzebują kolekcje klienta i bibliotekarza, więc między żądaniami można robić przerwy, aż do końca sesji ([FR-208](../02-auth/spec.md)). Odświeżanie można wyłączyć zmienną `autoRefresh` = `nie`, żeby zobaczyć kod 401.
- **FR-705**: Każde żądanie ma opis po polsku i co najmniej jeden test.
- **FR-706**: Każda linijka skryptów ma komentarz, tak samo jak reszta kodu.
- **FR-707**: Kolekcje działają także wtedy, gdy komputer nie ufa jeszcze lokalnemu certyfikatowi. Wyjątkiem jest samoczynne odświeżanie. Potrzebuje zaufanego certyfikatu albo wyłączonej opcji „SSL certificate verification”, a jeśli nie działa, samo mówi, co zrobić.

## Przypadki brzegowe (Edge Cases)

- Refresh tokena nie ma, bo program uruchomiono od nowa: konsola Postmana pokaże wyjaśnienie z serwera, a żądanie skończy się kodem 401. Trzeba się zalogować.
- Więcej niż 30 prób logowania na minutę: kod 429. Trzeba chwilę poczekać.

## Po czym poznać sukces (Success Criteria)

- **SC-701**: Trzy kolekcje uruchomione jednocześnie kończą się bez żadnego błędu.
- **SC-702**: Po zmianie statusu kolekcja klienta pokazuje limit 10 bez ponownego logowania.

## Założenia (Assumptions)

- Wystarczy darmowy Postman, bez konta i bez osobnego środowiska. Wszystkie zmienne są w kolekcji.
- W pliku kolekcji jest hasło `admin`, bo to publiczny przykład z wymagania 3.3. Innych tajemnic w nim nie ma.
