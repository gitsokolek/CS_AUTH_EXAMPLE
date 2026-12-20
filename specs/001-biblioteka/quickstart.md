# Szybki start: cała aplikacja (Quickstart)

↑ [Specyfikacja](spec.md) · [Mapa dokumentów](../README.md)

## Uruchomienie

**W Visual Studio**: otwórz `CS_AUTH_EXAMPLE.slnx` i naciśnij F5. Przeglądarka sama otworzy stronę `https://localhost:7443`.

**W konsoli**, w głównym folderze projektu. Potem otwórz w przeglądarce `https://localhost:7443`:

```powershell
dotnet run --project src/Biblioteka.Api
```

Za pierwszym razem przeglądarka ostrzeże, że nie zna certyfikatu. Żeby mu zaufała, wpisz raz w konsoli poniższe polecenie i potwierdź w okienku Windows. Visual Studio samo o to zapyta.

```powershell
dotnet dev-certs https --trust
```

Pierwszy admin to login `admin` i hasło `admin`. Baza jest w pamięci, więc każde uruchomienie zaczyna od nowa.

## Zabawa 1: bilet na 15 sekund

1. Otwórz `https://localhost:7443/?rola=admin` i zaloguj się jako admin.
2. Po prawej stronie zobaczysz swój JWT w trzech kolorach, odliczanie i napisy z biletu.
3. Poczekaj 15 sekund. W dzienniku „Co się dzieje” pojawi się: „JWT stracił ważność.”, a zaraz potem „Refresh token wymieniony na nowy JWT i nowy refresh token.”.
4. Odznacz „Odświeżaj sam, gdy straci ważność”, poczekaj 15 sekund i dodaj bibliotekarza. W dzienniku zobaczysz odmowę 401, odświeżenie i drugą, udaną próbę.

## Zabawa 2: admin zmienia uprawnienia, a klient widzi efekt

1. W drugiej karcie otwórz `https://localhost:7443/?rola=klient` i załóż konto, na przykład `ola` z hasłem `zielony-parasol-7`.
2. Wypożycz trzy książki. Przy czwartej zobaczysz, że limit dla statusu bronze to 3.
3. Ułóż obie karty obok siebie. Na stronie admina kliknij „Odśwież teraz”, żeby zobaczyć nowe konto, i zmień mu status na gold.
4. Patrz na stronę klienta. Najpóźniej po 15 sekundach w lewym górnym rogu pojawi się „Status: gold”, a limit wzrośnie do 10. Nie trzeba się ponownie logować.

## Zabawa 3: bibliotekarz

1. Na stronie admina dodaj bibliotekarza, jeśli jeszcze go nie ma.
2. W trzeciej karcie otwórz `https://localhost:7443/?rola=bibliotekarz` i zaloguj się na jego konto.
3. Zobaczysz klientów i ich książki. Dodaj nową książkę. Klient zobaczy ją po najbliższym odświeżeniu.
4. Na stronie admina skasuj bibliotekarza. Jego strona najpóźniej po 15 sekundach poprosi o hasło, a serwer odmawia mu od razu.

Każda rola ma osobne ciasteczko, więc wszystkie trzy mogą być zalogowane naraz w jednej przeglądarce.

## Zabawa 4: Postman

Zaimportuj trzy pliki z folderu `postman` i uruchom kolekcję przyciskiem „Run”. Szczegóły: [07-postman](07-postman/quickstart.md).

## Dokumentacja w przeglądarce

Kliknij dwa razy plik `docs/index.html`. Są tam wymagania projektu, opis plików, instrukcja Postmana oraz strona o uruchamianiu i wyłączaniu serwera. Żeby je czytać, nie trzeba uruchamiać programu. Szczegóły: [10-docs](10-docs/quickstart.md).

## Testy

```powershell
dotnet test --solution CS_AUTH_EXAMPLE.slnx
```

Szybsze i dokładniejsze sposoby: [08-tests](08-tests/quickstart.md).

## Uruchomienie poza trybem Development

Na prawdziwym serwerze nie ma konta admin/admin. Bez własnych danych pierwszego admina program nie wystartuje. Podaje się je w zmiennych środowiskowych, a nie w pliku:

| Zmienna | Co wpisać |
|---|---|
| `FirstAdmin__Login` | login pierwszego admina |
| `FirstAdmin__Password` | jego hasło |
| `AllowedHosts` | nazwę serwera zamiast `localhost` |

Dwa znaki podkreślenia zastępują dwukropek w nazwie ustawienia. Wszystkie ustawienia: [05-hosting](05-hosting/contracts/configuration.md).
