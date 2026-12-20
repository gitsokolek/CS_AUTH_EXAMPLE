// Kody odpowiedzi, na przykład OK albo Unauthorized.
using System.Net;
// Role użytkowników i baza danych.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;
// Wyciąganie części programu, na przykład bazy.
using Microsoft.Extensions.DependencyInjection;

// Szufladka na testy logowania, haseł i tokenów.
namespace Biblioteka.Tests.Auth;

/// <summary>
/// Po co: testy wymiany refresh tokena na nowy JWT. To najważniejsza część tego projektu (wymaganie 4.4).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class RefreshTests : ApiTest
{
    /// <summary>Po co: gdy JWT straci ważność, refresh token daje nowy, bez pytania o hasło.</summary>
    [Fact]
    public async Task ExpiredJwtCanBeRefreshed()
    {
        // Zalogowany klient.
        var client = await App.LogInAsync(Role.Client);
        // Zapamiętujemy pierwsze tokeny.
        var (firstJwt, firstRefreshToken) = (client.AccessToken, client.RefreshToken);

        // Mija 15 sekund.
        App.Clock.Advance(TimeSpan.FromSeconds(15));
        // JWT przestaje działać.
        Assert.Equal(HttpStatusCode.Unauthorized, await client.TryAsync(HttpMethod.Get, "/api/loans"));

        // Odświeżamy.
        Assert.Equal(HttpStatusCode.OK, await client.RefreshAsync());

        // JWT jest nowy.
        Assert.NotEqual(firstJwt, client.AccessToken);
        // Refresh token też jest nowy.
        Assert.NotEqual(firstRefreshToken, client.RefreshToken);
        // Nowy JWT działa.
        Assert.Equal(HttpStatusCode.OK, await client.TryAsync(HttpMethod.Get, "/api/loans"));
    }

    /// <summary>Po co: zmiana statusu działa dopiero po odświeżeniu JWT. Na tym polega to demo (wymaganie 4.5).</summary>
    [Fact]
    public async Task NewStatusArrivesWithTheNextJwt()
    {
        // Nowy klient ma status bronze.
        var client = await App.LogInAsync(Role.Client, "ola");
        // Jego limit to 3 książki.
        Assert.Equal(3, await ReadLimitAsync(client));

        // Zalogowany admin.
        var admin = await App.LogInAsync(Role.Admin);
        // Zmienia klientowi status na gold.
        await admin.SendAsync(HttpMethod.Put, $"/api/clients/{await App.FindAccountIdAsync("ola")}/status", new { status = "gold" });

        // Stary JWT nadal mówi bronze.
        Assert.Equal(3, await ReadLimitAsync(client));

        // Klient odświeża JWT.
        await client.RefreshAsync();
        // Nowy JWT mówi już gold, czyli 10 książek.
        Assert.Equal(10, await ReadLimitAsync(client));
    }

    /// <summary>Po co: drugie użycie tego samego refresh tokena oznacza kradzież, więc kończy całą sesję.</summary>
    [Fact]
    public async Task StolenRefreshTokenEndsTheSession()
    {
        // Zalogowana osoba.
        var owner = await App.LogInAsync(Role.Client);
        // Złodziej ma własną „przeglądarkę”.
        var thief = App.CreateVisitor(Role.Client);
        // Kopiuje do niej refresh token tej osoby.
        thief.RefreshToken = owner.RefreshToken;

        // Właściciel odświeża pierwszy, więc skopiowany token jest już zużyty.
        Assert.Equal(HttpStatusCode.OK, await owner.RefreshAsync());

        // Złodziej nic nie dostaje.
        Assert.Equal(HttpStatusCode.Unauthorized, await thief.RefreshAsync());
        // Właściciel też musi zalogować się od nowa, bo serwer nie wie, kto z nich jest prawdziwy.
        Assert.Equal(HttpStatusCode.Unauthorized, await owner.TryAsync(HttpMethod.Get, "/api/loans"));
        // Nie pomoże mu też nowy refresh token.
        Assert.Equal(HttpStatusCode.Unauthorized, await owner.RefreshAsync());
    }

    /// <summary>Po co: gdy wiele żądań przyjdzie naraz z tym samym tokenem, uda się tylko jednemu.</summary>
    [Fact]
    public async Task ParallelRefreshesSucceedOnlyOnce()
    {
        // Właściciel tokena.
        var owner = await App.LogInAsync(Role.Client);
        // Cztery kopie „przeglądarki” właściciela.
        var copies = Enumerable.Range(0, 4).Select(_ =>
        {
            // Nowa, pusta „przeglądarka”.
            var copy = App.CreateVisitor(Role.Client);
            // Wkładamy do niej ten sam refresh token.
            copy.RefreshToken = owner.RefreshToken;
            // Kopia gotowa.
            return copy;
        }).ToList();

        // Dłuższa przerwa między znalezieniem sesji a wymianą tokena.
        App.Reads.Delay = TimeSpan.FromMilliseconds(100);
        // Wszystkie odświeżają w tej samej chwili.
        var answers = await Task.WhenAll(copies.Select(copy => Task.Run(copy.RefreshAsync)));

        // Dokładnie jedna odpowiedź to sukces.
        Assert.Single(answers, HttpStatusCode.OK);
    }

    /// <summary>Po co: sesja trwa najwyżej 30 minut, nawet gdy ktoś ciągle odświeża JWT.</summary>
    [Fact]
    public async Task SessionEndsAfterThirtyMinutes()
    {
        // Logujemy się.
        var client = await App.LogInAsync(Role.Client);

        // Mija 15 minut.
        App.Clock.Advance(TimeSpan.FromMinutes(15));
        // Odświeżanie działa.
        Assert.Equal(HttpStatusCode.OK, await client.RefreshAsync());
        // Mija kolejne 14 minut.
        App.Clock.Advance(TimeSpan.FromMinutes(14));
        // Odświeżanie nadal działa.
        Assert.Equal(HttpStatusCode.OK, await client.RefreshAsync());

        // Mija trzydziesta minuta od zalogowania.
        App.Clock.Advance(TimeSpan.FromMinutes(1));
        // Trzeba podać hasło.
        Assert.Equal(HttpStatusCode.Unauthorized, await client.RefreshAsync());
    }

    /// <summary>Po co: refresh token klienta nie działa na adresie dla admina.</summary>
    [Fact]
    public async Task RefreshTokenWorksOnlyForItsRole()
    {
        // Klient z ważnym tokenem.
        var client = await App.LogInAsync(Role.Client);
        // Ta sama osoba otwiera stronę admina.
        var pretender = App.CreateVisitor(Role.Admin);
        // Przekłada swój token do ciasteczka admina.
        pretender.RefreshToken = client.RefreshToken;

        // Nic z tego.
        Assert.Equal(HttpStatusCode.Unauthorized, await pretender.RefreshAsync());
        // A właścicielowi nic to nie szkodzi.
        Assert.Equal(HttpStatusCode.OK, await client.RefreshAsync());
    }

    /// <summary>Po co: zepsuty refresh token to zwykła odmowa, a nie awaria programu.</summary>
    /// <param name="garbage">Zepsuta treść ciasteczka.</param>
    [Theory]
    [InlineData("cokolwiek")]
    [InlineData("bez.sensu")]
    [InlineData("00000000000000000000000000000000.AAAA")]
    public async Task BrokenRefreshTokenIsRejected(string garbage)
    {
        // Ktoś, kto się nie logował.
        var visitor = App.CreateVisitor(Role.Client);
        // Ma w ciasteczku bezsensowny tekst.
        visitor.RefreshToken = garbage;

        // Dostaje grzeczną odmowę.
        Assert.Equal(HttpStatusCode.Unauthorized, await visitor.RefreshAsync());
    }

    /// <summary>Po co: cudza strona nie może odświeżyć ani zakończyć sesji w imieniu użytkownika (atak CSRF).</summary>
    /// <param name="action">Końcówka adresu.</param>
    /// <param name="expectedFromOurPage">Odpowiedź, gdy żądanie wysyła nasza strona.</param>
    [Theory]
    [InlineData("/refresh", HttpStatusCode.OK)]
    [InlineData("/logout", HttpStatusCode.NoContent)]
    public async Task ForeignSiteIsBlocked(string action, HttpStatusCode expectedFromOurPage)
    {
        // Zalogowana osoba.
        var client = await App.LogInAsync(Role.Client);

        // Cudza strona wysyła żądanie. Przeglądarka sama dopisuje, skąd ono pochodzi.
        using var foreign = await client.SendAsync(HttpMethod.Post, client.AuthPath + action, null,
            ("Sec-Fetch-Site", "cross-site"), ("Origin", "https://zla-strona.example"));
        // To samo robi nasza strona.
        using var own = await client.SendAsync(HttpMethod.Post, client.AuthPath + action, null,
            ("Sec-Fetch-Site", "same-origin"), ("Origin", "https://localhost"));

        // Cudza strona dostaje odmowę.
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        // Nasza działa, więc próba ataku niczego nie zepsuła.
        Assert.Equal(expectedFromOurPage, own.StatusCode);
    }

    /// <summary>Po co: w bazie nie ma refresh tokena, jest tylko jego skrót.</summary>
    [Fact]
    public async Task DatabaseKeepsOnlyTheHash()
    {
        // Logujemy się.
        var client = await App.LogInAsync(Role.Client);

        // Otwieramy sobie drzwi prosto do bazy.
        await using var scope = App.Services.CreateAsyncScope();
        // Jest w niej jedna sesja.
        var session = await scope.ServiceProvider.GetRequiredService<LibraryDb>().Sessions.SingleAsync(TestContext.Current.CancellationToken);

        // Skrót SHA-256 ma 64 znaki.
        Assert.Equal(64, session.RefreshTokenHash.Length);
        // Nie ma w nim tajnej części tokena.
        Assert.DoesNotContain(client.RefreshToken.Split('.')[1], session.RefreshTokenHash);
    }

    /// <summary>
    /// Po co: odczytuje limit książek zalogowanego klienta.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: po limicie poznajemy, jaki status jest w JWT.</remarks>
    /// <param name="client">Zalogowany klient.</param>
    /// <returns>Limit.</returns>
    private static async Task<int> ReadLimitAsync(ApiUser client) =>
        // Limit jest w odpowiedzi razem z listą wypożyczeń.
        (await client.ReadAsync(HttpMethod.Get, "/api/loans")).GetProperty("limit").GetInt32();
}
