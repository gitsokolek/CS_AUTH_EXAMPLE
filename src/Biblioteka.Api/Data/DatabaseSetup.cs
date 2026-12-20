// Klasa PasswordService, która zamienia hasło na skrót.
using Biblioteka.Api.Auth;
// Połączenie z bazą SQLite.
using Microsoft.Data.Sqlite;
// EF Core: tłumacz między klasami C# a tabelami SQL.
using Microsoft.EntityFrameworkCore;
// IOptions, czyli gotowy sposób odczytywania ustawień.
using Microsoft.Extensions.Options;

// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: przygotowuje bazę danych. Baza mieszka w pamięci komputera, więc niczego nie trzeba instalować.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: obie metody woła Program.cs przy starcie. Po wyłączeniu programu baza znika,
/// a przy następnym uruchomieniu powstaje od nowa.
/// </remarks>
public static class DatabaseSetup
{
    /// <summary>
    /// Po co: mówi programowi, jak łączyć się z bazą.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją przed zbudowaniem aplikacji, żeby inne klasy mogły poprosić o bazę.</remarks>
    /// <param name="builder">Budowniczy aplikacji, do którego dokładamy kolejne części.</param>
    public static void AddDatabase(this WebApplicationBuilder builder)
    {
        // Adres bazy. Mode=Memory znaczy „w pamięci”, a Cache=Shared pozwala wielu żądaniom używać tej samej bazy.
        // Losowy numer w nazwie sprawia, że dwa uruchomione programy nie wchodzą sobie w drogę.
        var connectionString = $"Data Source=biblioteka-{Guid.NewGuid()};Mode=Memory;Cache=Shared";

        // Jedno połączenie trzymamy otwarte przez cały czas. Baza w pamięci znika, gdy zamknie się ostatnie połączenie.
        builder.Services.AddSingleton(_ => new SqliteConnection(connectionString));

        // Każde żądanie dostaje własne drzwi do bazy (LibraryDb) pod tym samym adresem.
        builder.Services.AddDbContext<LibraryDb>(options => options.UseSqlite(connectionString));

        // Login i hasło pierwszego admina czytamy z ustawień i sprawdzamy od razu przy starcie.
        builder.Services.AddOptions<FirstAdminSettings>()
            // Nazwa sekcji w pliku z ustawieniami.
            .BindConfiguration("FirstAdmin")
            // Sprawdź, czy pola oznaczone Required są wypełnione.
            .ValidateDataAnnotations()
            // Zrób to przy starcie, a nie dopiero przy pierwszym użyciu.
            .ValidateOnStart();
    }

    /// <summary>
    /// Po co: tworzy tabele i wkłada do nich pierwszego admina oraz 20 książek.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją tuż przed uruchomieniem serwera, żeby było się na co zalogować.</remarks>
    /// <param name="app">Zbudowana aplikacja, z której bierzemy potrzebne części.</param>
    /// <returns>Zadanie, które kończy się, gdy baza jest gotowa.</returns>
    public static async Task FillDatabaseAsync(this WebApplication app)
    {
        // Otwieramy połączenie, które podtrzymuje bazę przy życiu aż do wyłączenia programu.
        await app.Services.GetRequiredService<SqliteConnection>().OpenAsync();

        // Poza żądaniami trzeba samemu utworzyć „zakres”, z którego można wziąć drzwi do bazy.
        await using var scope = app.Services.CreateAsyncScope();

        // Drzwi do bazy.
        var db = scope.ServiceProvider.GetRequiredService<LibraryDb>();

        // Narzędzie do zamiany hasła na skrót.
        var passwords = scope.ServiceProvider.GetRequiredService<PasswordService>();

        // Login i hasło pierwszego admina z ustawień.
        var firstAdmin = scope.ServiceProvider.GetRequiredService<IOptions<FirstAdminSettings>>().Value;

        // Tworzymy puste tabele na podstawie klas z tego folderu.
        await db.Database.EnsureCreatedAsync();

        // Odkładamy 20 książek do zapisania.
        db.Books.AddRange(StartingBooks.Create());

        // Odkładamy do zapisania pierwszego admina.
        db.Accounts.Add(new Account
        {
            // Login z ustawień.
            Login = firstAdmin.Login,
            // Do bazy trafia tylko skrót hasła.
            PasswordHash = passwords.Hash(firstAdmin.Password),
            // To konto ma rolę admina.
            Role = Role.Admin
        });

        // Zapisujemy wszystko naraz.
        await db.SaveChangesAsync();
    }
}
