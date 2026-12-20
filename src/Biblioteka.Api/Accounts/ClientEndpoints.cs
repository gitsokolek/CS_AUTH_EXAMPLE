// Sprawdzanie roli.
using Biblioteka.Api.Auth;
// Opis książki wysyłany do przeglądarki.
using Biblioteka.Api.Books;
// Konta i baza danych.
using Biblioteka.Api.Data;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;

// Szufladka na zarządzanie kontami.
namespace Biblioteka.Api.Accounts;

/// <summary>
/// Po co: adresy API do pracy z klientami biblioteki: lista klientów i zmiana statusu.
/// </summary>
/// <remarks>Gdzie i w jakim celu: Program.cs woła <see cref="MapClientEndpoints"/>, a z adresów korzystają panele bibliotekarza i admina oraz Postman.</remarks>
public static class ClientEndpoints
{
    /// <summary>
    /// Po co: wypisuje adresy i mówi, kto może pod nie wejść.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją raz przy starcie.</remarks>
    /// <param name="app">Aplikacja, do której dokładamy adresy.</param>
    public static void MapClientEndpoints(this IEndpointRouteBuilder app)
    {
        // Listę klientów z ich książkami widzi tylko bibliotekarz (wymaganie 3.10).
        app.MapGet("/api/clients", ListAsync).RequireRole(Role.Librarian);

        // Status zmienia admin albo bibliotekarz (wymagania 3.7 i 3.11).
        app.MapPut("/api/clients/{id:int}/status", ChangeStatusAsync).RequireRole(Role.Admin, Role.Librarian);
    }

    /// <summary>
    /// Po co: podaje listę klientów i ich wypożyczonych książek.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje GET /api/clients, czyli główny widok bibliotekarza.</remarks>
    /// <param name="db">Drzwi do bazy danych.</param>
    /// <returns>Lista klientów ułożona według loginu.</returns>
    private static Task<List<ClientResponse>> ListAsync(LibraryDb db) =>
        // Bierzemy tylko konta klientów i układamy je według loginu.
        db.Accounts.Where(a => a.Role == Role.Client).OrderBy(a => a.Login)
            // Z każdego konta wybieramy dane potrzebne bibliotekarzowi.
            .Select(a => new ClientResponse(
                a.Id,
                a.Login,
                // Każdy klient ma status, więc wykrzyknik i Value są tu bezpieczne.
                a.Status!.Value,
                // Dołączamy książki, które klient ma teraz u siebie.
                a.Loans.Select(l => new BookResponse(l.Book.Id, l.Book.Title, l.Book.Author)).ToList()))
            // Pobieramy wynik z bazy.
            .ToListAsync();

    /// <summary>
    /// Po co: zmienia status klienta.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje PUT /api/clients/{id}/status. Klient zobaczy efekt po odświeżeniu swojego JWT.</remarks>
    /// <param name="id">Numer konta klienta z adresu.</param>
    /// <param name="change">Nowy status.</param>
    /// <param name="accounts">Zmiana danych konta.</param>
    /// <returns>Potwierdzenie (kod 204) albo informacja, że nie ma takiego klienta (kod 404).</returns>
    private static async Task<IResult> ChangeStatusAsync(int id, StatusChange change, AccountService accounts) =>
        // Zmieniamy status. ASP.NET Core sprawdził już, że go podano.
        await accounts.ChangeStatusAsync(id, change.Status!.Value)
            // Zmienione.
            ? TypedResults.NoContent()
            // Nie ma klienta o tym numerze.
            : TypedResults.Problem("Nie ma takiego klienta.", statusCode: StatusCodes.Status404NotFound);
}
