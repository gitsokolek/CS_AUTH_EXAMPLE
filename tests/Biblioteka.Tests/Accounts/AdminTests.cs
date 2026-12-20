// Kody odpowiedzi, na przykład NoContent albo Conflict.
using System.Net;
// Odczytywanie dowolnego JSON-a.
using System.Text.Json;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;

// Szufladka na testy zarządzania kontami.
namespace Biblioteka.Tests.Accounts;

/// <summary>
/// Po co: testy tego, co wolno adminowi (wymagania od 3.3 do 3.6).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class AdminTests : ApiTest
{
    /// <summary>Adres listy kont.</summary>
    private const string AccountsPath = "/api/admin/accounts";

    /// <summary>Po co: pierwszy admin istnieje od razu po starcie programu (wymaganie 3.3).</summary>
    [Fact]
    public async Task FirstAdminExistsFromTheStart() =>
        // Login i hasło są w pliku appsettings.Development.json.
        Assert.Equal(HttpStatusCode.OK, await App.CreateVisitor(Role.Admin).LogInAsync("admin", "admin"));

    /// <summary>Po co: admin widzi wszystkie konta, ale żadnego hasła ani skrótu.</summary>
    [Fact]
    public async Task AdminSeesAllAccountsWithoutPasswords()
    {
        // Zakładamy konto klienta.
        await App.CreateAccountAsync(Role.Client, "ola");
        // Zakładamy konto bibliotekarza.
        await App.CreateAccountAsync(Role.Librarian, "basia");

        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Admin pobiera listę kont.
        var accounts = (await admin.ReadAsync(HttpMethod.Get, AccountsPath)).EnumerateArray().ToList();

        // Najpierw admin, potem bibliotekarz, na końcu klient.
        Assert.Equal(["admin", "basia", "ola"], accounts.Select(account => account.GetProperty("login").GetString()));
        // Role są w tej samej kolejności.
        Assert.Equal(["admin", "librarian", "client"], accounts.Select(account => account.GetProperty("role").GetString()));
        // Status ma tylko klient.
        Assert.Equal([null, null, "bronze"], accounts.Select(account => account.GetProperty("status").GetString()));
        // Każde konto ma tylko te cztery pola, więc nie ma wśród nich skrótu hasła.
        Assert.All(accounts, account => Assert.Equal(["id", "login", "role", "status"], account.EnumerateObject().Select(field => field.Name)));
    }

    /// <summary>Po co: admin dodaje i kasuje adminów i bibliotekarzy, a skasowany natychmiast traci dostęp (wymagania 3.4 i 3.5).</summary>
    /// <param name="role">Rola pracownika.</param>
    /// <param name="staffPath">Adres, pod który ten pracownik może wejść.</param>
    [Theory]
    [InlineData(Role.Admin, "/api/admin/accounts")]
    [InlineData(Role.Librarian, "/api/clients")]
    public async Task AdminAddsAndDeletesStaff(Role role, string staffPath)
    {
        // Nowy pracownik loguje się.
        var staff = await App.LogInAsync(role, "nowy");
        // Może pracować.
        Assert.Equal(HttpStatusCode.OK, await staff.TryAsync(HttpMethod.Get, staffPath));

        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Admin kasuje konto tego pracownika.
        Assert.Equal(HttpStatusCode.NoContent,
            await admin.TryAsync(HttpMethod.Delete, $"{AccountsPath}/{await App.FindAccountIdAsync("nowy")}"));

        // Od tej chwili nie działa JWT pracownika.
        Assert.Equal(HttpStatusCode.Unauthorized, await staff.TryAsync(HttpMethod.Get, staffPath));
        // Nie działa też refresh token.
        Assert.Equal(HttpStatusCode.Unauthorized, await staff.RefreshAsync());
        // Ani hasło.
        Assert.Equal(HttpStatusCode.Unauthorized, await staff.LogInAsync("nowy", TestApp.Password));
    }

    /// <summary>Po co: dwóch pracowników nie może mieć tego samego loginu.</summary>
    [Fact]
    public async Task StaffLoginMustBeUnique()
    {
        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Próbuje dodać bibliotekarza o loginie, który sam już ma.
        var answer = await admin.ReadAsync(HttpMethod.Post, "/api/admin/librarians", new { login = "Admin", password = TestApp.Password });

        // Serwer odmawia.
        Assert.Equal(409, answer.GetProperty("status").GetInt32());
        // Wyjaśnia dlaczego.
        Assert.Equal("Ten login jest już zajęty. Wybierz inny.", answer.GetProperty("detail").GetString());
    }

    /// <summary>Po co: ostatniego admina nie da się skasować, bo nikt nie mógłby już zarządzać kontami.</summary>
    [Fact]
    public async Task LastAdminCannotBeDeleted()
    {
        // Na razie jest tylko jeden admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Adres jego własnego konta.
        var ownPath = $"{AccountsPath}/{await App.FindAccountIdAsync("admin")}";
        // Próbuje skasować sam siebie.
        Assert.Equal(HttpStatusCode.Conflict, await admin.TryAsync(HttpMethod.Delete, ownPath));

        // Dodajemy drugiego admina.
        await App.CreateAccountAsync(Role.Admin, "drugi");
        // Teraz pierwszego można skasować.
        Assert.Equal(HttpStatusCode.NoContent, await admin.TryAsync(HttpMethod.Delete, ownPath));
    }

    /// <summary>Po co: gdy dwóch ostatnich adminów kasuje się nawzajem w tej samej chwili, jeden i tak zostaje.</summary>
    [Fact]
    public async Task TwoAdminsCannotDeleteEachOther()
    {
        // Pierwszy admin.
        var first = await App.LogInAsync(Role.Admin);
        // Drugi admin.
        var second = await App.LogInAsync(Role.Admin, "drugi");
        // Numery ich kont.
        var (firstId, secondId) = (await App.FindAccountIdAsync("admin"), await App.FindAccountIdAsync("drugi"));
        // Dłuższa przerwa między policzeniem adminów a skasowaniem konta.
        App.Reads.Delay = TimeSpan.FromMilliseconds(100);

        // Każdy kasuje tego drugiego.
        var answers = await Task.WhenAll(
            Task.Run(() => first.TryAsync(HttpMethod.Delete, $"{AccountsPath}/{secondId}")),
            Task.Run(() => second.TryAsync(HttpMethod.Delete, $"{AccountsPath}/{firstId}")));

        // Udało się tylko jednemu.
        Assert.Single(answers, HttpStatusCode.NoContent);
    }

    /// <summary>Po co: admin nie kasuje kont klientów, bo specyfikacja na to nie pozwala.</summary>
    [Fact]
    public async Task ClientAccountCannotBeDeleted()
    {
        // Klient jest zalogowany.
        var client = await App.LogInAsync(Role.Client, "ola");
        // Admin też jest zalogowany.
        var admin = await App.LogInAsync(Role.Admin);

        // Admin dostaje odmowę.
        Assert.Equal(HttpStatusCode.Conflict, await admin.TryAsync(HttpMethod.Delete, $"{AccountsPath}/{await App.FindAccountIdAsync("ola")}"));
        // Klientowi nic się nie stało.
        Assert.Equal(HttpStatusCode.OK, await client.TryAsync(HttpMethod.Get, "/api/loans"));
    }

    /// <summary>Po co: admin ustawia nowe hasło innemu adminowi, bibliotekarzowi i klientowi (wymagania 3.4 i 3.6).</summary>
    /// <param name="role">Rola osoby, której zmieniamy hasło.</param>
    [Theory]
    [InlineData(Role.Admin)]
    [InlineData(Role.Librarian)]
    [InlineData(Role.Client)]
    public async Task AdminSetsPasswordForOthers(Role role)
    {
        // Ktoś jest zalogowany starym hasłem.
        var user = await App.LogInAsync(role, "jan");
        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);

        // Admin ustawia nowe hasło.
        Assert.Equal(HttpStatusCode.NoContent, await admin.TryAsync(
            HttpMethod.Put, $"{AccountsPath}/{await App.FindAccountIdAsync("jan")}/password", new { password = "srebrny-rower-9" }));

        // Stara sesja jest zakończona.
        Assert.Equal(HttpStatusCode.Unauthorized, await user.RefreshAsync());
        // Stare hasło nie działa.
        Assert.Equal(HttpStatusCode.Unauthorized, await user.LogInAsync("jan", TestApp.Password));
        // Nowe działa.
        Assert.Equal(HttpStatusCode.OK, await user.LogInAsync("jan", "srebrny-rower-9"));
    }

    /// <summary>Po co: swojego hasła admin nie zmieni bez podania starego.</summary>
    [Fact]
    public async Task AdminCannotSkipOwnOldPassword()
    {
        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Próbuje ustawić hasło sobie tak, jak ustawia je innym.
        Assert.Equal(HttpStatusCode.Conflict, await admin.TryAsync(
            HttpMethod.Put, $"{AccountsPath}/{await App.FindAccountIdAsync("admin")}/password", new { password = "srebrny-rower-9" }));

        // Stare hasło nadal działa.
        Assert.Equal(HttpStatusCode.OK, await admin.LogInAsync("admin", "admin"));
    }

    /// <summary>Po co: słabego hasła nie ustawi nawet admin.</summary>
    /// <param name="method">Metoda HTTP.</param>
    /// <param name="path">Adres, który przyjmuje nowe hasło.</param>
    [Theory]
    [InlineData("POST", "/api/admin/admins")]
    [InlineData("POST", "/api/admin/librarians")]
    [InlineData("PUT", "/api/admin/accounts/1/password")]
    public async Task WeakPasswordIsRejectedEverywhere(string method, string path)
    {
        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Podaje bardzo popularne hasło.
        var answer = await admin.ReadAsync(new HttpMethod(method), path, new { login = "nowy", password = "password" });

        // Serwer mówi, że w danych jest błąd.
        Assert.Equal(400, answer.GetProperty("status").GetInt32());
        // Wskazuje też pole z hasłem.
        Assert.Equal(JsonValueKind.Array, answer.GetProperty("errors").GetProperty("Password").ValueKind);
    }

    /// <summary>Po co: konto, którego nie ma, to zwykłe „nie znaleziono”.</summary>
    [Fact]
    public async Task UnknownAccountIsNotFound()
    {
        // Zalogowany admin. Za chwilę poda numer, którego nikt nie ma.
        var admin = await App.LogInAsync(Role.Admin);

        // Kasowanie kończy się odpowiedzią „nie znaleziono”.
        Assert.Equal(HttpStatusCode.NotFound, await admin.TryAsync(HttpMethod.Delete, $"{AccountsPath}/999"));
        // Zmiana hasła kończy się tak samo.
        Assert.Equal(HttpStatusCode.NotFound, await admin.TryAsync(HttpMethod.Put, $"{AccountsPath}/999/password", new { password = TestApp.Password }));
    }
}
