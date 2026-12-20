# Decyzje modułu 06: strona (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-601 Alpine.js bez Node.js

- **Decyzja**: zwykły HTML i jeden plik biblioteki Alpine.js, leżący obok strony.
- **Dlaczego**: wymaganie 2.3 prosi o „framework najprostszy do implementacji”, Node.js „albo coś lepszego i prostszego”. Tutaj nie trzeba niczego instalować ani budować: zapisujesz plik i odświeżasz stronę.
- **Odrzucone**: React, Vue i Angular (potrzebują Node.js i budowania), Blazor (dużo więcej pojęć do zrozumienia i duże pobieranie), czysty JavaScript (kilkadziesiąt miejsc, w których trzeba ręcznie zmieniać napisy).

## R-602 Wersja CSP

- **Decyzja**: pakiet `@alpinejs/csp`, a nie zwykły `alpinejs`.
- **Dlaczego**: zwykła wersja zamienia tekst na kod, a do tego trzeba pozwolić w CSP na `unsafe-eval`. Wersja CSP sama rozumie proste wyrażenia, więc zasady zostają najostrzejsze.

## R-603 Biblioteka w projekcie, a nie z internetu

- **Decyzja**: plik leży w `wwwroot/lib`.
- **Dlaczego**: strona działa bez internetu, nikt nie podmieni pliku po drodze, a CSP może zabronić wszystkiego spoza naszego serwera.

## R-604 JWT tylko w pamięci

- **Decyzja**: prywatne pole klasy `Session`.
- **Dlaczego**: `localStorage` odczyta każdy skrypt i zostaje na dysku. Po ponownym otwarciu strony nowy JWT i tak przychodzi dzięki refresh tokenowi.

## R-605 Jedna strona dla trzech ról

- **Decyzja**: rola w końcówce adresu `?rola=`.
- **Dlaczego**: można otworzyć trzy karty obok siebie i być naraz adminem, bibliotekarzem i klientem (wymaganie 4.5). Części, których rola nie widzi, nie powstają wcale. To tylko wygoda, bo prawdziwej ochrony pilnuje serwer.

## R-606 Blokada przy odświeżaniu

- **Decyzja**: Web Locks, czyli „kolejka” wbudowana w przeglądarkę i wspólna dla wszystkich kart.
- **Dlaczego**: refresh token działa raz. Gdyby dwie karty wysłały ten sam, serwer uznałby to za kradzież i zakończył sesję.

## R-607 Odczyt JWT bez biblioteki

- **Decyzja**: `Uint8Array.fromBase64` i `JSON.parse`.
- **Dlaczego**: odczytanie biletu to dwie linijki, które warto pokazać. Widać wtedy, że JWT jest podpisany, ale nie zaszyfrowany. Strona nie sprawdza podpisu, bo robi to serwer.

## R-608 Potwierdzenie kasowania na przycisku

- **Decyzja**: drugie kliknięcie zamiast okienka „Czy na pewno?”.
- **Dlaczego**: mniej kodu i działa z klawiaturą. Chroni przed przypadkiem, a o to chodzi.
