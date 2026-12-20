// Hasła i sesje.
using Biblioteka.Api.Auth;
// Konta i baza danych.
using Biblioteka.Api.Data;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;

// Szufladka na zarządzanie kontami.
namespace Biblioteka.Api.Accounts;

/// <summary>
/// Po co: mówi, jak skończyła się próba skasowania konta.
/// </summary>
/// <remarks>Gdzie i w jakim celu: zwraca to <see cref="AccountService.DeleteAsync"/>, a <see cref="AdminEndpoints"/> zamienia na odpowiedź.</remarks>
public enum DeleteResult
{
    /// <summary>Konto skasowano.</summary>
    Deleted,

    /// <summary>Nie ma konta o takim numerze.</summary>
    NotFound,

    /// <summary>To konto klienta, a takich admin nie kasuje.</summary>
    IsClient,

    /// <summary>To ostatni admin. Bez niego nikt nie mógłby zarządzać kontami.</summary>
    IsLastAdmin
}

/// <summary>
/// Po co: zakłada, sprawdza, zmienia i kasuje konta.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: używają jej <see cref="AuthEndpoints"/> (logowanie, zakładanie konta, własne hasło)
/// i <see cref="AdminEndpoints"/> (praca admina). Zasady dotyczące kont są dzięki temu w jednym miejscu.
/// </remarks>
/// <param name="db">Drzwi do bazy danych.</param>
/// <param name="passwords">Liczenie i sprawdzanie skrótów haseł.</param>
/// <param name="sessions">Kończenie sesji.</param>
/// <param name="logger">Dziennik zdarzeń.</param>
public class AccountService(LibraryDb db, PasswordService passwords, SessionService sessions, ILogger<AccountService> logger)
{
    /// <summary>Wiadomość dla kogoś, kto wybrał zajęty login.</summary>
    public const string LoginTaken = "Ten login jest już zajęty. Wybierz inny.";

    /// <summary>
    /// Po co: znajduje konto, gdy zgadzają się login, hasło i rola.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wołają ją trzy adresy logowania. Admin nie wejdzie przez adres dla klientów i odwrotnie.</remarks>
    /// <param name="role">Rola, dla której jest adres logowania.</param>
    /// <param name="login">Wpisany login.</param>
    /// <param name="password">Wpisane hasło.</param>
    /// <returns>Konto albo null, gdy coś się nie zgadza.</returns>
    public async Task<Account?> FindByPasswordAsync(Role role, string login, string password)
    {
        // Szukamy konta po loginie i roli.
        var account = await db.Accounts.SingleOrDefaultAsync(a => a.Login == login && a.Role == role);

        // Sprawdzamy hasło także wtedy, gdy konta nie ma, żeby odpowiedź zawsze trwała tyle samo.
        var correct = passwords.IsCorrect(account, password);

        // Zapisujemy w dzienniku każdą próbę, ale nigdy wpisane hasło ani login (ktoś mógł pomylić pola).
        logger.LogInformation("Logowanie: rola {Role}, konto {AccountId}, udane: {Success}", role, account?.Id, correct);

        // Oddajemy konto tylko wtedy, gdy hasło było dobre.
        return correct ? account : null;
    }

    /// <summary>
    /// Po co: zakłada nowe konto.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: klient zakłada je sobie sam, a adminów i bibliotekarzy dodaje admin.</remarks>
    /// <param name="request">Login i hasło.</param>
    /// <param name="role">Rola, którą wybrał serwer.</param>
    /// <returns>Nowe konto albo null, gdy login jest zajęty.</returns>
    public async Task<Account?> CreateAsync(NewAccount request, Role role)
    {
        // Skrót liczymy przed zajęciem bazy, bo to trwa najdłużej, a inni nie powinni czekać.
        var passwordHash = passwords.Hash(request.Password);

        // Zajmujemy bazę na chwilę. Dwie osoby nie założą naraz konta z tym samym loginem.
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Sprawdzamy, czy login jest wolny.
        if (await db.Accounts.AnyAsync(a => a.Login == request.Login))
        {
            // Login zajęty, więc konto nie powstanie.
            return null;
        }

        // Przygotowujemy nowe konto.
        var account = new Account
        {
            // Login podany przez użytkownika.
            Login = request.Login,
            // Skrót hasła, a nie samo hasło.
            PasswordHash = passwordHash,
            // Rola wybrana przez serwer.
            Role = role,
            // Nowy klient zaczyna od statusu bronze. Pracownicy nie mają statusu.
            Status = role == Role.Client ? ClientStatus.Bronze : null
        };

        // Odkładamy nowe konto do zapisania.
        db.Accounts.Add(account);
        // Zapisujemy je w bazie.
        await db.SaveChangesAsync();

        // Potwierdzamy zmiany i zwalniamy bazę.
        await transaction.CommitAsync();

        // Oddajemy gotowe konto. Baza nadała mu już numer.
        return account;
    }

