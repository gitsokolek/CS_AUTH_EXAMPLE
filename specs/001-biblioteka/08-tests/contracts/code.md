# Narzędzia testów

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu: wszystkie klasy, pola i metody tego modułu. Nazwy i sygnatury muszą zostać takie same, bo korzystają z nich inne moduły i testy.

## `ApiTest.cs`

`public abstract class ApiTest : IAsyncDisposable`

Wspólny początek i koniec testów, które potrzebują działającego web service. Dziedziczą po niej klasy z testami. Biblioteka xUnit tworzy nowy obiekt klasy dla każdego testu, więc każdy test zaczyna z nowym programem i nową bazą, a na końcu wszystko po sobie sprząta.

| Element | Po co |
|---|---|
| `protected TestApp App { get; } = new()` | Program uruchomiony specjalnie dla tego jednego testu. |
| `public async ValueTask DisposeAsync()` | Wyłącza program po teście. |

## `ApiUser.cs`

`public sealed class ApiUser(HttpClient http, Role role)`

Udaje człowieka z przeglądarką. Pamięta JWT i ciasteczko z refresh tokenem i dołącza je do żądań. Testy rozmawiają przez tę klasę z web service. Ciasteczka obsługujemy ręcznie, bo wtedy test może „ukraść” refresh token i sprawdzić, co się stanie.

| Element | Po co |
|---|---|
| `public string AccessToken { get; set; }` | Aktualny JWT. Pusty tekst oznacza, że go nie ma. |
| `public string RefreshToken { get; set; }` | Treść ciasteczka z refresh tokenem. Pusty tekst oznacza, że go nie ma. |
| `public string AuthPath { get; } = $"/api/auth/{role.ToApiName()}"` | Początek adresu dla tej roli, na przykład /api/auth/client. |
| `public Task<HttpStatusCode> LogInAsync(string login, string password)` | Loguje się i zapamiętuje tokeny. |
| `public Task<HttpStatusCode> RefreshAsync()` | Wymienia refresh token na nowy JWT i zapamiętuje nowe tokeny. |
| `public async Task<HttpStatusCode> TryAsync(HttpMethod method, string path, object? body = null)` | Wysyła żądanie i podaje sam kod odpowiedzi. |
| `public async Task<JsonElement> ReadAsync(HttpMethod method, string path, object? body = null)` | Wysyła żądanie i odczytuje odpowiedź w formacie JSON. |
| `public async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body = null, params (string Name, string Value)[] headers)` | Wysyła żądanie razem z JWT i ciasteczkiem, tak jak zrobiłaby to nasza strona. |
| `private async Task<HttpStatusCode> AskForTokensAsync(string action, object? body = null)` | Prosi o tokeny i zapamiętuje je, gdy serwer się zgodzi. |

## `MemoryLog.cs`

`public sealed class MemoryLog : ILoggerProvider, ILogger`

Dziennik, który zamiast do konsoli pisze do pamięci, żeby test mógł go przeczytać. `TestApp` wkłada go do programu, a testy dziennika sprawdzają, co w nim jest.

| Element | Po co |
|---|---|
| `private readonly ConcurrentQueue<string> lines = new()` | Zapisane zdarzenia. |
| `public string Text => string.Join('\n', lines)` | Cały dziennik jako jeden tekst. |
| `public ILogger CreateLogger(string categoryName)` | Zwraca dziennik dla wybranej części programu. |
| `public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)` | Zapisuje jedno zdarzenie. |
| `public bool IsEnabled(LogLevel logLevel)` | Mówi, czy zapisywać zdarzenia o tej ważności. |
| `public IDisposable? BeginScope<TState>(TState state) where TState : notnull` | Dopisuje do zdarzeń wspólny opis. Nam nie jest potrzebny. |
| `public void Dispose()` | Sprząta po dzienniku. Nie ma czego sprzątać. |

## `ProjectFiles.cs`

`public static class ProjectFiles`

