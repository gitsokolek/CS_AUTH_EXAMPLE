---
name: sprawdz-projekt
description: Buduje projekt, uruchamia wszystkie testy i sprawdza zgodność ze spec-kit, a potem mówi, co poprawić. Użyj po każdej zmianie, przed commitem albo gdy użytkownik pyta, czy wszystko działa.
---

# Sprawdzenie projektu

Polecenia uruchamiaj w głównym folderze projektu. Jeśli program działa, poproś użytkownika, żeby go wyłączył, bo inaczej budowanie się nie uda.

## 1. Budowanie i testy

```powershell
dotnet build CS_AUTH_EXAMPLE.slnx
```

Ma być zero błędów i zero ostrzeżeń. Potem wszystkie testy:

```powershell
dotnet test --solution CS_AUTH_EXAMPLE.slnx
```

Gdy coś się nie uda, popraw to i uruchom tylko [tę jedną klasę](../../../specs/001-biblioteka/08-tests/quickstart.md). Nie wyłączaj reguł i nie osłabiaj testów.

## 2. Pakiety

```powershell
dotnet package list --project CS_AUTH_EXAMPLE.slnx --vulnerable --include-transitive
```

Żaden pakiet nie może mieć znanej luki. Nowe wersje wpisuj do `Directory.Packages.props` i do tabeli w `specs/001-biblioteka/plan.md`.

## 3. To, czego testy nie sprawdzą

- Komentarze mówią, po co coś jest, i zrozumie je zdolny uczeń szkoły podstawowej.
- Zmiana nie dodaje niczego, o co nikt nie prosił.
- W kodzie, dokumentach i kolekcjach nie ma prawdziwych haseł, kluczy ani tokenów.
- Każdy wyjątek od zasad bezpieczeństwa jest opisany w `specs/001-biblioteka/contracts/security.md`.

## 4. Strona i Postman, jeśli ich dotyczyła zmiana

- Uruchom program i przejdź pasującą zabawę z [szybkiego startu](../../../specs/001-biblioteka/quickstart.md).
- Kolekcje uruchom w Postmanie albo przez newman. Polecenie jest w [module 07](../../../specs/001-biblioteka/07-postman/quickstart.md). Newman wymaga Node.js i pobiera się z internetu, więc najpierw zapytaj użytkownika.
- Na końcu wyłącz tylko to, co włączyłeś.

## 5. Wynik

Napisz krótko: co sprawdzono, co nie działa i czego nie dało się sprawdzić. Nie pisz, że coś działa, jeśli tego nie uruchomiono.
