// Kody odpowiedzi, na przykład Unauthorized albo Forbidden.
using System.Net;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;
// Lista metod HTTP, które przyjmuje adres.
using Microsoft.AspNetCore.Routing;
// Wyciąganie części programu, na przykład listy adresów.
using Microsoft.Extensions.DependencyInjection;

// Szufladka na testy ustawień serwera i zabezpieczeń.
namespace Biblioteka.Tests.Hosting;

/// <summary>
/// Po co: sprawdza, która rola może wejść pod który adres. Pilnuje też, żeby nikt nie zapomniał o żadnym adresie (OWASP A01).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class AccessTests : ApiTest
{
    /// <summary>Adresy otwarte dla każdego, bo służą do logowania.</summary>
    public static IReadOnlyList<string> OpenAddresses { get; } =
    [
        // Trzy zestawy logowania, po jednym dla każdej roli, i zakładanie konta klienta.
        "POST /api/auth/admin/login", "POST /api/auth/admin/refresh", "POST /api/auth/admin/logout",
        "POST /api/auth/librarian/login", "POST /api/auth/librarian/refresh", "POST /api/auth/librarian/logout",
        "POST /api/auth/client/login", "POST /api/auth/client/refresh", "POST /api/auth/client/logout",
        "POST /api/auth/client/register"
    ];

    /// <summary>Adresy chronione: metoda, adres i role, które mogą wejść.</summary>
    public static TheoryData<string, string, Role[]> ProtectedAddresses { get; } = new()
    {
        // Własne hasło zmienia każdy zalogowany.
        { "PUT", "/api/account/password", [Role.Admin, Role.Librarian, Role.Client] },
        // Kontami zarządza tylko admin.
        { "GET", "/api/admin/accounts", [Role.Admin] },
        { "POST", "/api/admin/admins", [Role.Admin] },
        { "POST", "/api/admin/librarians", [Role.Admin] },
        { "DELETE", "/api/admin/accounts/{id:int}", [Role.Admin] },
        { "PUT", "/api/admin/accounts/{id:int}/password", [Role.Admin] },
        // Klientów ogląda bibliotekarz, a status zmienia też admin.
        { "GET", "/api/clients", [Role.Librarian] },
        { "PUT", "/api/clients/{id:int}/status", [Role.Admin, Role.Librarian] },
        // Książki ogląda klient i bibliotekarz, a dodaje tylko bibliotekarz.
        { "GET", "/api/books", [Role.Client, Role.Librarian] },
        { "POST", "/api/books", [Role.Librarian] },
        // Wypożycza i oddaje tylko klient.
        { "GET", "/api/loans/", [Role.Client] },
        { "POST", "/api/loans/", [Role.Client] },
        { "DELETE", "/api/loans/{id:int}", [Role.Client] }
    };

    /// <summary>Wszystkie adresy z obu list. Porównują z nimi kolekcje Postmana i spec-kit testy z folderu Project.</summary>
    public static IEnumerable<string> AllAddresses => OpenAddresses.Concat(ProtectedAddresses.Select(row => $"{row.Data.Item1} {row.Data.Item2}"));

    /// <summary>Po co: pod chroniony adres wchodzi tylko właściwa rola.</summary>
    /// <param name="method">Metoda HTTP.</param>
    /// <param name="address">Adres z miejscem na numer.</param>
    /// <param name="allowed">Role, które mogą wejść.</param>
    [Theory]
    [MemberData(nameof(ProtectedAddresses))]
    public async Task OnlyChosenRolesMayEnter(string method, string address, Role[] allowed)
    {
        // Wstawiamy numer, którego nie ma, żeby niczego naprawdę nie zmienić.
        var path = address.Replace("{id:int}", "999");

        // Bez JWT nie wejdzie nikt.
        Assert.Equal(HttpStatusCode.Unauthorized, await App.CreateVisitor(Role.Client).TryAsync(new HttpMethod(method), path, new { }));

        // Sprawdzamy każdą rolę.
        foreach (var role in Enum.GetValues<Role>())
        {
            // Zalogowany użytkownik tej roli.
            var user = await App.LogInAsync(role);
            // Wysyła puste dane.
            var status = await user.TryAsync(new HttpMethod(method), path, new { });

            // Kod 403 ma dostać dokładnie ten, kogo nie ma na liście.
            Assert.Equal(!allowed.Contains(role), status == HttpStatusCode.Forbidden);
            // Nikt z ważnym JWT nie dostaje kodu 401.
            Assert.NotEqual(HttpStatusCode.Unauthorized, status);
        }
    }

    /// <summary>Po co: na listach powyżej jest każdy adres programu. Nowy adres bez decyzji, kto może wejść, zatrzyma ten test.</summary>
    [Fact]
    public void EveryAddressIsOnTheList()
    {
        // Prawdziwa lista adresów działającego programu.
        var actual = App.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            // Zapisujemy każdy jako „metoda i adres”.
            .Select(endpoint => $"{endpoint.Metadata.GetRequiredMetadata<HttpMethodMetadata>().HttpMethods.Single()} {endpoint.RoutePattern.RawText}");

        // Adresy programu i adresy z tego testu muszą być takie same.
        Assert.Equal(AllAddresses.Order(), actual.Order());
    }

    /// <summary>Po co: nieznany adres jest zamknięty dla niezalogowanych, a zalogowany dowiaduje się, że nic tam nie ma.</summary>
    [Fact]
    public async Task UnknownAddressIsClosedByDefault()
    {
        // Gość dowiaduje się tylko, że trzeba się zalogować.
        Assert.Equal(HttpStatusCode.Unauthorized, await App.CreateVisitor(Role.Client).TryAsync(HttpMethod.Get, "/api/tajne"));
        // Admin dowiaduje się, że nic tam nie ma.
        Assert.Equal(HttpStatusCode.NotFound, await (await App.LogInAsync(Role.Admin)).TryAsync(HttpMethod.Get, "/api/tajne"));
    }
}
