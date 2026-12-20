# Biblioteka: demo JWT i refresh tokenów

Mały web service w C# (.NET 11) ze stroną w przeglądarce. Uczy, jak działa logowanie, JWT ważny 15 sekund i refresh token. To projekt do nauki, więc ma być prosty.

## Zasady

- **Spec-kit jest święty.** Z samych dokumentów da się odtworzyć projekt. Najpierw zmieniaj dokumenty, potem test, a na końcu kod. Nad wszystkim stoi [konstytucja](.specify/memory/constitution.md).
- **Każde wymaganie trafia w dwa miejsca:** na [stronę z wymaganiami](docs/tokeny_jwt_-wymagania_projektu.html) i do spec-kit. Gdy dotyczy też innej strony z folderu `docs`, to także na nią.
- **Czytaj tylko to, czego potrzebujesz.** Zacznij od [mapy dokumentów](specs/README.md) i otwórz jeden moduł.
- **Każda linijka kodu ma komentarz** po polsku, zrozumiały dla zdolnego ucznia szkoły podstawowej. Klasy i metody mają opis „Po co: …” oraz „Gdzie i w jakim celu: …”. Nazwy w kodzie są po angielsku.
- **Zero ostrzeżeń.** Reguł SonarQube, testów i zabezpieczeń nie wyłączamy, tylko poprawiamy kod.
- Z użytkownikiem rozmawiaj po polsku. Commit i push rób tylko na jego prośbę.

## Skille

- `nowe-wymaganie`: gdy coś ma działać inaczej albo ma dojść coś nowego.
- `sprawdz-projekt`: po każdej zmianie i przed commitem.

## Polecenia

```powershell
dotnet run --project src/Biblioteka.Api
```

```powershell
dotnet test --solution CS_AUTH_EXAMPLE.slnx
```

Strona jest pod adresem `https://localhost:7443`, a pierwszy admin to `admin` z hasłem `admin`. Więcej poleceń do testów: [08-tests](specs/001-biblioteka/08-tests/quickstart.md).

## Który folder, który moduł

| Kod | Dokumenty w `specs/001-biblioteka` |
|---|---|
| `src/Biblioteka.Api/Data` | `01-data` |
| `src/Biblioteka.Api/Auth` | `02-auth` |
| `src/Biblioteka.Api/Accounts` | `03-accounts` |
| `src/Biblioteka.Api/Books` | `04-books` |
| `src/Biblioteka.Api/Hosting`, `Program.cs`, ustawienia | `05-hosting` |
| `src/Biblioteka.Api/wwwroot` | `06-web-page` |
| `postman` | `07-postman` |
| `tests` | `08-tests` |
| `.claude`, `CLAUDE.md` | `09-skills` |
| `docs` | `10-docs` |
