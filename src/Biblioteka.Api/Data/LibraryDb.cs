// EF Core: tłumacz między klasami C# a tabelami SQL.
using Microsoft.EntityFrameworkCore;

// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: drzwi do bazy danych. Przez ten obiekt reszta programu czyta i zapisuje tabele.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: ASP.NET Core tworzy nowy obiekt dla każdego żądania i podaje go metodom,
/// które mają parametr typu LibraryDb. EF Core sam wstawia wartości do zapytań jako parametry,
/// więc nikt nie przemyci własnego kodu SQL (OWASP A05, wstrzykiwanie).
/// </remarks>
/// <param name="options">Ustawienia połączenia. Przygotowuje je <see cref="DatabaseSetup"/>.</param>
public class LibraryDb(DbContextOptions<LibraryDb> options) : DbContext(options)
{
    /// <summary>Tabela kont.</summary>
    public DbSet<Account> Accounts => Set<Account>();

    /// <summary>Tabela trwających sesji, czyli ważnych refresh tokenów.</summary>
    public DbSet<Session> Sessions => Set<Session>();

    /// <summary>Tabela książek.</summary>
    public DbSet<Book> Books => Set<Book>();

    /// <summary>Tabela wypożyczeń.</summary>
    public DbSet<Loan> Loans => Set<Loan>();

    /// <summary>
    /// Po co: dopisuje zasady, których nie widać w samych klasach.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: EF Core woła tę metodę raz, zanim utworzy tabele.</remarks>
    /// <param name="modelBuilder">Narzędzie do opisywania tabel.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Bierzemy do ręki opis tabeli kont.
        var account = modelBuilder.Entity<Account>();

        // Wielkość liter w loginie nie ma znaczenia: „Kasia” i „kasia” to ta sama osoba.
        account.Property(a => a.Login).UseCollation("NOCASE");

        // Baza nie przyjmie dwóch kont z takim samym loginem.
        account.HasIndex(a => a.Login).IsUnique();

        // Klient nie może mieć dwa razy tej samej książki naraz.
        modelBuilder.Entity<Loan>().HasIndex(l => new { l.AccountId, l.BookId }).IsUnique();
    }
}
