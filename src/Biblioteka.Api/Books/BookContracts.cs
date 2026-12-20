// Atrybuty Required i StringLength, czyli proste zasady sprawdzania danych.
using System.ComponentModel.DataAnnotations;

// Szufladka na książki i wypożyczenia.
namespace Biblioteka.Api.Books;

/// <summary>
/// Po co: dane nowej książki.
/// </summary>
/// <remarks>Gdzie i w jakim celu: wysyła je bibliotekarz, a przyjmuje <see cref="BookEndpoints"/> (wymaganie 3.12).</remarks>
/// <param name="Title">Tytuł.</param>
/// <param name="Author">Autor.</param>
public record NewBook(
    // Tytuł jest obowiązkowy i nie może być dłuższy niż 200 znaków.
    [Required(ErrorMessage = "Podaj tytuł.")]
    [StringLength(200, ErrorMessage = "Tytuł może mieć najwyżej 200 znaków.")]
    string Title,
    // Autor jest obowiązkowy i nie może być dłuższy niż 200 znaków.
    [Required(ErrorMessage = "Podaj autora.")]
    [StringLength(200, ErrorMessage = "Autor może mieć najwyżej 200 znaków.")]
    string Author);

/// <summary>
/// Po co: opis książki wysyłany do przeglądarki.
/// </summary>
/// <remarks>Gdzie i w jakim celu: odsyła go <see cref="BookEndpoints"/> i lista klientów w <see cref="Accounts.ClientEndpoints"/>.</remarks>
/// <param name="Id">Numer książki.</param>
/// <param name="Title">Tytuł.</param>
/// <param name="Author">Autor.</param>
public record BookResponse(int Id, string Title, string Author);

/// <summary>
/// Po co: numer książki, którą klient chce wypożyczyć.
/// </summary>
/// <remarks>Gdzie i w jakim celu: wysyła go klient, a przyjmuje <see cref="LoanEndpoints"/>.</remarks>
/// <param name="BookId">Numer książki.</param>
public record NewLoan(int BookId);

/// <summary>
/// Po co: opis jednego wypożyczenia.
/// </summary>
/// <remarks>Gdzie i w jakim celu: odsyła go <see cref="LoanEndpoints"/>. Numer wypożyczenia jest potrzebny przy oddawaniu.</remarks>
/// <param name="Id">Numer wypożyczenia.</param>
/// <param name="BookId">Numer książki.</param>
/// <param name="Title">Tytuł.</param>
/// <param name="Author">Autor.</param>
public record LoanResponse(int Id, int BookId, string Title, string Author);

/// <summary>
/// Po co: lista książek klienta razem z jego limitem.
/// </summary>
/// <remarks>Gdzie i w jakim celu: odsyła ją <see cref="LoanEndpoints"/>. Strona pokazuje z niej napis w rodzaju „2 z 5”.</remarks>
/// <param name="Limit">Ile książek naraz pozwala mieć status zapisany w JWT.</param>
/// <param name="Items">Wypożyczone książki.</param>
public record LoansResponse(int Limit, List<LoanResponse> Items);
