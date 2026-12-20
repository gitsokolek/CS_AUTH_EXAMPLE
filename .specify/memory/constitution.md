# Konstytucja projektu „Biblioteka” (Constitution)

Najważniejsze zasady projektu. Gdy kod albo inny dokument mówi coś innego, rację ma konstytucja.
Mapa wszystkich dokumentów: [specs/README.md](../../specs/README.md).

## Główne zasady (Core Principles)

### I. Spec-kit to świętość (NIENARUSZALNE)

- Z samych plików spec-kit da się odtworzyć cały projekt od zera, ze wszystkimi wymaganiami.
- Nowe wymaganie trafia najpierw do spec-kit, potem do testów, a na końcu do kodu.
- Dokumenty i kod mówią to samo. Pilnują tego testy z folderu `tests/Biblioteka.Tests/Project`.
- Każdy fakt jest opisany w jednym miejscu. Inne dokumenty odsyłają do niego linkiem.
- Dokumenty są ułożone od ogółu do szczegółu. Jeden plik ma najwyżej 12 000 znaków, więc mieści się w kontekście nawet skromnego AI.

### II. Prostota

- To projekt do nauki. Robimy tylko to, o co prosi [lista wymagań](../../specs/requirements.md), i nic ponadto.
- Z dwóch rozwiązań, które spełniają wymagania i są bezpieczne, wybieramy prostsze.
- Najpierw używamy tego, co jest w platformie .NET i w przeglądarce. Nowy pakiet dodajemy tylko wtedy, gdy własny kod byłby dłuższy albo mniej bezpieczny.
- Nie wymagamy instalowania niczego poza Visual Studio: żadnej bazy, żadnego Node.js, żadnego Dockera.

### III. Bezpieczeństwo według OWASP (NIENARUSZALNE)

- Spełniamy OWASP ASVS 5.0 na poziomie 1 i prawie wszystko z poziomu 2. Każdy wyjątek jest opisany w [dokumencie o bezpieczeństwie](../../specs/001-biblioteka/contracts/security.md).
- O uprawnieniach decyduje serwer. Strona tylko ułatwia życie.
- Każdy adres API jest zamknięty, chyba że spec-kit mówi, kto może wejść.
- Hasła, klucze i tokeny nie trafiają do dziennika, do adresów URL ani do bazy. W bazie są tylko ich skróty.
- Błąd nigdy nie zdradza, jak program działa w środku.

### IV. Każda linijka wyjaśniona

Kod czyta zdolny uczeń szkoły podstawowej. Dlatego:

- Każda klasa, metoda i funkcja ma opis: „Po co: …” oraz „Gdzie i w jakim celu: …”. W C# są to komentarze XML, a w JavaScripcie JSDoc.
- Każda instrukcja, właściwość, reguła CSS i każdy element HTML ma własny komentarz: w linijce powyżej albo na końcu tej samej linijki.
- Komentarz mówi, po co coś jest. Nie powtarza słowami tego, co widać w kodzie.
- Komentarza nie potrzebują: same nawiasy, dalszy ciąg instrukcji zapisanej w kilku linijkach, linijki zamykające (`}`, `)`, `]`, także `} else {`, które wyjaśnia pierwszy komentarz w środku) oraz kolejne wiersze jednakowej listy danych.
- Trudne słowa tłumaczymy porównaniami ze [słowniczka](../../specs/glossary.md): JWT to bilet, refresh token to kwit na nowy bilet, skrót to odcisk palca.

### V. Testy do wszystkiego

- Każde wymaganie ma test. Które wymaganie ma który test, mówi [śledzenie wymagań](../../specs/traceability.md).
- Test ma wykrywać błąd: gdy zepsuje się zachowanie, które opisuje, musi się nie udać.
- Testy są szybkie i niezależne. Każdy ma własny program i własną bazę, a czas przesuwa zegarem na niby.

### VI. Czysty kod według SonarQube

- Reguły SonarQube działają przy każdym budowaniu. Każde ostrzeżenie to błąd, który zatrzymuje budowanie.
- Reguł nie wyłączamy. Gdy reguła zgłasza problem, poprawiamy kod.

### VII. Tokeny widać gołym okiem

- To demo JWT i refresh tokenów, więc ich życie ma być widoczne: odliczanie czasu, treść biletu, dziennik zdarzeń.
- Zmiana uprawnień działa dopiero z nowym JWT. Tego opóźnienia nie ukrywamy, bo właśnie je pokazujemy.

## Język i nazwy (Additional Constraints)

- Strona, wiadomości, komentarze i dokumenty są po polsku. Nazwy w kodzie i w API są po angielsku.
- W spec-kit polskie nagłówki mają w nawiasie standardową nazwę angielską, żeby rozpoznały je narzędzia.
- Wersje narzędzi i pakietów są w jednym miejscu: [plan projektu](../../specs/001-biblioteka/plan.md).

## Sposób pracy (Development Workflow)

1. Dopisz wymaganie do [listy wymagań](../../specs/requirements.md) i do [śledzenia wymagań](../../specs/traceability.md).
2. Popraw dokumenty modułu, którego dotyczy: specyfikację, plan, model danych, kontrakty i zadania.
3. Napisz test i sprawdź, że się nie udaje.
4. Napisz kod z komentarzami.
5. Uruchom wszystkie testy. Gotowe jest dopiero to, co przechodzi bez jednego ostrzeżenia.

Pomagają w tym skille `nowe-wymaganie` i `sprawdz-projekt` ([moduł 09](../../specs/001-biblioteka/09-skills/spec.md)).

## Zarządzanie konstytucją (Governance)

- Konstytucja stoi ponad wszystkimi innymi dokumentami.
- Zmienia ją tylko właściciel projektu. Zmiana wymaga nowej wersji i poprawienia dokumentów, których dotyczy.
- Wersje: pierwsza liczba rośnie, gdy zasada znika albo zmienia sens, druga, gdy zasada dochodzi, a trzecia przy poprawkach językowych.
- Odstępstwo od zasady opisuje się w planie modułu, w części „Odstępstwa” (Complexity Tracking).

**Wersja (Version)**: 1.0.0 | **Przyjęta (Ratified)**: 2026-12-19 | **Ostatnia zmiana (Last Amended)**: 2026-12-19
