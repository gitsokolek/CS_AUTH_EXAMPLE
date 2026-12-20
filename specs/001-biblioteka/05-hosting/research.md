# Decyzje modułu 05: serwer (Research)

↑ [Plan modułu](plan.md) · [Decyzje całości](../research.md)

## R-501 Tylko https, bez przekierowania z http

- **Decyzja**: jeden adres `https://localhost:7443`. Pod `http` nic nie słucha.
- **Dlaczego**: OWASP ASVS 12.2.1 każe szyfrować wszystko. Przekierowanie z `http` oznaczałoby, że pierwsze żądanie, na przykład z hasłem, może polecieć otwartym tekstem.

## R-502 Błędy w jednym standardowym formacie

- **Decyzja**: wbudowany `ProblemDetails` z polskim polem `detail`.
- **Dlaczego**: to standard internetowy (RFC 9457), więc rozumieją go gotowe narzędzia. Strona i Postman czytają każdy błąd tak samo.

## R-503 Ukrywanie wiadomości o zepsutym JSON

- **Decyzja**: `Simplify` podmienia wiadomości przy polach zaczynających się od `$`.
- **Dlaczego**: oryginalne podają nazwy typów .NET, na przykład `System.String`. Włamywacz dowiedziałby się, w czym napisano program.

## R-504 `ThrowOnBadRequest` wyłączone

- **Decyzja**: ustawiamy to jawnie na `false`.
- **Dlaczego**: w trybie Development platforma domyślnie zamienia zepsute dane w wyjątek. Program zachowywałby się inaczej niż na prawdziwym serwerze.

## R-505 Własny wpis w dzienniku zamiast gotowego

- **Decyzja**: krótki przystanek `UseAuditLog`.
- **Dlaczego**: potrzebujemy jednego wiersza z numerem konta i tylko przy zmianach i odmowach. Gotowe `UseHttpLogging` zapisuje dużo więcej, w tym nagłówki, w których są tokeny.

## R-506 Tylko cztery rodzaje plików

- **Decyzja**: własna lista rozszerzeń zamiast domyślnej, która ma ich kilkaset.
- **Dlaczego**: OWASP ASVS 13.4.7. Gdyby ktoś przypadkiem wrzucił do folderu strony kopię zapasową albo dokument, serwer ich nie wyda.

## R-507 Limit prób za uwierzytelnianiem

- **Decyzja**: `UseRateLimiter` stoi po `UseAuthentication`, ale przed `UseAuthorization`.
- **Dlaczego**: limit włączają pojedyncze adresy, więc routing musi już znać adres. Przed autoryzacją, bo próby niezalogowanych też mają się liczyć.

## R-508 Bez serwera pośredniczącego

- **Decyzja**: program nie czyta nagłówków `X-Forwarded-For`.
- **Dlaczego**: na jednym komputerze nikt ich uczciwie nie wysyła, więc każdy mógłby nimi oszukać limit prób.
