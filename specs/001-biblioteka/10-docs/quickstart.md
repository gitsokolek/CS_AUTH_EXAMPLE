# Szybki start modułu 10: dokumentacja HTML (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

Kliknij dwa razy plik `docs/index.html` albo wpisz w głównym folderze projektu:

```powershell
Invoke-Item docs/index.html
```

Programu nie trzeba uruchamiać.

## Sprawdzenie ręczne

1. Wejdź na każdą z czterech stron. Wróć raz strzałką z paska na górze, a raz odnośnikiem ze stopki.
2. Na stronie z wymaganiami kliknij odsyłacz „pkt 5.3”. Strona przewinie się do tego punktu i podświetli go na żółto.
3. Zwęź okno do szerokości telefonu. Nic nie wystaje w bok.
4. Na stronie z treścią naciśnij Ctrl+P. Na wydruku jest sama treść, bez paska, stopki i tła.
5. Zrób po kolei to, co mówi strona „Uruchamianie i wyłączanie”: uruchom serwer w CMD, otwórz stronę programu w przeglądarce i wyłącz serwer skrótem Ctrl + C.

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
