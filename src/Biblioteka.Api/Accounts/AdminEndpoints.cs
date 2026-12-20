// ClaimsPrincipal, czyli „użytkownik odczytany z JWT”.
using System.Security.Claims;
// Dane nowego konta, nowe hasło i sprawdzanie roli.
using Biblioteka.Api.Auth;
// Konta i baza danych.
using Biblioteka.Api.Data;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;

// Szufladka na zarządzanie kontami.
namespace Biblioteka.Api.Accounts;

/// <summary>
/// Po co: adresy API tylko dla admina: lista kont, dodawanie, kasowanie i zmiana haseł.
/// </summary>
/// <remarks>Gdzie i w jakim celu: Program.cs woła <see cref="MapAdminEndpoints"/>, a z adresów korzystają panel admina na stronie i Postman.</remarks>
public static class AdminEndpoints
{
    /// <summary>
    /// Po co: wypisuje adresy admina i mówi, która metoda obsługuje który adres.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją raz przy starcie.</remarks>
    /// <param name="app">Aplikacja, do której dokładamy adresy.</param>
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        // Wspólny początek adresów. Całą grupę chroni jedna zasada: wchodzi tylko admin.
        var admin = app.MapGroup("/api/admin").RequireRole(Role.Admin);

        // Lista wszystkich kont.
        admin.MapGet("/accounts", ListAsync);

        // Dodanie admina (wymaganie 3.4).
        admin.MapPost("/admins", (NewAccount request, AccountService accounts) => CreateAsync(request, Role.Admin, accounts));

        // Dodanie bibliotekarza (wymaganie 3.5).
        admin.MapPost("/librarians", (NewAccount request, AccountService accounts) => CreateAsync(request, Role.Librarian, accounts));

        // Skasowanie admina albo bibliotekarza.
        admin.MapDelete("/accounts/{id:int}", DeleteAsync);

        // Ustawienie nowego hasła innemu użytkownikowi (wymagania 3.4 i 3.6).
        admin.MapPut("/accounts/{id:int}/password", SetPasswordAsync);
    }

    /// <summary>
    /// Po co: podaje listę wszystkich kont.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje GET /api/admin/accounts, żeby admin wiedział, kim zarządza.</remarks>
    /// <param name="db">Drzwi do bazy danych.</param>
    /// <returns>Lista kont bez skrótów haseł.</returns>
    private static Task<List<AccountResponse>> ListAsync(LibraryDb db) =>
        // Najpierw admini, potem bibliotekarze, potem klienci, a w każdej grupie według loginu.
        db.Accounts.OrderBy(a => a.Role).ThenBy(a => a.Login)
            // Z każdego konta bierzemy tylko to, co wolno pokazać.
            .Select(a => new AccountResponse(a.Id, a.Login, a.Role, a.Status))
            // Pobieramy wynik z bazy.
            .ToListAsync();

    /// <summary>
    /// Po co: dodaje konto pracownika.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje POST /api/admin/admins i POST /api/admin/librarians.</remarks>
    /// <param name="request">Login i hasło nowego pracownika.</param>
    /// <param name="role">Rola wynikająca z adresu.</param>
    /// <param name="accounts">Zakładanie kont.</param>
    /// <returns>Dane konta (kod 201) albo informacja, że login jest zajęty (kod 409).</returns>
    private static async Task<IResult> CreateAsync(NewAccount request, Role role, AccountService accounts)
    {
        // Próbujemy założyć konto.
        var account = await accounts.CreateAsync(request, role);

        // Pusta wartość oznacza, że ktoś już ma taki login.
        return account is null
            // Kod 409 znaczy „to się kłóci z tym, co już jest”.
            ? TypedResults.Problem(AccountService.LoginTaken, statusCode: StatusCodes.Status409Conflict)
            // Kod 201 znaczy „utworzono”.
            : TypedResults.Created((string?)null, AccountResponse.From(account));
    }

    /// <summary>
    /// Po co: kasuje konto admina albo bibliotekarza.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje DELETE /api/admin/accounts/{id}.</remarks>
    /// <param name="id">Numer konta z adresu.</param>
    /// <param name="accounts">Kasowanie kont.</param>
    /// <returns>Potwierdzenie (kod 204) albo wyjaśnienie, dlaczego się nie da.</returns>
    private static async Task<IResult> DeleteAsync(int id, AccountService accounts) =>
        // Zamieniamy wynik na odpowiedź zrozumiałą dla człowieka.
        await accounts.DeleteAsync(id) switch
        {
            // Skasowane.
            DeleteResult.Deleted => TypedResults.NoContent(),
            // Klientów nie kasujemy.
            DeleteResult.IsClient => TypedResults.Problem(
                "Admin kasuje tylko konta adminów i bibliotekarzy, a to jest konto klienta.", statusCode: StatusCodes.Status409Conflict),
            // Ostatni admin musi zostać.
            DeleteResult.IsLastAdmin => TypedResults.Problem(
                "To ostatni admin. Najpierw dodaj innego, bo inaczej nikt nie będzie zarządzał kontami.", statusCode: StatusCodes.Status409Conflict),
            // Został tylko jeden przypadek: konta nie ma.
            _ => TypedResults.Problem("Nie ma takiego konta.", statusCode: StatusCodes.Status404NotFound)
        };

    /// <summary>
    /// Po co: ustawia innemu użytkownikowi nowe hasło.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje PUT /api/admin/accounts/{id}/password. Przydaje się, gdy ktoś zapomniał hasła.</remarks>
    /// <param name="id">Numer konta z adresu.</param>
    /// <param name="request">Nowe hasło.</param>
    /// <param name="user">Admin odczytany z JWT.</param>
    /// <param name="accounts">Zmiana haseł.</param>
    /// <returns>Potwierdzenie (kod 204) albo wyjaśnienie, dlaczego się nie da.</returns>
    private static async Task<IResult> SetPasswordAsync(int id, NewPassword request, ClaimsPrincipal user, AccountService accounts)
    {
        // Własne hasło zmienia się gdzie indziej, bo tam trzeba podać też stare (OWASP ASVS 6.2.3).
        if (id == user.GetAccountId())
        {
            // Kierujemy admina we właściwe miejsce.
            return TypedResults.Problem(
                "Swoje hasło zmień w formularzu „Moje hasło” (PUT /api/account/password), bo trzeba tam podać też dotychczasowe.",
                statusCode: StatusCodes.Status409Conflict);
        }

        // Ustawiamy hasło i mówimy, jak poszło.
        return await accounts.SetPasswordAsync(id, request.Password)
            // Zmienione. Ten użytkownik musi się teraz zalogować od nowa.
            ? TypedResults.NoContent()
            // Nie ma konta o tym numerze.
            : TypedResults.Problem("Nie ma takiego konta.", statusCode: StatusCodes.Status404NotFound);
    }
}
