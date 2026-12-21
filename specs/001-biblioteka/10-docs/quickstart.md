# Szybki start modułu 10: dokumentacja HTML (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

Kliknij dwa razy plik `docs/index.html` albo wpisz w głównym folderze projektu:

```powershell
Invoke-Item docs/index.html
```

Programu nie trzeba uruchamiać.

## Sprawdzenie ręczne

1. Wejdź na każdą stronę z treścią. Wróć raz strzałką z paska na górze, a raz odnośnikiem ze stopki.
2. Na stronie z wymaganiami kliknij odsyłacz „pkt 5.3”. Strona przewinie się do tego punktu i podświetli go na żółto.
3. Zwęź okno do szerokości telefonu. Nic nie wystaje w bok.
4. Na stronie z treścią naciśnij Ctrl+P. Na wydruku jest sama treść, bez paska, stopki i tła.
5. Zrób po kolei to, co mówi strona „Uruchamianie i wyłączanie”: uruchom serwer w CMD, otwórz stronę programu w przeglądarce i wyłącz serwer skrótem Ctrl + C.

## Przegląd lekcji

Lekcje i rysunki nie mają własnych testów (wymaganie [7.6](../../requirements.md#p7-6)), więc tę część sprawdza człowiek:

1. Przeczytaj lekcje po kolei tak, jakbyś nic nie wiedział o JWT. Każde nowe słowo ma być wyjaśnione przy pierwszym użyciu, a każdy krok ma mieć plik, klasę i metodę.
2. Znajdź w kodzie każdą klasę i metodę, o której mówi lekcja. Test sprawdza tylko, czy plik istnieje.
3. Porównaj każdy rysunek z tekstem lekcji: te same nazwy, ta sama kolejność kroków i te same kody odpowiedzi.
4. Odpowiedz na pytania z lekcji 8, zanim przeczytasz odpowiedzi. Gdy odpowiedź nie wynika z lekcji, popraw lekcję.
5. Kliknij kilka odnośników do kodu i do internetu. Plik z kodem otwiera się jako tekst.
6. Otwórz każdy rysunek w pełnym rozmiarze, a potem zwęź okno do szerokości telefonu.

## Testy

Czy strony zgadzają się ze spec-kit i z kodem:

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-class *DocsTests
```

Czy odnośniki działają, a strony mieszczą się na telefonie. Ten test wymaga przeglądarki Microsoft Edge:

```powershell
dotnet test --project tests/Biblioteka.E2E/Biblioteka.E2E.csproj --filter-class *OfflineDocsTests
```

Czy instrukcja wymienia wszystkie żądania z kolekcji:

```powershell
dotnet test --project tests/Biblioteka.Tests/Biblioteka.Tests.csproj --filter-method *ManualListsEveryRequest*
```
