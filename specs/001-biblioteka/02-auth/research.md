# Decyzje modułu 02: logowanie i tokeny (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-201 Dokładne 15 sekund

- **Decyzja**: własna metoda sprawdzania czasu (`LifetimeValidator`) zamiast gotowej.
- **Dlaczego**: gotowy strażnik dodaje 5 minut tolerancji (`ClockSkew`), więc bilet żyłby 5 minut i 15 sekund. Własna metoda bierze też godzinę z `TimeProvider`, dzięki czemu testy przesuwają zegar i nie czekają naprawdę.

## R-202 Klucz losowany przy starcie

- **Decyzja**: 32 losowe bajty przy każdym uruchomieniu, tylko w pamięci.
- **Dlaczego**: klucza, którego nie ma w żadnym pliku, nie da się przypadkiem wysłać do repozytorium. Baza i tak znika przy wyłączeniu, więc stare bilety nie są potrzebne.
- **Odrzucone**: klucz w `appsettings.json` (byłby w repozytorium), klucz asymetryczny RS256 (potrzebny dopiero, gdy bilety sprawdza inny program niż ten, który je wydaje).

## R-203 Jedna sesja, jeden wiersz

- **Decyzja**: wiersz sesji ma tylko skrót aktualnego refresh tokena. Numer sesji stoi na początku tokena.
- **Dlaczego**: gdy przyjdzie token z dobrym numerem sesji, ale ze starym skrótem, wiadomo, że został użyty drugi raz. Nie trzeba przechowywać historii zużytych tokenów.
- **Odrzucone**: tabela wszystkich wydanych tokenów (więcej danych i kodu, ten sam efekt).

## R-204 Refresh token w ciasteczku, JWT w pamięci strony

- **Decyzja**: refresh token podróżuje w ciasteczku `__Host-…` z `HttpOnly` i `SameSite=Strict`, a JWT w treści odpowiedzi.
- **Dlaczego**: nawet gdyby na stronie uruchomił się cudzy skrypt, nie wyniesie refresh tokena. Postman obsługuje ciasteczka sam, więc kolekcje też działają.
- **Odrzucone**: refresh token w treści i w `localStorage` (odczyta go każdy skrypt), oba tokeny w ciasteczkach (JWT byłby niewidoczny, a to demo ma go pokazywać).

## R-205 Natychmiastowe wylogowanie

- **Decyzja**: mała lista zakończonych sesji w pamięci (`EndedSessions`).
- **Dlaczego**: podpisanego biletu nie da się cofnąć. Bez listy JWT działałby jeszcze do 15 sekund po wylogowaniu, a OWASP ASVS 7.4.1 tego zabrania. Wpisy znikają same, więc lista nie rośnie.
- **Odrzucone**: sprawdzanie sesji w bazie przy każdym żądaniu (wtedy JWT straciłby sens, czyli możliwość sprawdzenia bez pytania bazy).

## R-206 Zmiana statusu czeka na nowy JWT

- **Decyzja**: zmiana statusu nie kończy sesji.
- **Dlaczego**: wymaganie 4.5 chce pokazać, jak nowe uprawnienia przychodzą z nowym JWT. Opóźnienie to najwyżej 15 sekund.

## R-207 Ochrona przed żądaniami z cudzych stron

- **Decyzja**: wbudowana w ASP.NET Core 11 usługa `ICsrfProtection`, użyta w filtrze przed odświeżaniem i wylogowaniem.
- **Dlaczego**: tylko te adresy działają na samym ciasteczku. Usługa patrzy na nagłówki `Sec-Fetch-Site` i `Origin`, których strona nie może podrobić. Programy takie jak Postman ich nie wysyłają i są wpuszczane.
- **Odrzucone**: osobny token CSRF w formularzach (więcej kodu na stronie i w Postmanie).

## R-208 PBKDF2, a nie Argon2

- **Decyzja**: gotowa klasa `PasswordHasher<Account>` z 220 000 powtórzeń PBKDF2-HMAC-SHA512.
- **Dlaczego**: jest wbudowana w .NET, a tę liczbę zaleca OWASP Password Storage Cheat Sheet (ASVS wymaga co najmniej 210 000). Domyślne ustawienie klasy to mniej, dlatego je podnosimy.
- **Odrzucone**: Argon2id (bardzo dobry, ale wymaga pakietu spoza .NET).

## R-209 Ocena hasła biblioteką zxcvbn

- **Decyzja**: hasło musi dostać ocenę co najmniej 2.
- **Dlaczego**: OWASP każe porównywać hasła z listą popularnych i zabrania wymagać „wielkiej litery i znaku specjalnego”. Biblioteka ma w środku 30 tysięcy popularnych haseł i rozpoznaje proste sztuczki, na przykład dopisanie cyfry.
- **Dlaczego tylko 32 pierwsze znaki**: ocena 128 dziwnych znaków trwała ponad 5 sekund, więc ktoś złośliwy mógłby tak zająć cały serwer. Dla 32 znaków trwa najwyżej około 0,3 sekundy, a zwykle kilka milisekund. Autorzy zxcvbn też radzą oceniać tylko początek bardzo długiego hasła.
- **Odrzucone**: pytanie serwisu Have I Been Pwned (wymaga internetu).

## R-210 Limit prób na adres IP, a nie na konto

- **Decyzja**: wbudowany w ASP.NET Core licznik „stałe okno” na minutę, osobny dla każdego adresu IP.
- **Dlaczego**: blokada konta pozwoliłaby każdemu zablokować cudze konto samymi pomyłkami. Na komputerze programisty limit jest wyższy, bo trzy kolekcje Postmana uruchomione po kolei to już 10 prób.

## R-211 Jeden refresh token na rolę

- **Decyzja**: nazwa ciasteczka kończy się nazwą roli.
- **Dlaczego**: dzięki temu w jednej przeglądarce, w trzech kartach, można być naraz adminem, bibliotekarzem i klientem, a o taką zabawę prosi wymaganie 4.5.
