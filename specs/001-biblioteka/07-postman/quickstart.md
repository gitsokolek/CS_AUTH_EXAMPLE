# Szybki start modułu 07: kolekcje Postmana (Quickstart)

↑ [Specyfikacja modułu](spec.md) · [Uruchomienie całości](../quickstart.md)

Dłuższa instrukcja, do czytania w przeglądarce, jest w pliku [docs/kolekcje_postman.html](../../../docs/kolekcje_postman.html).

## Pierwszy raz

1. Uruchom program.
2. W Postmanie kliknij „Import” i wskaż trzy pliki z folderu `postman`.
3. Wejdź w ustawienia Postmana i wyłącz „SSL certificate verification”. Bez tego nie zadziała tylko samoczynne odświeżanie JWT. Po zabawie włącz tę opcję z powrotem.
4. Wybierz kolekcję i kliknij „Run”. Wszystkie testy powinny być zielone.

## Zabawa z tokenami

1. Wyślij po kolei żądania z folderu „1. Konto i tokeny” w kolekcji klienta.
2. W zakładce „Variables” kolekcji ustaw `autoRefresh` na `nie`.
3. Poczekaj 15 sekund i wyślij „Lista książek”. Dostaniesz 401: JWT stracił ważność.
4. Wyślij „Odśwież JWT”, a potem znowu „Lista książek”. Teraz działa, bez podawania hasła.
5. Ustaw `autoRefresh` z powrotem na `tak`.

## Sprawdzenie bez okna Postmana

Newman to wersja Postmana do konsoli. Wymaga Node.js, więc projekt go nie używa, ale można nim sprawdzić kolekcje:

```powershell
npx newman run "postman/Klient.postman_collection.json" --insecure
```
