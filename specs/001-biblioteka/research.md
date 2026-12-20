# Decyzje: cała aplikacja (Research)

↑ [Plan](plan.md) · [Specyfikacja](spec.md) · [Mapa dokumentów](../README.md)

Tu są decyzje dotyczące całości. Decyzje o szczegółach są w plikach `research.md` modułów.

<a id="r-1"></a>
## R-1 Platforma: .NET 11 i minimalne API

- **Decyzja (Decision)**: ASP.NET Core na .NET 11, adresy zapisane jako minimalne API.
- **Dlaczego (Rationale)**: użytkownik chce C# i Visual Studio Community. .NET 11 jest najnowszy i ma wbudowane rzeczy, które inaczej trzeba by pisać samemu: sprawdzanie danych, ograniczanie liczby prób, ochronę przed żądaniami z cudzych stron i stały format błędów. Minimalne API potrzebuje najmniej plików.
- **Odrzucone (Alternatives considered)**: kontrolery MVC (więcej klas, ten sam efekt), .NET 10 (nie ma wbudowanej ochrony `ICsrfProtection`).

<a id="r-2"></a>
## R-2 Baza: SQLite w pamięci

- **Decyzja**: SQLite w trybie pamięci, przez EF Core.
- **Dlaczego**: to prawdziwa baza SQL z transakcjami, która nie wymaga instalacji. Działa jak H2 w Spring Boot: powstaje przy starcie i znika na końcu.
- **Odrzucone**: dostawca „InMemory” z EF Core (to nie jest baza SQL, nie zna transakcji ani unikalności), SQL Server i PostgreSQL (trzeba je instalować). Szczegóły: [01-data](01-data/research.md).

<a id="r-3"></a>
## R-3 Strona: Alpine.js bez Node.js

- **Decyzja**: jeden plik HTML, jeden CSS i Alpine.js w wersji CSP. Pliki wydaje ten sam program co API.
- **Dlaczego**: wymaganie 2.3 prosi o coś najprostszego. Nie ma instalowania Node.js, budowania ani drugiego serwera. Strona i API mają ten sam adres, więc refresh token może być w ciasteczku `SameSite=Strict` i nie trzeba włączać CORS.
- **Odrzucone**: React, Vue i Angular (wymagają Node.js i budowania), Blazor (cięższy, a JWT byłby w nim słabiej widoczny), czysty JavaScript (dłuższy kod do pokazywania list). Szczegóły: [06-web-page](06-web-page/research.md).

<a id="r-4"></a>
## R-4 Czy JWT może żyć 15 sekund

- **Decyzja**: tak, JWT jest ważny 15 sekund.
- **Dlaczego**: wymaganie 4.3 dopuszcza minutę tylko wtedy, gdy krócej się nie da. Da się. Gotowy strażnik z .NET przymyka oko na 5 minut spóźnienia, dlatego czas sprawdza nasza własna, dokładna metoda. Szczegóły: [02-auth](02-auth/research.md).

<a id="r-5"></a>
## R-5 Pierwszy admin tylko w trybie Development

- **Decyzja**: konto admin/admin jest w pliku `appsettings.Development.json`. Na prawdziwym serwerze trzeba podać własne dane, bo inaczej program nie wystartuje.
- **Dlaczego**: wymaganie 3.3 chce przykładowego admina, a OWASP ASVS 6.3.2 zabrania domyślnych kont. Tak spełniamy jedno i drugie.

<a id="r-6"></a>
## R-6 SonarQube bez serwera

- **Decyzja**: reguły SonarQube dla C# działają jako pakiet `SonarAnalyzer.CSharp` przy każdym budowaniu, także w testach.
- **Dlaczego**: to te same reguły, których używa serwer, a nie trzeba go stawiać. Każde ostrzeżenie zatrzymuje budowanie.
- **Czego to nie obejmuje**: pakiet nie sprawdza JavaScriptu, HTML-a i CSS-a. Przy tworzeniu projektu sprawdziły je osobno ESLint z dodatkiem SonarJS, html-validate i stylelint. Nie należą do projektu, bo wymagają Node.js.

<a id="r-7"></a>
## R-7 Trzy rodzaje testów

- **Decyzja**: szybkie testy API w pamięci, testy strony w przeglądarce Edge oraz testy zgodności projektu ze spec-kit.
- **Dlaczego**: szybkie testy sprawdzają prawie wszystko w kilkanaście sekund. Przeglądarka jest potrzebna tylko do zachowania strony. Testy zgodności zastępują ręczne pilnowanie dokumentów. Szczegóły: [08-tests](08-tests/research.md).

<a id="r-8"></a>
## R-8 Spec-kit w Markdownie, a nie w HTML

- **Decyzja**: wszystkie dokumenty mają rozszerzenie `.md`.
- **Dlaczego**: wymaganie [8.5](../requirements.md#p8-5) pozwala na HTML, „chyba że pliki *.html coś popsują”. Popsułyby cztery rzeczy:
  1. Oficjalne skrypty spec-kit szukają plików o stałych nazwach `spec.md`, `plan.md`, `tasks.md`, `research.md`, `data-model.md` i `quickstart.md`. Bez nich przerywają pracę błędem.
  2. GitHub pokazuje Markdown jako gotową stronę, a z HTML-a pokazałby sam kod.
  3. SonarQube sprawdzałby dokumenty HTML tak jak kod strony.
  4. Znaczniki HTML zajmują więcej miejsca, więc skromne AI zmieściłoby mniej treści (wymaganie 8.2).
- **Czego to nie dotyczy**: stron z folderu `docs`. Nie są częścią spec-kit, tylko powstają z niego ([decyzja R-1001](10-docs/research.md)).

<a id="r-9"></a>
## R-9 Spec-kit w podfolderach

- **Decyzja**: główna specyfikacja `001-biblioteka` ma dziesięć podfolderów z modułami, a w każdym jest komplet dokumentów.
- **Dlaczego**: wymaganie 8.2 chce hierarchii i małych plików. Oficjalne skrypty przyjmują dowolny folder podany w zmiennej `SPECIFY_FEATURE_DIRECTORY` albo w pliku `.specify/feature.json`, więc działają i dla całości, i dla każdego modułu.
- **Odrzucone**: osobny folder `002-…`, `003-…` dla każdego modułu (płaska lista, w której nie widać, co jest ogólne, a co szczegółowe).

<a id="r-10"></a>
## R-10 Szablonów spec-kit nie kopiujemy

- **Decyzja**: w projekcie jest konstytucja i specyfikacje, a nie ma szablonów ani skryptów narzędzia spec-kit.
- **Dlaczego**: instaluje je samo narzędzie (`specify init`), a kopia szybko by się zestarzała. Dokumenty mają nagłówki zgodne z szablonami wersji 1.5.1, z nazwą angielską w nawiasie.

## Źródła

- [OWASP ASVS 5.0.0](https://github.com/OWASP/ASVS), [OWASP Top 10](https://owasp.org/Top10/), [OWASP API Security Top 10](https://owasp.org/API-Security/)
- [OWASP Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [Nowości w ASP.NET Core 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
- [spec-kit](https://github.com/github/spec-kit)
- [Alpine.js, wersja CSP](https://alpinejs.dev/advanced/csp)
- Standardy: [RFC 9068](https://www.rfc-editor.org/rfc/rfc9068) (JWT jako access token), [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) (format błędów), [RFC 9700](https://www.rfc-editor.org/rfc/rfc9700) (bezpieczeństwo OAuth, w tym rotacja refresh tokenów)