Czyta pliki projektu: kod, dokumenty i kolekcje Postmana. Testy z folderu Project porównują dzięki niej kod ze spec-kit. Ścieżki liczymy od głównego folderu i piszemy z ukośnikami, na przykład „src/Biblioteka.Api/Program.cs”.

| Element | Po co |
|---|---|
| `private static readonly string[] Generated` | Foldery, które tworzą programy, a nie ludzie. Nie zaglądamy do nich. |
| `private static readonly string Root` | Główny folder projektu na dysku. |
| `public static IReadOnlyList<string> All { get; }` | Wszystkie pliki projektu. |
| `public static IReadOnlyList<string> Documents { get; }` | Wszystkie dokumenty napisane dla tego projektu. Licencja cudzej biblioteki do nich nie należy. |
| `public static string SpecKit { get; } = string.Join('\n', Documents.Where(path` | Treść całego spec-kit jako jeden tekst. |
| `public static string Read(string path)` | Czyta cały plik. |
| `public static string Resolve(string document, string link)` | Szuka pliku, na który wskazuje odnośnik w dokumencie. |
| `public static IEnumerable<string> Find(string text, string pattern)` | Wyciąga z tekstu wszystkie kawałki pasujące do wzoru. |
| `public static void ExpectNone(IEnumerable<string> problems)` | Kończy test błędem, jeśli znalazły się jakieś problemy, i wypisuje je wszystkie naraz. |
| `private static string FindRoot()` | Znajduje główny folder projektu. |
| `private static IEnumerable<string> Walk(string folder)` | Wypisuje pliki z folderu i ze wszystkich jego podfolderów. |

## `SlowReads.cs`

`public sealed class SlowReads : DbCommandInterceptor`

Na życzenie spowalnia odczytywanie danych z bazy. W testach, w których wiele osób robi coś w tej samej chwili. Program najpierw sprawdza, czy coś wolno, a potem to zapisuje. Między jednym a drugim ktoś inny mógłby się wcisnąć. Zwykle trwa to ułamek milisekundy, więc błąd ujawniłby się raz na wiele prób. Z przerwą po każdym odczycie ujawni się za każdym razem.

| Element | Po co |
|---|---|
| `public TimeSpan Delay { get; set; }` | Przerwa po każdym odczycie. Na początku jest zerowa, więc baza działa normalnie. |
| `public override async ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken cancellationToken = default)` | Robi przerwę po odczytaniu danych. |

## `TestApp.cs`

`public sealed class TestApp : WebApplicationFactory<Program>`

Uruchamia prawdziwy web service wewnątrz testu, bez sieci i bez otwierania portów. Każdy test dostaje z klasy `ApiTest` własny egzemplarz z własną, świeżą bazą. Dzięki temu testy nie przeszkadzają sobie nawzajem. Testujemy prawdziwy kod, a podmieniamy tylko zegar i kilka liczb.

| Element | Po co |
|---|---|
| `public const string Password = "zielony-parasol-7"` | Hasło używane w testach. Jest dość trudne, żeby serwer je przyjął. |
| `public static readonly DateTimeOffset Start` | Początek testowego czasu. Stała data sprawia, że testy zawsze przebiegają tak samo. |
| `public FakeTimeProvider Clock { get; } = new(Start)` | Zegar programu. Test może go przesunąć o 15 sekund, zamiast naprawdę czekać. |
| `public MemoryLog Log { get; } = new()` | Dziennik programu. Test może sprawdzić, co w nim jest. |
| `public SlowReads Reads { get; } = new()` | Spowalniacz bazy danych. Przydaje się, gdy wiele osób robi coś w tej samej chwili. |
| `public Dictionary<string, string> Settings { get; } = new()` | Ustawienia, które w tym teście zastępują te z plików appsettings. |
| `public ApiUser CreateVisitor(Role role)` | Tworzy użytkownika, który jeszcze się nie zalogował. |
| `public async Task<ApiUser> LogInAsync(Role role, string? login = null)` | Tworzy użytkownika z kontem i od razu go loguje. |
| `public async Task CreateAccountAsync(Role role, string login)` | Zakłada konto, ale nikogo nie loguje. |
| `public async Task<int> FindAccountIdAsync(string login)` | Podaje numer konta o podanym loginie. |
| `protected override void ConfigureWebHost(IWebHostBuilder builder)` | Zmienia ustawienia programu na wygodne w testach. |

