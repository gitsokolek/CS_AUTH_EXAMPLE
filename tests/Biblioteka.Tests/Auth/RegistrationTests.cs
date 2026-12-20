// Kody odpowiedzi, na przykład Created albo Conflict.
using System.Net;
// Role użytkowników.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;

// Szufladka na testy logowania, haseł i tokenów.
namespace Biblioteka.Tests.Auth;

/// <summary>
/// Po co: testy zakładania konta przez klienta (wymagania 3.13 i 4.2).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class RegistrationTests : ApiTest
{
    /// <summary>Adres zakładania konta.</summary>
    private const string RegisterPath = "/api/auth/client/register";

    /// <summary>Po co: nowe konto zawsze ma rolę client i status bronze, nawet gdy ktoś próbuje wpisać sobie więcej.</summary>
    [Fact]
    public async Task NewAccountIsAlwaysBronzeClient()
    {
        // Ktoś, kto nie ma jeszcze konta.
        var visitor = App.CreateVisitor(Role.Client);
        // Dopisuje rolę i status, o które nikt nie pytał.
        var account = await visitor.ReadAsync(HttpMethod.Post, RegisterPath,
            new { login = "spryciarz", password = TestApp.Password, role = "admin", status = "platinum" });

        // Konto powstało.
        Assert.Equal("spryciarz", account.GetProperty("login").GetString());
        // Serwer zignorował dopisaną rolę.
        Assert.Equal("client", account.GetProperty("role").GetString());
        // Zignorował też dopisany status.
        Assert.Equal("bronze", account.GetProperty("status").GetString());
        // W odpowiedzi nie ma hasła ani skrótu.
        Assert.Equal(["id", "login", "role", "status"], account.EnumerateObject().Select(property => property.Name));
        // Można się zalogować.
        Assert.Equal(HttpStatusCode.OK, await visitor.LogInAsync("spryciarz", TestApp.Password));
    }

    /// <summary>Po co: „Ola” i „ola” to ten sam login, więc drugi raz nie da się go zająć.</summary>
    [Fact]
    public async Task LoginMustBeUniqueRegardlessOfLetterCase()
    {
        // Pierwsze konto.
        await App.CreateAccountAsync(Role.Client, "Ola");
        // Ktoś inny wybiera prawie taki sam login.
        var visitor = App.CreateVisitor(Role.Client);

        // Drugie konto z tym samym loginem, ale małymi literami.
        Assert.Equal(HttpStatusCode.Conflict, await visitor.TryAsync(HttpMethod.Post, RegisterPath, new { login = "ola", password = TestApp.Password }));
        // Przy logowaniu wielkość liter też nie ma znaczenia.
        Assert.Equal(HttpStatusCode.OK, await visitor.LogInAsync("OLA", TestApp.Password));
    }

    /// <summary>Po co: gdy wiele osób naraz wybierze ten sam login, konto dostanie tylko jedna.</summary>
    [Fact]
    public async Task ParallelRegistrationsCreateOneAccount()
    {
        // Cztery osoby. Lista powstaje od razu, żeby wszyscy korzystali z tego samego programu.
        var visitors = Enumerable.Range(0, 4).Select(_ => App.CreateVisitor(Role.Client)).ToList();
        // Dłuższa przerwa między sprawdzeniem loginu a zapisem. Gdyby dało się w nią wcisnąć, test to wykryje.
        App.Reads.Delay = TimeSpan.FromMilliseconds(100);

        // Wszyscy wysyłają to samo w tej samej chwili.
        var answers = await Task.WhenAll(visitors.Select(visitor => Task.Run(() =>
            visitor.TryAsync(HttpMethod.Post, RegisterPath, new { login = "ola", password = TestApp.Password }))));

        // Jedna odpowiedź to „utworzono”.
        Assert.Single(answers, HttpStatusCode.Created);
        // Pozostałe trzy to „zajęte”.
        Assert.Equal(3, answers.Count(answer => answer == HttpStatusCode.Conflict));
    }

    /// <summary>Po co: dziwne loginy odpadają.</summary>
    /// <param name="login">Login, którego serwer nie powinien przyjąć.</param>
    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("ola ma kota")]
    [InlineData("żółw")]
    [InlineData("<script>")]
    [InlineData("login-ktory-ma-az-31-znakow-ojj")]
    public async Task StrangeLoginIsRejected(string login)
    {
        // Próbujemy założyć konto.
        var answer = await App.CreateVisitor(Role.Client).ReadAsync(HttpMethod.Post, RegisterPath, new { login, password = TestApp.Password });

        // Serwer mówi, że w danych jest błąd.
        Assert.Equal(400, answer.GetProperty("status").GetInt32());
        // Wskazuje też, które pole poprawić.
        Assert.True(answer.GetProperty("errors").TryGetProperty("Login", out _));
    }
}
