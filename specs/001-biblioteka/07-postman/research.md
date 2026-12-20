# Decyzje modułu 07: kolekcje Postmana (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-701 Trzy kolekcje, a nie jedna

- **Decyzja**: osobny plik dla każdej roli.
- **Dlaczego**: wymaganie 6.4 mówi o kolekcjach i o trzech adresach logowania. Każda kolekcja opowiada historię jednej osoby i ma własny JWT.

## R-702 Zmienne w kolekcji, bez środowiska

- **Decyzja**: wszystkie zmienne są w pliku kolekcji.
- **Dlaczego**: wystarczy zaimportować jeden plik. Środowisko to dodatkowy plik, o którego wybraniu łatwo zapomnieć.

## R-703 Odświeżanie w skrypcie przed żądaniem

- **Decyzja**: skrypt całej kolekcji sprawdza `exp` i w razie potrzeby odświeża JWT.
- **Dlaczego**: przy 15 sekundach ręczne odświeżanie przed każdym kliknięciem byłoby męczące. Ręczne żądanie „Odśwież JWT” też jest, bo o to chodzi w demo.
- **Który JWT**: ten, którego używa wysyłane żądanie. Skrypt czyta nazwę zmiennej z ustawień żądania, a rolę z samego JWT. Gdyby odświeżał tylko `accessToken`, to po 15 sekundach przestałyby działać żądania admina w kolekcjach klienta i bibliotekarza.

## R-704 Niezaufany certyfikat

- **Decyzja**: `strictSSL` = `false` przy każdym żądaniu.
- **Dlaczego**: dzięki temu kolekcje działają od razu. Dotyczy to tylko adresu `localhost`, do którego nikt z zewnątrz się nie wepnie.
- **Ograniczenie**: skryptów to ustawienie nie obejmuje, bo `pm.sendRequest` patrzy na ustawienia całego Postmana. Najlepiej raz zaufać certyfikatowi. Postman ma jednak własną listę zaufanych wystawców, więc może wtedy nadal protestować. Wtedy na czas zabawy trzeba wyłączyć „SSL certificate verification”.

## R-705 Loginy z numerem

- **Decyzja**: login kończy się na `{{$timestamp}}-{{$randomInt}}`, czyli na liczbę sekund od 1970 roku i losową liczbę do 1000.
- **Dlaczego**: kolekcję można uruchamiać wiele razy bez błędu „Ten login jest już zajęty”. Same sekundy nie wystarczą, bo Postman potrafi zacząć następną rundę, zanim sekunda minie. Każda kolekcja ma inne początki loginów, więc nie przeszkadzają sobie, gdy działają jednocześnie.
