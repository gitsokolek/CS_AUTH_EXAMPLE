# Decyzje modułu 08: testy (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-801 Cały program w teście, a nie atrapy

- **Decyzja (Decision)**: testy rozmawiają z programem przez jego adresy, tak jak strona. Uruchamia go `WebApplicationFactory`.
- **Dlaczego (Rationale)**: błędy w logowaniu siedzą zwykle w połączeniach między częściami: w kolejności przystanków, w uprawnieniach adresu, w ciasteczku. Test jednej klasy z atrapami by ich nie zauważył.
- **Odrzucone (Alternatives considered)**: osobny test każdej klasy (więcej kodu, mniej pewności). Wyjątkiem jest to, czego z zewnątrz nie widać, na przykład liczba powtórzeń przy skrócie hasła.

## R-802 xUnit v3 i Microsoft.Testing.Platform

- **Decyzja**: xUnit v3, a silnik testów wybrany w `global.json`.
- **Dlaczego**: xUnit jest najpopularniejszy w świecie .NET, tworzy nowy obiekt klasy dla każdego testu i sam uruchamia testy równolegle. Microsoft.Testing.Platform to obecny silnik polecenia `dotnet test`.

## R-803 Zegar na niby

- **Decyzja**: program pyta o czas `TimeProvider`, a test wstawia `FakeTimeProvider`.
- **Dlaczego**: dzięki temu test przesuwa czas o 15 sekund albo o 30 minut w jednej chwili i sprawdza granicę co do sekundy.

## R-804 Spowolniona baza

- **Decyzja**: `SlowReads` dokłada przerwę po każdym odczycie z bazy.
- **Dlaczego**: błąd „dwie osoby naraz” ujawnia się tylko wtedy, gdy ktoś wciśnie się między sprawdzenie a zapis. Bez przerwy zdarza się to raz na wiele prób, więc test przechodziłby mimo błędu.

## R-805 Playwright i przeglądarka Edge

- **Decyzja**: Playwright steruje Edge, który już jest w Windowsie (`Channel` = `msedge`).
- **Dlaczego**: nie trzeba pobierać osobnej przeglądarki. Playwright sam czeka, aż element się pojawi, więc test nie musi zgadywać, ile to potrwa.
- **Odrzucone**: Selenium (trzeba samemu pisać czekanie), przeglądarki pobierane przez Playwright (setki megabajtów).

## R-806 Testy strony bez szyfrowania

- **Decyzja**: serwer w testach strony działa pod adresem `http://localhost` na wolnym porcie.
- **Dlaczego**: przeglądarki uznają `localhost` za bezpieczne miejsce i przyjmują tam ciasteczka `Secure` także bez HTTPS. Testy działają więc na komputerze, który nie ufa jeszcze lokalnemu certyfikatowi. Wymuszanie HTTPS sprawdza szybki test `ProductionWorksWithItsOwnFirstAdmin`.

## R-807 Zgodność ze spec-kit sprawdzają testy w C#

- **Decyzja**: porównywanie dokumentów z kodem jest w tym samym projekcie co szybkie testy.
- **Dlaczego**: uruchamia je to samo polecenie i to samo okno w Visual Studio, więc nikt o nich nie zapomni. Nie trzeba instalować niczego więcej.
- **Odrzucone**: osobny skrypt (łatwo zapomnieć o uruchomieniu), tworzenie dokumentów z kodu (wtedy to kod byłby święty, a nie spec-kit).

## R-808 Bez osobnych testów JavaScriptu

- **Decyzja**: skrypty strony sprawdzają tylko testy w przeglądarce.
- **Dlaczego**: najważniejsze jest to, co widzi człowiek. Osobne testy JavaScriptu wymagałyby Node.js, a konstytucja chce, żeby wystarczyło Visual Studio.

## R-809 Skąd wiadomo, że testy są dobre

- **Decyzja**: przy pisaniu testów psujemy kod celowo, w jednym miejscu naraz, i patrzymy, czy któryś test to zauważy.
- **Dlaczego**: procent pokrycia mówi tylko, że linijka się wykonała, a nie, że ktoś sprawdził jej wynik. Zepsucie kodu odpowiada na właściwe pytanie.