## `EdgeBrowser.cs`

`public sealed class EdgeBrowser : IAsyncLifetime`

Uruchamia przeglądarkę Microsoft Edge, niewidoczną na ekranie. XUnit tworzy jeden egzemplarz na początku i podaje go wszystkim klasom z testami. Edge jest na każdym nowym Windowsie, więc nie trzeba pobierać osobnej przeglądarki.

| Element | Po co |
|---|---|
| `private IPlaywright playwright = null!` | Program, który steruje przeglądarką. |
| `private IBrowser browser = null!` | Uruchomiona przeglądarka. |
| `public async ValueTask InitializeAsync()` | Włącza przeglądarkę. |
| `public Task<IBrowserContext> OpenWindowAsync(Uri address)` | Otwiera nowe, puste okno z własnymi ciasteczkami. |
| `public async ValueTask DisposeAsync()` | Wyłącza przeglądarkę. |

## `PageTest.cs`

`public abstract class PageTest(EdgeBrowser browser) : IAsyncLifetime`

Wspólny początek i koniec testów strony oraz czynności, które powtarzają się w wielu testach. Dziedziczą po niej klasy z testami. Każdy test dostaje nowy serwer, nową bazę i nowe okno przeglądarki.

| Element | Po co |
|---|---|
| `protected const string Password = "zielony-parasol-7"` | Hasło używane w testach. Jest dość trudne, żeby serwer je przyjął. |
| `private const int PatienceMs = 15_000` | Ile milisekund najdłużej czekamy, aż strona pokaże to, czego szukamy. |
| `private readonly Website website = new()` | Serwer uruchomiony dla tego jednego testu. |
| `private readonly List<string> problems = []` | Problemy, które zgłosiła przeglądarka, na przykład błąd w skrypcie. |
| `private IBrowserContext window = null!` | Okno przeglądarki. |
| `protected Uri Address { get; private set; } = null!` | Adres strony. |
| `public async ValueTask InitializeAsync()` | Włącza serwer i otwiera okno. |
| `public async ValueTask DisposeAsync()` | Sprząta po teście i sprawdza, czy przeglądarka nie zgłosiła problemów. |
| `protected async Task<IPage> OpenAsync(string role)` | Otwiera stronę wybranej roli w nowej karcie. |
| `protected async Task<IPage> OpenAsNewClientAsync(string login)` | Otwiera stronę klienta i zakłada mu konto, a strona sama go loguje. |
| `protected async Task<IPage> OpenAsAdminAsync()` | Otwiera stronę admina i loguje pierwszego admina. |
| `protected static async Task SubmitAsync(IPage page, string button, params (string Name, string Value)[] fields)` | Wypełnia formularz i wysyła go. |
| `protected static ILocator RowOf(IPage page, string login)` | Znajduje w tabelce wiersz wybranego konta. |
| `protected static Task ExpectMessageAsync(IPage page, string text)` | Czeka, aż na górze strony pojawi się podana wiadomość. |

## `Website.cs`

`public sealed class Website : WebApplicationFactory<Program>`

Uruchamia web service na prawdziwym serwerze, żeby mogła się z nim połączyć przeglądarka. Klasa `PageTest` tworzy nowy egzemplarz dla każdego testu, więc każdy ma świeżą bazę.

| Element | Po co |
|---|---|
| `private const int JwtSeconds = 3` | Ile sekund działa JWT w tych testach. Krócej niż naprawdę, żeby nie czekać 15 sekund. |
| `public Uri Start()` | Włącza serwer. |
| `protected override void ConfigureWebHost(IWebHostBuilder builder)` | Zmienia ustawienia programu na wygodne w testach. |
