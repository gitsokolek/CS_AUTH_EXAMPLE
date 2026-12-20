// Kody odpowiedzi, na przykład NoContent albo NotFound.
using System.Net;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;

// Szufladka na testy zarządzania kontami.
namespace Biblioteka.Tests.Accounts;

/// <summary>
/// Po co: testy listy klientów i zmiany ich statusu (wymagania 3.7, 3.10 i 3.11).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class ClientTests : ApiTest
{
    /// <summary>Po co: bibliotekarz widzi klientów i to, jakie książki każdy z nich ma (wymaganie 3.10).</summary>
    [Fact]
    public async Task LibrarianSeesClientsAndTheirBooks()
    {
        // Pierwszy klient.
        var ola = await App.LogInAsync(Role.Client, "ola");
        // Ola wypożycza jedną książkę.
        await ola.TryAsync(HttpMethod.Post, "/api/loans", new { bookId = 1 });
        // Drugi klient niczego nie wypożycza.
        await App.CreateAccountAsync(Role.Client, "adam");

        // Zalogowany bibliotekarz.
        var librarian = await App.LogInAsync(Role.Librarian);
        // Ogląda listę klientów.
        var clients = (await librarian.ReadAsync(HttpMethod.Get, "/api/clients")).EnumerateArray().ToList();

        // Są na niej tylko klienci, ułożeni według loginu. Nie ma admina ani bibliotekarza.
        Assert.Equal(["adam", "ola"], clients.Select(client => client.GetProperty("login").GetString()));
        // Każdy nowy klient ma status bronze.
        Assert.Equal(["bronze", "bronze"], clients.Select(client => client.GetProperty("status").GetString()));
        // Adam nie ma żadnej książki.
        Assert.Equal(0, clients[0].GetProperty("books").GetArrayLength());
        // Ola ma swoją książkę.
        Assert.Equal("Akademia pana Kleksa", clients[1].GetProperty("books")[0].GetProperty("title").GetString());
    }

    /// <summary>Po co: status klienta zmienia i admin, i bibliotekarz (wymagania 3.7 i 3.11).</summary>
    /// <param name="role">Kto zmienia status.</param>
    /// <param name="status">Nowy status.</param>
    [Theory]
    [InlineData(Role.Admin, "silver")]
    [InlineData(Role.Admin, "platinum")]
    [InlineData(Role.Librarian, "gold")]
    [InlineData(Role.Librarian, "bronze")]
    public async Task StaffChangesClientStatus(Role role, string status)
    {
        // Zakładamy konto klienta.
        await App.CreateAccountAsync(Role.Client, "ola");
        // Loguje się admin albo bibliotekarz.
        var staff = await App.LogInAsync(role);
        // Zmienia klientowi status.
        Assert.Equal(HttpStatusCode.NoContent, await staff.TryAsync(
            HttpMethod.Put, $"/api/clients/{await App.FindAccountIdAsync("ola")}/status", new { status }));

        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Pobiera listę kont.
        var accounts = await admin.ReadAsync(HttpMethod.Get, "/api/admin/accounts");
        // Klient jest na końcu listy i ma nowy status.
        Assert.Equal(status, accounts.EnumerateArray().Last().GetProperty("status").GetString());
    }

    /// <summary>Po co: status, którego nie ma, odpada.</summary>
    /// <param name="status">Zła wartość.</param>
    [Theory]
    [InlineData("diamond")]
    [InlineData(2)]
    [InlineData(null)]
    public async Task UnknownStatusIsRejected(object? status)
    {
        // Zakładamy konto klienta.
        await App.CreateAccountAsync(Role.Client, "ola");
        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);

        // Admin wysyła bezsensowny status, a serwer mówi, że w danych jest błąd.
        Assert.Equal(HttpStatusCode.BadRequest, await admin.TryAsync(
            HttpMethod.Put, $"/api/clients/{await App.FindAccountIdAsync("ola")}/status", new { status }));
    }

    /// <summary>Po co: status ma tylko klient. Pracownikowi ani nieistniejącemu kontu nie da się go nadać.</summary>
    [Fact]
    public async Task OnlyClientsHaveStatus()
    {
        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Adres zmiany statusu jego własnego konta.
        var ownPath = $"/api/clients/{await App.FindAccountIdAsync("admin")}/status";

        // Admin nie jest klientem, więc takiego klienta nie ma.
        Assert.Equal(HttpStatusCode.NotFound, await admin.TryAsync(HttpMethod.Put, ownPath, new { status = "gold" }));
        // Konta numer 999 nie ma wcale.
        Assert.Equal(HttpStatusCode.NotFound, await admin.TryAsync(HttpMethod.Put, "/api/clients/999/status", new { status = "gold" }));
    }
}
