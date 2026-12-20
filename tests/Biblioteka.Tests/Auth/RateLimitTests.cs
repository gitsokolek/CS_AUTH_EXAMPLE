// Kody odpowiedzi, na przykład TooManyRequests.
using System.Net;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;

// Szufladka na testy logowania, haseł i tokenów.
namespace Biblioteka.Tests.Auth;

/// <summary>
/// Po co: test ograniczenia liczby prób logowania.
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia go okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class RateLimitTests
{
    /// <summary>Po co: po kilku próbach serwer mówi „poczekaj”, i to na każdym adresie, na którym podaje się hasło.</summary>
    /// <param name="method">Metoda HTTP.</param>
    /// <param name="path">Adres, na którym podaje się hasło.</param>
    [Theory]
    [InlineData("POST", "/api/auth/admin/login")]
    [InlineData("POST", "/api/auth/librarian/login")]
    [InlineData("POST", "/api/auth/client/login")]
    [InlineData("POST", "/api/auth/client/register")]
    [InlineData("PUT", "/api/account/password")]
    public async Task TooManyAttemptsAreStopped(string method, string path)
    {
        // Program, który pozwala na trzy próby w minucie.
        await using var app = new TestApp { Settings = { ["LoginAttemptsPerMinute"] = "3" } };

        // Pierwsza próba to udane logowanie.
        var user = await app.LogInAsync(Role.Admin);
        // Druga próba to puste dane.
        await user.TryAsync(new HttpMethod(method), path, new { });
        // Trzecia też.
        await user.TryAsync(new HttpMethod(method), path, new { });

        // Czwarta próba.
        using var response = await user.SendAsync(new HttpMethod(method), path, new { });
        // Tej serwer już nie przyjmuje.
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        // Serwer mówi, ile sekund poczekać: nie więcej niż minutę.
        Assert.InRange(response.Headers.RetryAfter!.Delta!.Value.TotalSeconds, 1, 60);
    }
}
