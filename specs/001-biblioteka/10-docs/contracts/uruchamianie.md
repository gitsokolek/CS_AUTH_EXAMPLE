# Treść strony „Uruchamianie i wyłączanie” (Contracts)

↑ [Specyfikacja modułu](../spec.md) · [Budowa stron](pages.md) · Dlaczego Ctrl + C: [decyzja R-1007](../research.md)

Pod kreską jest cała treść strony `docs/uruchamianie_i_wyłączanie.html`, słowo w słowo. Jak zamienić ją na HTML, mówi [tabela zamian](pages.md#zamiana-markdownu-na-html). Polecenie, adres i port są takie same jak w [ustawieniach uruchamiania](../../05-hosting/contracts/configuration.md#uruchamianie-propertieslaunchsettingsjson).

---

Serwer, czyli web service z tego projektu, wydaje stronę Biblioteki i odpowiada na żądania. Uruchamia się go ręcznie w oknie CMD, czyli w wierszu polecenia Windows.

## Uruchamianie

1. Otwórz w Eksploratorze plików główny folder projektu, czyli ten z plikiem `CS_AUTH_EXAMPLE.slnx`. Kliknij pasek adresu, wpisz `cmd` i naciśnij **Enter**. Okno CMD otworzy się od razu w tym folderze. Jeśli masz już otwarte okno CMD, przejdź w nim do tego folderu poleceniem `cd /d "ścieżka do folderu"`.
2. Wpisz `dotnet run --project src/Biblioteka.Api` i naciśnij **Enter**.
3. Poczekaj na napis `Now listening on: https://localhost:7443`. Od tej chwili serwer działa. Nie zamykaj tego okna, bo serwer wyłączy się razem z nim.

## Adres i port

Strona jest w przeglądarce pod adresem `https://localhost:7443`, czyli na porcie **7443**. Adres musi zaczynać się od `https`, bo zwykłe `http` nie działa.

Za pierwszym razem przeglądarka ostrzeże, że nie zna certyfikatu. Żeby mu zaufała, wpisz raz w drugim oknie CMD `dotnet dev-certs https --trust` i potwierdź w okienku Windows.

## Wyłączanie

Przejdź do okna CMD z serwerem i naciśnij **Ctrl + C**. Serwer wyłączy się od razu. Jeśli nie, naciśnij te klawisze jeszcze raz, bo za pierwszym razem mogły tylko skopiować tekst zaznaczony w oknie.

Skrót **Ctrl + Z** nie wyłącza serwera.
