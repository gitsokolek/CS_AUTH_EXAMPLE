// Role użytkowników.
using Biblioteka.Api.Data;
// Ustawienia hostingu, które test może podmienić.
using Microsoft.AspNetCore.Hosting;
// Ustawienia liczenia skrótów haseł.
using Microsoft.AspNetCore.Identity;
// Uruchamianie całej aplikacji wewnątrz testu.
using Microsoft.AspNetCore.Mvc.Testing;
// Podmienianie części programu na testowe.
using Microsoft.AspNetCore.TestHost;
// Lista części programu.
using Microsoft.Extensions.DependencyInjection;
// Dziennik zdarzeń.
using Microsoft.Extensions.Logging;
// Zegar, który można przesuwać.
using Microsoft.Extensions.Time.Testing;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;

// Szufladka na narzędzia pomagające w testach.
namespace Biblioteka.Tests.Tools;

/// <summary>
/// Po co: uruchamia prawdziwy web service wewnątrz testu, bez sieci i bez otwierania portów.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: każdy test dostaje z klasy <see cref="ApiTest"/> własny egzemplarz z własną, świeżą bazą.
/// Dzięki temu testy nie przeszkadzają sobie nawzajem. Testujemy prawdziwy kod, a podmieniamy tylko zegar i kilka liczb.
/// </remarks>
public sealed class TestApp : WebApplicationFactory<Program>
{
    /// <summary>Hasło używane w testach. Jest dość trudne, żeby serwer je przyjął.</summary>
    public const string Password = "zielony-parasol-7";

    /// <summary>Początek testowego czasu. Stała data sprawia, że testy zawsze przebiegają tak samo.</summary>
    public static readonly DateTimeOffset Start = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Zegar programu. Test może go przesunąć o 15 sekund, zamiast naprawdę czekać.</summary>
    public FakeTimeProvider Clock { get; } = new(Start);

    /// <summary>Dziennik programu. Test może sprawdzić, co w nim jest.</summary>
    public MemoryLog Log { get; } = new();

    /// <summary>Spowalniacz bazy danych. Przydaje się, gdy wiele osób robi coś w tej samej chwili.</summary>
    public SlowReads Reads { get; } = new();

    /// <summary>Ustawienia, które w tym teście zastępują te z plików appsettings.</summary>
    public Dictionary<string, string> Settings { get; } = new()
    {
        // Testy logują się bardzo często, więc limit prób jest wysoki. Sam limit sprawdza osobny test.
        ["LoginAttemptsPerMinute"] = "100000"
    };

    /// <summary>
    /// Po co: tworzy użytkownika, który jeszcze się nie zalogował.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy logowania, zakładania konta i odmowy dostępu.</remarks>
    /// <param name="role">Rola, czyli to, której strony logowania użyje.</param>
    /// <returns>Użytkownik z własną „przeglądarką”.</returns>
    public ApiUser CreateVisitor(Role role) =>
        // Łączymy się przez https, tak jak prawdziwa przeglądarka. Ciasteczka obsługuje klasa ApiUser.
        new(CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), HandleCookies = false }), role);

    /// <summary>
    /// Po co: tworzy użytkownika z kontem i od razu go loguje.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: większość testów zaczyna się od zalogowanej osoby.</remarks>
    /// <param name="role">Rola użytkownika.</param>
    /// <param name="login">Login nowego konta. Przy adminie bez loginu wchodzi pierwszy admin z ustawień.</param>
    /// <returns>Zalogowany użytkownik.</returns>
    public async Task<ApiUser> LogInAsync(Role role, string? login = null)
    {
        // Nowy użytkownik z pustą „przeglądarką”.
        var user = CreateVisitor(role);

        // Pierwszy admin istnieje od początku, więc nie trzeba zakładać mu konta.
        if (role == Role.Admin && login is null)
        {
            // Login i hasło z pliku appsettings.Development.json.
            await user.LogInAsync("admin", "admin");
            // Admin gotowy.
            return user;
        }

        // Gdy test nie podał loginu, używamy nazwy roli.
        login ??= role.ToString();

        // Zakładamy konto.
        await CreateAccountAsync(role, login);

        // Logujemy się na nowe konto.
        await user.LogInAsync(login, Password);
        // Użytkownik gotowy.
        return user;
    }

    /// <summary>
    /// Po co: zakłada konto, ale nikogo nie loguje.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy, w których ważne jest samo logowanie.</remarks>
    /// <param name="role">Rola nowego konta.</param>
    /// <param name="login">Login nowego konta.</param>
    /// <returns>Zadanie, które kończy się po założeniu konta.</returns>
    public async Task CreateAccountAsync(Role role, string login)
    {
        // Adres zależy od roli nowego konta.
        var path = role switch
        {
            // Admina dodaje inny admin.
            Role.Admin => "/api/admin/admins",
            // Bibliotekarza też dodaje admin.
            Role.Librarian => "/api/admin/librarians",
            // Klient zakłada konto sam.
            _ => "/api/auth/client/register"
        };

        // Konto klienta zakłada zwykły gość, a konto pracownika zalogowany admin.
        var creator = role == Role.Client ? CreateVisitor(role) : await LogInAsync(Role.Admin);

        // Wysyłamy login i hasło nowego konta.
        using var response = await creator.SendAsync(HttpMethod.Post, path, new { login, password = Password });

        // Jeśli konto nie powstało, test nie ma sensu, więc przerywamy go od razu.
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Po co: podaje numer konta o podanym loginie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: numer jest potrzebny w adresach, na przykład przy kasowaniu konta.</remarks>
    /// <param name="login">Login.</param>
    /// <returns>Numer konta.</returns>
    public async Task<int> FindAccountIdAsync(string login)
    {
        // Zaglądamy prosto do bazy, z pominięciem API.
        await using var scope = Services.CreateAsyncScope();

        // Szukamy konta i bierzemy z niego sam numer.
        return await scope.ServiceProvider.GetRequiredService<LibraryDb>().Accounts
            .Where(account => account.Login == login).Select(account => account.Id).SingleAsync();
    }

    /// <summary>
    /// Po co: zmienia ustawienia programu na wygodne w testach.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: klasa bazowa woła ją raz, przed uruchomieniem programu.</remarks>
    /// <param name="builder">Budowniczy serwera.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Wpisujemy ustawienia wybrane przez test.
        foreach (var (name, value) in Settings)
        {
            // Jedno ustawienie.
            builder.UseSetting(name, value);
        }

        // Zapiski w konsoli zasłaniałyby wyniki testów, więc program pisze do pamięci.
        builder.ConfigureLogging(logging => logging.ClearProviders().AddProvider(Log));

        // Podmieniamy części programu.
        builder.ConfigureTestServices(services =>
        {
            // Zamiast prawdziwego zegara wstawiamy ten, który można przesuwać.
            services.AddSingleton<TimeProvider>(Clock);

            // Skróty haseł liczymy szybciej. Prawdziwą liczbę powtórzeń sprawdza osobny test.
            services.Configure<PasswordHasherOptions>(options => options.IterationCount = 1000);

            // Między program a bazę wstawiamy spowalniacz. Dopóki test go nie włączy, nic nie robi.
            services.ConfigureDbContext<LibraryDb>(options => options.AddInterceptors(Reads));
        });
    }
}
