# Budowa kolekcji i skrypty (Contracts)

↑ [Specyfikacja modułu](../spec.md) · Żądania: [klient](klient.md), [bibliotekarz](bibliotekarz.md), [admin](admin.md)

## Format plików

- Postman Collection v2.1.0 (`https://schema.getpostman.com/json/collection/v2.1.0/collection.json`), kodowanie UTF-8, wcięcia 2 spacje.
- Uwierzytelnianie całej kolekcji: `bearer` z tokenem `{{accessToken}}`. Żądanie z dopiskiem „JWT: własny” niczego nie zmienia, „bez” ma `noauth`, a „admina” ma `bearer` z tokenem `{{adminToken}}`.
- Każde żądanie ma `protocolProfileBehavior.strictSSL` = `false`, bo lokalny certyfikat może być niezaufany.
- Treść żądania to `raw` z językiem `json`.
- Każdy login zakładany przez kolekcję kończy się na `{{$timestamp}}-{{$randomInt}}`, czyli na numerze sekundy i losowej liczbie. Dzięki temu kolekcję można uruchamiać wiele razy, nawet w tej samej sekundzie.

## Opis kolekcji

Po pierwszym zdaniu każda kolekcja ma ten sam tekst:

> **Jak zacząć:** uruchom web service, a potem wysyłaj żądania od góry do dołu. Możesz też uruchomić całą kolekcję naraz (przycisk Run).
>
> **JWT działa tylko 15 sekund.** Kolekcja odświeża go sama. Żeby zobaczyć, co się dzieje bez odświeżania, wpisz w zmiennych kolekcji (zakładka Variables) `autoRefresh` = `nie` i odczekaj 15 sekund.
>
> **Certyfikat:** adres `https://localhost:7443` ma certyfikat, który komputer wystawił sam sobie. Żądania z tej kolekcji to uwzględniają. Nie dotyczy to samoczynnego odświeżania, bo skrypty słuchają tylko ustawień całego Postmana. Dlatego wyłącz w nich „SSL certificate verification”. Wyłączaj to tylko na czas zabawy z tym projektem.

## Skrypt przed każdym żądaniem

Każda kolekcja ma ten sam skrypt `prerequest`:

```js
// Po co: odświeża JWT, gdy stracił ważność. Dzięki temu można klikać żądania bez patrzenia na zegarek.
// Gdzie i w jakim celu: Postman wykonuje ten skrypt przed każdym żądaniem z kolekcji.

// Ustawienie z JWT tylko dla tego jednego żądania. Mają je żądania, które w cudzej kolekcji wysyła admin.
const own = pm.request.auth?.parameters().get('token');
// Nazwa zmiennej, w której jest potrzebny JWT. Z napisu {{adminToken}} zostaje samo adminToken.
const variable = own ? own.slice(2, -2) : 'accessToken';
// JWT z ostatniego logowania albo odświeżenia.
const token = pm.collectionVariables.get(variable);
// Odświeżanie można wyłączyć, żeby zobaczyć, co się dzieje po 15 sekundach.
const enabled = pm.variables.get('autoRefresh') === 'tak';
// Pod adresy z /api/auth/ wchodzi się bez JWT.
const tokenNeeded = !pm.request.url.getPath().startsWith('/api/auth/');

// Odświeżamy tylko wtedy, gdy jest co odświeżać i jest po co.
if (token && enabled && tokenNeeded) {
    // Środkowa część JWT to napisy na bilecie, zapisane w formacie Base64Url.
    const claims = JSON.parse(Buffer.from(token.split('.')[1], 'base64').toString());

    // Napis exp mówi, do której sekundy bilet jest ważny. Gdy została mniej niż sekunda, prosimy o nowy.
    if (claims.exp * 1000 < Date.now() + 1000) {
        // Napis role mówi, pod czyj adres trzeba pójść. Refresh token jest w ciasteczku, a ciasteczka Postman dołącza sam.
        const request = { method: 'POST', url: pm.variables.replaceIn(`{{baseUrl}}/api/auth/${claims.role}/refresh`) };

        // Wysyłamy prośbę. Właściwe żądanie poczeka, aż skończymy.
        pm.sendRequest(request, (error, response) => {
            // Udało się, więc nowy bilet zastępuje stary.
            if (!error && response.code === 200) {
                // Właściwe żądanie dołączy już nowy bilet.
                pm.collectionVariables.set(variable, response.json().accessToken);
                // Zostawiamy ślad w konsoli Postmana (menu View, Show Postman Console).
                console.log('JWT stracił ważność, więc został odświeżony.');
                // To wszystko.
                return;
            }

            // Nie udało się połączyć albo serwer odmówił. Podpowiadamy, co zrobić.
            console.warn(error
                ? 'Nie da się odświeżyć JWT. Wyłącz w ustawieniach Postmana „SSL certificate verification” albo zaloguj się jeszcze raz.'
                : response.json().detail);
        });
    }
}
```

## Skrypty po odpowiedzi

Każde żądanie ma skrypt `test` z komentarzami, zbudowany zawsze tak samo:

1. `pm.test` z nazwą i oczekiwanym kodem odpowiedzi.
2. `if (pm.response.code === kod)`, a w środku dalsze testy i zapamiętywanie zmiennych. Dzięki temu przy odmowie widać jeden zrozumiały błąd, a nie kilka technicznych.

Szczególne przypadki:

- Po odświeżeniu JWT test porównuje nowy bilet ze starym, zanim go zapamięta.
- „Klient odświeża JWT i widzi nowy status” czyta napisy z JWT i pokazuje je w konsoli Postmana.
- Po zmianie hasła bibliotekarza skrypt zamienia miejscami zmienne `password` i `newPassword`.
- „Po wylogowaniu” czyści `accessToken`, żeby następne uruchomienie zaczęło się bez starego biletu.
