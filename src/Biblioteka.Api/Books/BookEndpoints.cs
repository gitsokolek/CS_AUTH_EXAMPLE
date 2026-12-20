// Sprawdzanie roli.
using Biblioteka.Api.Auth;
// Książki i baza danych.
using Biblioteka.Api.Data;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;

// Szufladka na książki i wypożyczenia.
namespace Biblioteka.Api.Books;

/// <summary>
/// Po co: adresy API z kolekcją książek: lista i dodawanie.
/// </summary>
/// <remarks>Gdzie i w jakim celu: Program.cs woła <see cref="MapBookEndpoints"/>, a z adresów korzystają panele klienta i bibliotekarza oraz Postman.</remarks>
public static class BookEndpoints
{
    /// <summary>
    /// Po co: wypisuje adresy i mówi, kto może pod nie wejść.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją raz przy starcie.</remarks>
    /// <param name="app">Aplikacja, do której dokładamy adresy.</param>
    public static void MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        // Listę książek ogląda klient, żeby coś wybrać, i bibliotekarz, żeby wiedzieć, co już jest.
        app.MapGet("/api/books", ListAsync).RequireRole(Role.Client, Role.Librarian);

        // Książki dodaje tylko bibliotekarz (wymaganie 3.12).
        app.MapPost("/api/books", AddAsync).RequireRole(Role.Librarian);
    }

    /// <summary>
    /// Po co: podaje wszystkie książki z kolekcji.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje GET /api/books (wymaganie 3.14).</remarks>
    /// <param name="db">Drzwi do bazy danych.</param>
    /// <returns>Lista książek w kolejności dodawania. Alfabetycznie układa ją dopiero strona.</returns>
    private static Task<List<BookResponse>> ListAsync(LibraryDb db) =>
        // Układamy według numeru, żeby kolejność zawsze była taka sama.
        db.Books.OrderBy(b => b.Id)
            // Z każdej książki bierzemy numer, tytuł i autora.
            .Select(b => new BookResponse(b.Id, b.Title, b.Author))
            // Pobieramy wynik z bazy.
            .ToListAsync();

    /// <summary>
    /// Po co: dodaje książkę do kolekcji.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje POST /api/books. Liczby egzemplarzy nie podajemy (wymaganie 5.2).</remarks>
    /// <param name="request">Tytuł i autor.</param>
    /// <param name="db">Drzwi do bazy danych.</param>
    /// <returns>Dodana książka (kod 201).</returns>
    private static async Task<IResult> AddAsync(NewBook request, LibraryDb db)
    {
        // Tworzymy książkę. Przycinamy spacje, które ktoś mógł przypadkiem wpisać na brzegach.
        var book = new Book { Title = request.Title.Trim(), Author = request.Author.Trim() };

        // Odkładamy ją do zapisania.
        db.Books.Add(book);
        // Zapisujemy ją w bazie.
        await db.SaveChangesAsync();

        // Odsyłamy książkę razem z numerem, który nadała jej baza.
        return TypedResults.Created((string?)null, new BookResponse(book.Id, book.Title, book.Author));
    }
}
