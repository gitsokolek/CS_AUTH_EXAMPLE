// Kody odpowiedzi, na przykład Created albo Conflict.
using System.Net;
// Limity książek.
using Biblioteka.Api.Books;
// Role i statusy.
using Biblioteka.Api.Data;
// Metoda ToApiName, która zamienia na przykład ClientStatus.Gold na tekst „gold”.
using Biblioteka.Api.Hosting;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;

// Szufladka na testy książek i wypożyczeń.
namespace Biblioteka.Tests.Books;

/// <summary>
/// Po co: testy wypożyczania, oddawania i limitów (wymagania 3.14, 3.15, 3.16 i 5.3).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class LoanTests : ApiTest
{
    /// <summary>Adres wypożyczeń.</summary>
    private const string LoansPath = "/api/loans";

    /// <summary>Po co: klient wypożycza książkę, widzi ją u siebie i oddaje, bez pomocy bibliotekarza (wymagania 3.14 i 3.15).</summary>
    [Fact]
    public async Task ClientBorrowsAndReturnsBook()
    {
        // Zalogowany klient.
        var client = await App.LogInAsync(Role.Client);
        // Wypożycza książkę numer 1.
        var loan = await client.ReadAsync(HttpMethod.Post, LoansPath, new { bookId = 1 });

        // Lista jego książek.
        var items = (await client.ReadAsync(HttpMethod.Get, LoansPath)).GetProperty("items");
        // Jest na niej tytuł wypożyczonej książki.
        Assert.Equal("Akademia pana Kleksa", items[0].GetProperty("title").GetString());
        // Jest też autor.
        Assert.Equal("Jan Brzechwa", items[0].GetProperty("author").GetString());
        // I numer książki.
        Assert.Equal(1, items[0].GetProperty("bookId").GetInt32());

        // Klient oddaje książkę.
        Assert.Equal(HttpStatusCode.NoContent, await client.TryAsync(HttpMethod.Delete, $"{LoansPath}/{loan.GetProperty("id").GetInt32()}"));
        // Lista jest pusta.
        Assert.Equal(0, await CountAsync(client));
    }

    /// <summary>Po co: status decyduje o limicie: bronze 3, silver 5, gold 10, platinum 15 (wymaganie 5.3).</summary>
    /// <param name="status">Status klienta.</param>
    /// <param name="limit">Spodziewany limit.</param>
    [Theory]
    [InlineData(ClientStatus.Bronze, 3)]
    [InlineData(ClientStatus.Silver, 5)]
    [InlineData(ClientStatus.Gold, 10)]
    [InlineData(ClientStatus.Platinum, 15)]
    public async Task StatusDecidesHowManyBooksFit(ClientStatus status, int limit)
    {
        // Klient z wybranym statusem.
        var client = await LogInWithStatusAsync(status);

        // Tyle książek, ile wynosi limit, wypożyczy bez problemu.
        for (var bookId = 1; bookId <= limit; bookId++)
        {
            // Jedna książka.
            Assert.Equal(HttpStatusCode.Created, await BorrowAsync(client, bookId));
        }

        // Następna już się nie zmieści.
        Assert.Equal(HttpStatusCode.Conflict, await BorrowAsync(client, limit + 1));
        // Klient ma dokładnie tyle książek, ile pozwala limit.
        Assert.Equal(limit, await CountAsync(client));
    }

    /// <summary>Po co: nieznany status to błąd w programie, a nie „jakiś” limit.</summary>
    [Fact]
    public void UnknownStatusHasNoLimit() =>
        // Takiej wartości nie ma na liście statusów.
        Assert.Throws<ArgumentOutOfRangeException>(() => LoanLimits.For((ClientStatus)99));

    /// <summary>Po co: po obniżeniu statusu książki zostają, ale nowych nie można wypożyczać.</summary>
    [Fact]
    public async Task LowerStatusKeepsBooksButBlocksNewOnes()
    {
        // Klient ze statusem silver.
        var client = await LogInWithStatusAsync(ClientStatus.Silver);
        // Wypożycza 5 książek, czyli tyle, ile mu wolno.
        for (var bookId = 1; bookId <= 5; bookId++)
        {
            // Jedna książka.
            await BorrowAsync(client, bookId);
        }

        // Ktoś obniża mu status do bronze.
        await SetStatusAsync(ClientStatus.Bronze);
        // JWT się odświeża.
        await client.RefreshAsync();

        // Nadal ma 5 książek.
        Assert.Equal(5, await CountAsync(client));
        // Szóstej nie dostanie.
        Assert.Equal(HttpStatusCode.Conflict, await BorrowAsync(client, 6));
    }

    /// <summary>Po co: szybkie klikanie nie pomoże przekroczyć limitu.</summary>
    [Fact]
    public async Task ParallelLoansDoNotExceedTheLimit()
    {
        // Klient bronze, czyli z limitem 3.
        var client = await App.LogInAsync(Role.Client);
        // Dłuższa przerwa między policzeniem książek a zapisaniem nowej.
        App.Reads.Delay = TimeSpan.FromMilliseconds(100);
        // Prosi o pięć książek w tej samej chwili.
        var answers = await Task.WhenAll(Enumerable.Range(1, 5).Select(bookId => Task.Run(() => BorrowAsync(client, bookId))));

        // Serwer zgadza się dokładnie trzy razy.
        Assert.Equal(3, answers.Count(answer => answer == HttpStatusCode.Created));
        // Klient ma u siebie trzy książki.
        Assert.Equal(3, await CountAsync(client));
    }

    /// <summary>Po co: tej samej książki nie da się wypożyczyć drugi raz.</summary>
    [Fact]
    public async Task SameBookCannotBeBorrowedTwice()
    {
        // Zalogowany klient.
        var client = await App.LogInAsync(Role.Client);
        // Pierwszy raz się udaje.
        Assert.Equal(HttpStatusCode.Created, await BorrowAsync(client, 1));
        // Drugi już nie.
        Assert.Equal(HttpStatusCode.Conflict, await BorrowAsync(client, 1));
    }

    /// <summary>Po co: liczby egzemplarzy nie sprawdzamy, więc tę samą książkę może mieć wielu klientów (wymaganie 5.2).</summary>
    [Fact]
    public async Task ManyClientsMayHaveTheSameBook()
    {
        // Pierwszy klient.
        var ola = await App.LogInAsync(Role.Client, "ola");
        // Drugi klient.
        var adam = await App.LogInAsync(Role.Client, "adam");

        // Ola dostaje książkę numer 1.
        Assert.Equal(HttpStatusCode.Created, await BorrowAsync(ola, 1));
        // Adam dostaje tę samą.
        Assert.Equal(HttpStatusCode.Created, await BorrowAsync(adam, 1));
    }

    /// <summary>Po co: książki, której nie ma, nie da się wypożyczyć.</summary>
    [Fact]
    public async Task UnknownBookIsNotFound()
    {
        // Zalogowany klient.
        var client = await App.LogInAsync(Role.Client);
        // Książka numer 999 nie istnieje.
        Assert.Equal(HttpStatusCode.NotFound, await BorrowAsync(client, 999));
    }

    /// <summary>Po co: cudzych wypożyczeń nie da się ani zobaczyć, ani oddać (OWASP API1).</summary>
    [Fact]
    public async Task ForeignLoanIsOutOfReach()
    {
        // Pierwszy klient.
        var ola = await App.LogInAsync(Role.Client, "ola");
        // Drugi klient.
        var adam = await App.LogInAsync(Role.Client, "adam");
        // Ola wypożycza książkę. Załóżmy, że Adam zna numer jej wypożyczenia.
        var loan = await ola.ReadAsync(HttpMethod.Post, LoansPath, new { bookId = 1 });

        // Adam nie widzi książki Oli.
        Assert.Equal(0, await CountAsync(adam));
        // Nie może jej też oddać.
        Assert.Equal(HttpStatusCode.NotFound, await adam.TryAsync(HttpMethod.Delete, $"{LoansPath}/{loan.GetProperty("id").GetInt32()}"));
        // Ola nadal ją ma.
        Assert.Equal(1, await CountAsync(ola));
    }

    /// <summary>
    /// Po co: loguje klienta, który ma podany status.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy limitów.</remarks>
    /// <param name="status">Status.</param>
    /// <returns>Zalogowany klient z aktualnym statusem w JWT.</returns>
    private async Task<ApiUser> LogInWithStatusAsync(ClientStatus status)
    {
        // Nowy klient zaczyna od statusu bronze.
        var client = await App.LogInAsync(Role.Client);

        // Admin zmienia status.
        await SetStatusAsync(status);
        // Odświeżenie przynosi go w nowym JWT.
        await client.RefreshAsync();
        // Klient gotowy.
        return client;
    }

    /// <summary>
    /// Po co: zmienia status jedynego klienta w teście.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy limitów.</remarks>
    /// <param name="status">Nowy status.</param>
    /// <returns>Zadanie, które kończy się po zmianie.</returns>
    private async Task SetStatusAsync(ClientStatus status)
    {
        // Status zmienia admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Login klienta jest taki sam jak nazwa roli.
        var path = $"/api/clients/{await App.FindAccountIdAsync(nameof(Role.Client))}/status";
        // Zmiana musi się udać, bo bez niej dalsza część testu nie ma sensu.
        Assert.Equal(HttpStatusCode.NoContent, await admin.TryAsync(HttpMethod.Put, path, new { status = status.ToApiName() }));
    }

    /// <summary>
    /// Po co: wypożycza jedną książkę.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: skraca zapis w testach.</remarks>
    /// <param name="client">Kto wypożycza.</param>
    /// <param name="bookId">Numer książki.</param>
    /// <returns>Kod odpowiedzi.</returns>
    private static Task<HttpStatusCode> BorrowAsync(ApiUser client, int bookId) =>
        // To samo żądanie wysyła przycisk „Wypożycz”.
        client.TryAsync(HttpMethod.Post, LoansPath, new { bookId });

    /// <summary>
    /// Po co: liczy książki, które klient ma u siebie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: skraca zapis w testach.</remarks>
    /// <param name="client">Czyje książki liczymy.</param>
    /// <returns>Liczba książek.</returns>
    private static async Task<int> CountAsync(ApiUser client) =>
        // Długość listy z odpowiedzi.
        (await client.ReadAsync(HttpMethod.Get, LoansPath)).GetProperty("items").GetArrayLength();
}