    /// <summary>
    /// Po co: zmienia hasło właścicielowi konta, jeśli zna stare.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="AuthEndpoints"/>, gdy ktoś zmienia własne hasło.</remarks>
    /// <param name="accountId">Numer konta z JWT.</param>
    /// <param name="currentPassword">Dotychczasowe hasło.</param>
    /// <param name="newPassword">Nowe hasło.</param>
    /// <returns>Prawda, gdy hasło zmieniono.</returns>
    public async Task<bool> ChangeOwnPasswordAsync(int accountId, string currentPassword, string newPassword)
    {
        // Szukamy konta po numerze.
        var account = await db.Accounts.FindAsync(accountId);

        // Zmieniamy hasło tylko wtedy, gdy stare się zgadza.
        return passwords.IsCorrect(account, currentPassword) && await SetPasswordAsync(accountId, newPassword);
    }

    /// <summary>
    /// Po co: ustawia kontu nowe hasło i wylogowuje je ze wszystkich urządzeń.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją admin przez <see cref="AdminEndpoints"/> oraz metoda powyżej.</remarks>
    /// <param name="accountId">Numer konta.</param>
    /// <param name="newPassword">Nowe hasło.</param>
    /// <returns>Prawda, gdy takie konto istnieje.</returns>
    public async Task<bool> SetPasswordAsync(int accountId, string newPassword)
    {
        // Liczymy skrót nowego hasła.
        var passwordHash = passwords.Hash(newPassword);

        // Podmieniamy skrót w bazie i sprawdzamy, ile kont się zmieniło.
        var changed = await db.Accounts
            // Tylko to jedno konto.
            .Where(a => a.Id == accountId)
            // Wpisz nowy skrót.
            .ExecuteUpdateAsync(change => change.SetProperty(a => a.PasswordHash, passwordHash));

        // Ktoś mógł znać stare hasło, więc wszystkie sesje tego konta kończymy.
        await sessions.EndAllAsync(accountId);

        // Jedna zmiana oznacza sukces, a zero oznacza, że konta nie ma.
        return changed == 1;
    }

    /// <summary>
    /// Po co: zmienia status klienta.
    /// </summary>
    /// <remarks>
    /// Gdzie i w jakim celu: woła ją <see cref="ClientEndpoints"/>. Sesji nie kończymy. Klient zobaczy nowy status,
    /// gdy jego JWT się odświeży, czyli najpóźniej po 15 sekundach. Na tym polega to demo (wymaganie 4.5).
    /// </remarks>
    /// <param name="accountId">Numer konta klienta.</param>
    /// <param name="status">Nowy status.</param>
    /// <returns>Prawda, gdy taki klient istnieje.</returns>
    public async Task<bool> ChangeStatusAsync(int accountId, ClientStatus status)
    {
        // Zmieniamy status jednym poleceniem i sprawdzamy, ile kont się zmieniło.
        var changed = await db.Accounts
            // Numer musi się zgadzać i musi to być klient, bo pracownicy nie mają statusu.
            .Where(a => a.Id == accountId && a.Role == Role.Client)
            // Wpisz nowy status.
            .ExecuteUpdateAsync(change => change.SetProperty(a => a.Status, status));

        // Jedna zmiana oznacza sukces, a zero oznacza, że takiego klienta nie ma.
        return changed == 1;
    }

    /// <summary>
    /// Po co: kasuje konto admina albo bibliotekarza.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="AdminEndpoints"/> (wymagania 3.4 i 3.5).</remarks>
    /// <param name="accountId">Numer konta.</param>
    /// <returns>Informacja, czy się udało, a jeśli nie, to dlaczego.</returns>
    public async Task<DeleteResult> DeleteAsync(int accountId)
    {
        // Zajmujemy bazę na chwilę. Dwaj ostatni admini nie skasują się nawzajem w tej samej sekundzie.
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Szukamy konta.
        var account = await db.Accounts.FindAsync(accountId);

        // Nie ma takiego konta.
        if (account is null)
        {
            // Mówimy, że nie znaleziono.
            return DeleteResult.NotFound;
        }

        // Kont klientów admin nie kasuje. Specyfikacja pozwala tylko na adminów i bibliotekarzy.
        if (account.Role == Role.Client)
        {
            // Mówimy, że to klient.
            return DeleteResult.IsClient;
        }

        // Ostatni admin musi zostać, bo nikt nie może sam zostać adminem.
        if (account.Role == Role.Admin && await db.Accounts.CountAsync(a => a.Role == Role.Admin) == 1)
        {
            // Mówimy, że to ostatni admin.
            return DeleteResult.IsLastAdmin;
        }

        // Kończymy wszystkie sesje tego konta, więc jego JWT przestają działać od razu.
        await sessions.EndAllAsync(accountId);

        // Zaznaczamy konto do skasowania.
        db.Accounts.Remove(account);
        // Kasujemy je w bazie.
        await db.SaveChangesAsync();

        // Potwierdzamy zmiany i zwalniamy bazę.
        await transaction.CommitAsync();

        // Udało się.
        return DeleteResult.Deleted;
    }
}
