// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: jedna książka z kolekcji. To jeden wiersz tabeli Books.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: listę książek pokazuje i uzupełnia <see cref="Books.BookEndpoints"/>,
/// a wypożycza je <see cref="Books.LoanEndpoints"/>. Nie liczymy egzemplarzy (wymaganie 5.2).
/// </remarks>
public class Book
{
    /// <summary>Numer książki nadawany przez bazę.</summary>
    public int Id { get; set; }

    /// <summary>Tytuł książki.</summary>
    public required string Title { get; set; }

    /// <summary>Autor książki.</summary>
    public required string Author { get; set; }
}
