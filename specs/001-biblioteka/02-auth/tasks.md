# Zadania modułu 02: logowanie i tokeny (Tasks)

↑ [Plan modułu](plan.md) · [Zadania całości](../tasks.md)

## Hasła

- [x] T201 [P] [US1] Napisz `PasswordService` ze skrótem „na niby” dla nieistniejących loginów
- [x] T202 [P] [US3] Napisz `StrongPasswordAttribute` według [zasad hasła](data-model.md#hasło)

## Tokeny

- [x] T203 [P] [US1] Napisz `TokenSettings` i dopisz sekcję `Tokens` do `appsettings.json`
- [x] T204 [P] [US1] Napisz `CurrentUser` z nazwami napisów i ich odczytywaniem
- [x] T205 [US1] Napisz `JwtIssuer` według [opisu JWT](data-model.md#jwt)
- [x] T206 [P] [US2] Napisz `EndedSessions`
- [x] T207 [US2] Napisz `SessionService`: start ze sprawdzeniem, czy hasło właśnie się nie zmieniło, odświeżanie, koniec jednej i wszystkich sesji
- [x] T208 [P] [US2] Napisz `RefreshCookie` i `SameOriginFilter`
- [x] T209 [US1] Napisz `TokensSetup`: rejestracja części, sprawdzanie JWT, zasada domyślna, `RequireRole`

## Adresy

- [x] T210 [P] [US1] Napisz rekordy z `AuthContracts.cs` z zasadami i wiadomościami z [kontraktu](contracts/api.md)
- [x] T211 [US1] [US2] [US3] Napisz `AuthEndpoints` (potrzebuje `AccountService` z T302)

## Testy

- [x] T212 [US1] `JwtTests` i `LoginTests`
- [x] T213 [US2] `RefreshTests`
- [x] T214 [US3] `RegistrationTests`, `PasswordTests` i `RateLimitTests`

**Zależności**: T201–T206 → T207 → T209 → T211 → T212–T214.
