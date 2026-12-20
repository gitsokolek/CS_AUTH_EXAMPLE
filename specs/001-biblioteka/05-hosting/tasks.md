# Zadania modułu 05: serwer (Tasks)

↑ [Plan modułu](plan.md) · [Zadania całości](../tasks.md)

## Część pierwsza: przed danymi i tokenami

- [x] T501 Dopisz do `Biblioteka.Api.csproj` trzy pakiety
- [x] T502 [P] Napisz `Properties/launchSettings.json` z jednym profilem
- [x] T503 [P] Napisz `appsettings.json` i `appsettings.Development.json` według [kontraktu ustawień](contracts/configuration.md)
- [x] T504 [P] Napisz `ApiNames`

## Część druga: serwer

- [x] T505 [P] Napisz `ServerSetup` z tekstami błędów z [kontraktu odpowiedzi](contracts/responses.md)
- [x] T506 [P] Napisz `ServerPipeline`: dziennik, nagłówki, pliki strony
- [x] T507 [P] Napisz `LoginRateLimit`
- [x] T508 Złóż wszystko w `Program.cs` w kolejności z [planu](plan.md#programcs-krok-po-kroku)
- [x] T509 Testy `ServerTests`: nagłówki, błędy, pliki, nazwa serwera, ustawienia
- [x] T510 Testy `LogTests`: co jest w dzienniku, a czego nie ma
- [x] T511 Testy `AccessTests`: każdy adres i każda rola

**Zależności**: T501–T504 → moduły 01 i 02 → T505–T507 → T508 → T509–T511.
