// Kody odpowiedzi, na przykład Created albo BadRequest.
using System.Net;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;

// Szufladka na testy książek i wypożyczeń.
namespace Biblioteka.Tests.Books;

/// <summary>
/// Po co: testy kolekcji książek (wymagania 3.12 i 5.1).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class BookTests : ApiTest
{
    /// <summary>Po co: na start w bibliotece jest 20 różnych książek (wymaganie 5.1).</summary>
    [Fact]
    public async Task LibraryStartsWithTwentyBooks()
    {
        // Zalogowany klient.
        var client = await App.LogInAsync(Role.Client);
        // Tytuły z listy książek.
        var titles = (await client.ReadAsync(HttpMethod.Get, "/api/books")).EnumerateArray()
            .Select(book => book.GetProperty("title").GetString()).ToList();

        // Jest ich 20.
        Assert.Equal(20, titles.Count);
        // Żaden się nie powtarza.
        Assert.Equal(20, titles.Distinct().Count());
    }

    /// <summary>Po co: bibliotekarz dodaje książkę, a klient od razu ją widzi (wymaganie 3.12).</summary>
    [Fact]
    public async Task LibrarianAddsBook()
    {
        // Zalogowany bibliotekarz.
        var librarian = await App.LogInAsync(Role.Librarian);
        // Na brzegach są przypadkowe spacje. Liczby egzemplarzy nie podajemy (wymaganie 5.2).
        var book = await librarian.ReadAsync(HttpMethod.Post, "/api/books", new { title = "  Solaris ", author = " Stanisław Lem  " });

        // Serwer przyciął spacje w tytule.
        Assert.Equal("Solaris", book.GetProperty("title").GetString());
        // Przyciął je też u autora.
        Assert.Equal("Stanisław Lem", book.GetProperty("author").GetString());
        // Nadał książce następny wolny numer.
        Assert.Equal(21, book.GetProperty("id").GetInt32());

        // Zalogowany klient ogląda kolekcję.
        var client = await App.LogInAsync(Role.Client);
        // Lista wszystkich książek.
        var books = await client.ReadAsync(HttpMethod.Get, "/api/books");
        // Nowa książka jest na końcu.
        Assert.Equal("Solaris", books.EnumerateArray().Last().GetProperty("title").GetString());
    }

    /// <summary>Po co: książka bez tytułu albo z ogromnie długim tytułem odpada.</summary>
    /// <param name="titleLength">Długość tytułu.</param>
    /// <param name="expected">Spodziewana odpowiedź.</param>
    [Theory]
    [InlineData(0, HttpStatusCode.BadRequest)]
    [InlineData(200, HttpStatusCode.Created)]
    [InlineData(201, HttpStatusCode.BadRequest)]
    public async Task TitleMustHaveReasonableLength(int titleLength, HttpStatusCode expected)
    {
        // Zalogowany bibliotekarz.
        var librarian = await App.LogInAsync(Role.Librarian);
        // Tytuł z samych liter „a”.
        var title = new string('a', titleLength);

        // Próbujemy dodać książkę.
        Assert.Equal(expected, await librarian.TryAsync(HttpMethod.Post, "/api/books", new { title, author = "Ktoś" }));
    }

    /// <summary>Po co: tytuł z samych spacji to też brak tytułu.</summary>
    [Fact]
    public async Task BlankTitleIsRejected()
    {
        // Zalogowany bibliotekarz.
        var librarian = await App.LogInAsync(Role.Librarian);
        // Trzy spacje zamiast tytułu nie przechodzą.
        Assert.Equal(HttpStatusCode.BadRequest, await librarian.TryAsync(HttpMethod.Post, "/api/books", new { title = "   ", author = "Ktoś" }));
    }
}
