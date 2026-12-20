# Klasy i metody: Hosting

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu: wszystkie klasy, pola i metody tego modułu. Nazwy i sygnatury muszą zostać takie same, bo korzystają z nich inne moduły i testy.

## `ApiNames.cs`

`public static class ApiNames`

Zamienia nazwy z C# na nazwy używane w API, na przykład Role.Client na „client”. Nazwy w JWT, adresach, ciasteczkach i JSON-ie muszą być zapisane tak samo.

| Element | Po co |
|---|---|
| `public static string ToApiName(this Enum value)` | Podaje nazwę wartości pisaną od małej litery. |

## `LoginRateLimit.cs`

`public static class LoginRateLimit`

Ogranicza liczbę prób logowania. Automat zgadujący hasła szybko się zatrzyma. Program.cs woła `AddLoginRateLimit`, a adresy z hasłem w `AuthEndpoints` włączają limit po nazwie. Liczymy próby z jednego komputera, a nie na jedno konto. Dzięki temu złośliwy ktoś nie zablokuje konta innej osobie (OWASP ASVS 6.1.1 i 6.3.1).

| Element | Po co |
|---|---|
| `public const string PolicyName = "login"` | Nazwa limitu. Po niej rozpoznają go adresy API. |
| `public static void AddLoginRateLimit(this WebApplicationBuilder builder)` | Dokłada limit do aplikacji. |

## `ServerPipeline.cs`

`public static class ServerPipeline`

Trzy „przystanki”, przez które przechodzi każde żądanie: dziennik, nagłówki bezpieczeństwa i pliki strony. Program.cs ustawia je w odpowiedniej kolejności, zanim żądanie dotrze do adresów API.

| Element | Po co |
|---|---|
| `private const string ApiPath = "/api"` | Wszystkie adresy API zaczynają się tak samo. |
| `private const string ContentSecurityPolicy` | Zasady dla przeglądarki: skąd strona może brać skrypty, style i dane. Wszystko tylko z naszego serwera. Nawet gdyby ktoś przemycił na stronę cudzy skrypt, przeglądarka go nie uruchomi (OWASP ASVS 3.4.3). |
| `private static readonly Dictionary<string, string> AllowedFiles` | Rodzaje plików, które serwer oddaje. Innych nie wyda, nawet gdyby leżały w folderze strony (OWASP ASVS 13.4.7). |
| `public static void UseAuditLog(this WebApplication app)` | Zapisuje w dzienniku, kto co zmienił i komu odmówiono dostępu. |
| `public static void UseSecurityHeaders(this WebApplication app)` | Dołącza do każdej odpowiedzi nagłówki, które mówią przeglądarce, jak ma chronić użytkownika. |
| `public static void UseWebPage(this WebApplication app)` | Wydaje pliki strony z folderu wwwroot. |

## `ServerSetup.cs`

`public static class ServerSetup`

Ogólne ustawienia serwera: szyfrowanie, rozmiar żądań, JSON i wiadomości o błędach. Program.cs woła `AddServer` raz, przed zbudowaniem aplikacji.

| Element | Po co |
|---|---|
| `private const int MaxRequestBytes = 16 * 1024` | Największy rozmiar żądania: 16 kilobajtów. Login, hasło czy tytuł książki zajmują dużo mniej. |
| `private const int HstsDays = 365` | Ile dni przeglądarka ma pamiętać, że ta strona działa tylko przez https (rok). |
| `public static void AddServer(this WebApplicationBuilder builder)` | Dokłada do aplikacji ogólne ustawienia serwera. |
| `private static void Simplify(ProblemDetailsContext context)` | Zamienia opis błędu na taki, który zrozumie człowiek i z którego nic nie wyczyta włamywacz (OWASP A10). |
| `private static string Explain(int statusCode)` | Tłumaczy kod błędu na zwykłe zdanie. |
