# Szybki start modułu 06: strona (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

## Sprawdzenie ręczne

Przejdź zabawy od 1 do 3 z [szybkiego startu całości](../quickstart.md#zabawa-1-bilet-na-15-sekund), a potem sprawdź jeszcze:

1. Zamknij kartę i otwórz ją ponownie. Nadal jesteś zalogowany, choć JWT nigdzie nie był zapisany.
2. Otwórz tę samą rolę w dwóch kartach i poczekaj minutę. Żadna nie traci sesji.
3. Dodaj książkę o tytule `<b>test</b>`. Na liście zobaczysz dokładnie taki tekst, a nie pogrubienie.
4. Przejdź całą stronę klawiszem Tab. Zawsze widać, gdzie jesteś.

Zmieniasz HTML, CSS albo JavaScript? Wystarczy odświeżyć stronę, bez budowania.

## Testy tego modułu

Potrzebują przeglądarki Microsoft Edge i trwają około minuty.

```powershell
dotnet test --project tests/Biblioteka.E2E/Biblioteka.E2E.csproj
```
