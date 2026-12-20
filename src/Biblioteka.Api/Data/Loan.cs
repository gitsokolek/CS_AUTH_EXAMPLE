// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: jedno wypożyczenie, czyli informacja „ten klient ma teraz tę książkę”. To jeden wiersz tabeli Loans.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: <see cref="Books.LoanEndpoints"/> dodaje wiersz przy wypożyczeniu i kasuje przy oddaniu,
/// a <see cref="Accounts.ClientEndpoints"/> pokazuje te wiersze bibliotekarzowi.
/// </remarks>
public class Loan
{
    /// <summary>Numer wypożyczenia nadawany przez bazę.</summary>
    public int Id { get; set; }

    /// <summary>Numer konta klienta, który wypożyczył książkę.</summary>
    public int AccountId { get; set; }

    /// <summary>Numer wypożyczonej książki.</summary>
    public int BookId { get; set; }

    /// <summary>Sama książka. EF Core wypełnia to pole, gdy go o to poprosimy.</summary>
    public Book Book { get; set; } = null!;
}
