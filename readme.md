# Biblioteka: demo JWT i refresh tokenów

Mały web service w C# ze stroną w przeglądarce. Pokazuje, jak działa logowanie, uprawnienia i odświeżanie JWT, który żyje tylko 15 sekund. Przykładem jest prosta biblioteka: klienci wypożyczają książki, bibliotekarz je dodaje, a admin zarządza kontami.

To projekt do nauki. Każda linijka kodu ma komentarz prostym językiem.

## Czego potrzebujesz

- Visual Studio Community 2026 z pakietem „Opracowywanie zawartości dla platformy ASP.NET i sieci Web” i .NET 11
- przeglądarki Microsoft Edge, jeśli chcesz uruchomić testy strony

Bazy danych ani Node.js nie trzeba instalować.

## Uruchomienie

Otwórz `CS_AUTH_EXAMPLE.slnx` w Visual Studio i naciśnij F5. Możesz też użyć konsoli, a potem otworzyć `https://localhost:7443`:

```powershell
dotnet run --project src/Biblioteka.Api
```

Gdy przeglądarka ostrzega przed certyfikatem, zaufaj mu raz:

```powershell
dotnet dev-certs https --trust
```

| Rola | Adres | Konto |
|---|---|---|
| klient | `https://localhost:7443/?rola=klient` | załóż sam |
| bibliotekarz | `https://localhost:7443/?rola=bibliotekarz` | dodaje admin |
| admin | `https://localhost:7443/?rola=admin` | `admin`, hasło `admin` |

Baza jest w pamięci, więc po wyłączeniu programu wszystko zaczyna się od nowa.

## Czym się pobawić

1. Zaloguj się i patrz, jak JWT traci ważność po 15 sekundach, a strona sama wymienia go na nowy.
2. Otwórz obok siebie stronę klienta i admina. Zmień klientowi status na gold. Po chwili klient zobaczy nowy status i większy limit książek, bez ponownego logowania.
3. Wyłącz automatyczne odświeżanie i zobacz, co robi serwer z przeterminowanym JWT.

Wszystkie zabawy krok po kroku: [szybki start](specs/001-biblioteka/quickstart.md).

## Postman

Zaimportuj trzy pliki z folderu `postman`: dla klienta, bibliotekarza i admina. Każdą kolekcję można uruchomić w całości przyciskiem „Run”. Więcej: [kolekcje Postmana](specs/001-biblioteka/07-postman/quickstart.md).

## Testy

```powershell
dotnet test --solution CS_AUTH_EXAMPLE.slnx
```

Więcej: [testy](specs/001-biblioteka/08-tests/quickstart.md).

## Dokumentacja

W folderze `docs` jest plik [index.html](docs/index.html) z wyjaśnieniami: wymagania projektu, opis plików, instrukcja kolekcji Postmana, uruchamianie i wyłączanie serwera oraz osiem lekcji o tokenach JWT i refresh tokenach, z rysunkami i odnośnikami do kodu. Kliknij go dwa razy na dysku, a otworzy się w przeglądarce. Programu nie trzeba do tego uruchamiać.

Projekt jest też opisany w standardzie spec-kit, tak dokładnie, że z samych dokumentów da się go odtworzyć od zera.

- [Mapa dokumentów](specs/README.md): od niej zacznij
- [Wymagania](specs/requirements.md) i [gdzie każde z nich jest spełnione](specs/traceability.md)
- [Słowniczek](specs/glossary.md): JWT, refresh token, skrót hasła i inne trudne słowa
- [Bezpieczeństwo według OWASP](specs/001-biblioteka/contracts/security.md)
- [Instrukcja dla Claude](CLAUDE.md)
