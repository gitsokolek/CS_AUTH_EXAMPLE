// ClaimsPrincipal, czyli „użytkownik odczytany z JWT”.
using System.Security.Claims;
// Sprawdzanie roli i odczytywanie danych z JWT.
using Biblioteka.Api.Auth;
// Wypożyczenia i baza danych.
using Biblioteka.Api.Data;
// Metoda ToApiName, która zamienia na przykład ClientStatus.Gold na tekst „gold”.
using Biblioteka.Api.Hosting;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;

// Szufladka na książki i wypożyczenia.
namespace Biblioteka.Api.Books;

/// <summary>
/// Po co: adresy API do wypożyczania i oddawania książek.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: Program.cs woła <see cref="MapLoanEndpoints"/>, a z adresów korzystają panel klienta i Postman.
/// Limit książek wynika ze statusu zapisanego w JWT, a nie w bazie. Dlatego po zmianie statusu
/// nowy limit zaczyna działać dopiero z następnym biletem. Tak działa autoryzacja oparta na JWT.
/// </remarks>
public static class LoanEndpoints
{
    /// <summary>
    /// Po co: wypisuje adresy i mówi, kto może pod nie wejść.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją raz przy starcie.</remarks>
    /// <param name="app">Aplikacja, do której dokładamy adresy.</param>
    public static void MapLoanEndpoints(this IEndpointRouteBuilder app)
    {
        // Wypożycza i oddaje tylko klient, bez udziału bibliotekarza (wymaganie 3.15).
        var loans = app.MapGroup("/api/loans").RequireRole(Role.Client);

        // Moje książki i mój limit.
        loans.MapGet("/", ListAsync);

        // Wypożyczenie książki.
        loans.MapPost("/", BorrowAsync);

        // Oddanie książki.
        loans.MapDelete("/{id:int}", ReturnAsync);
    }

    /// <summary>
    /// Po co: podaje książki, które klient ma teraz u siebie, i jego limit.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje GET /api/loans (wymaganie 3.14).</remarks>
    /// <param name="user">Klient odczytany z JWT.</param>
    /// <param name="db">Drzwi do bazy danych.</param>
    /// <returns>Limit i lista wypożyczonych książek.</returns>
    private static async Task<LoansResponse> ListAsync(ClaimsPrincipal user, LibraryDb db)
    {
        // Numer konta bierzemy z biletu, więc klient widzi tylko swoje książki.
        var clientId = user.GetAccountId();

        // Wybieramy wypożyczenia tego klienta.
        var items = await db.Loans.Where(l => l.AccountId == clientId).OrderBy(l => l.Id)
            // Do każdego dopisujemy tytuł i autora.
            .Select(l => new LoanResponse(l.Id, l.BookId, l.Book.Title, l.Book.Author))
            // Pobieramy wynik z bazy.
            .ToListAsync();

        // Limit wynika ze statusu zapisanego na bilecie.
        return new LoansResponse(LoanLimits.For(user.GetStatus()), items);
    }

    /// <summary>
    /// Po co: wypożycza książkę zalogowanemu klientowi.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje POST /api/loans. Woła go przycisk „Wypożycz”.</remarks>
    /// <param name="request">Numer książki.</param>
    /// <param name="user">Klient odczytany z JWT.</param>
    /// <param name="db">Drzwi do bazy danych.</param>
    /// <returns>Wypożyczenie (kod 201) albo wyjaśnienie, dlaczego się nie da (kod 404 lub 409).</returns>
    private static async Task<IResult> BorrowAsync(NewLoan request, ClaimsPrincipal user, LibraryDb db)
    {
        // Kto wypożycza.
        var clientId = user.GetAccountId();

        // Jaki status ma na bilecie.
        var status = user.GetStatus();

        // Ile książek naraz może mieć.
        var limit = LoanLimits.For(status);

        // Zajmujemy bazę na chwilę. Bez tego dwa szybkie kliknięcia mogłyby przekroczyć limit (OWASP ASVS 2.3.4).
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Szukamy książki.
        var book = await db.Books.FindAsync(request.BookId);

        // Nie ma takiej książki.
        if (book is null)
        {
            // Kod 404 znaczy „nie znaleziono”.
            return TypedResults.Problem("Nie ma takiej książki.", statusCode: StatusCodes.Status404NotFound);
        }

        // Numery książek, które klient ma już u siebie.
        var borrowed = await db.Loans.Where(l => l.AccountId == clientId).Select(l => l.BookId).ToListAsync();

        // Tej samej książki nie wypożyczamy drugi raz.
        if (borrowed.Contains(book.Id))
        {
            // Kod 409 znaczy „to się kłóci z tym, co już jest”.
            return TypedResults.Problem("Masz już tę książkę.", statusCode: StatusCodes.Status409Conflict);
        }

        // Limit jest wyczerpany.
        if (borrowed.Count >= limit)
        {
            // Mówimy, jaki jest limit i co można zrobić.
            return TypedResults.Problem(
                $"Limit książek dla statusu {status.ToApiName()} to {limit}. Oddaj jakąś książkę albo poproś o wyższy status.",
                statusCode: StatusCodes.Status409Conflict);
        }

        // Wszystko w porządku, więc tworzymy wypożyczenie.
        var loan = new Loan { AccountId = clientId, BookId = book.Id };

        // Odkładamy je do zapisania.
        db.Loans.Add(loan);
        // Zapisujemy je w bazie.
        await db.SaveChangesAsync();

        // Potwierdzamy zmiany i zwalniamy bazę.
        await transaction.CommitAsync();

        // Odsyłamy opis wypożyczenia. Jego numer przyda się przy oddawaniu.
        return TypedResults.Created((string?)null, new LoanResponse(loan.Id, book.Id, book.Title, book.Author));
    }

    /// <summary>
    /// Po co: oddaje wypożyczoną książkę.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje DELETE /api/loans/{id}. Woła go przycisk „Oddaj”.</remarks>
    /// <param name="id">Numer wypożyczenia z adresu.</param>
    /// <param name="user">Klient odczytany z JWT.</param>
    /// <param name="db">Drzwi do bazy danych.</param>
    /// <returns>Potwierdzenie (kod 204) albo informacja, że nie ma takiego wypożyczenia (kod 404).</returns>
    private static async Task<IResult> ReturnAsync(int id, ClaimsPrincipal user, LibraryDb db)
    {
        // Kto oddaje.
        var clientId = user.GetAccountId();

        // Kasujemy wypożyczenie, ale tylko własne. Cudzego numeru nie da się użyć (OWASP API1).
        var deleted = await db.Loans.Where(l => l.Id == id && l.AccountId == clientId).ExecuteDeleteAsync();

        // Jeden skasowany wiersz oznacza sukces.
        return deleted == 1
            // Oddane.
            ? TypedResults.NoContent()
            // Nie zdradzamy, czy takie wypożyczenie ma ktoś inny.
            : TypedResults.Problem("Nie masz takiego wypożyczenia.", statusCode: StatusCodes.Status404NotFound);
    }
}
