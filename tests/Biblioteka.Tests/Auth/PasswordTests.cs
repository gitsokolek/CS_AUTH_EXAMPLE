// Odczytywanie liczb zapisanych w bajtach.
using System.Buffers.Binary;
// Kody odpowiedzi, na przykład OK albo Unauthorized.
using System.Net;
// Hasła i zasada trudnego hasła.
using Biblioteka.Api.Auth;
// Konta i role.
using Biblioteka.Api.Data;
// Uruchamianie programu w teście i użytkownik z „przeglądarką”.
using Biblioteka.Tests.Tools;
// Liczenie skrótów haseł.
using Microsoft.AspNetCore.Identity;
// Klasa Options, która pakuje ustawienia.
using Microsoft.Extensions.Options;

// Szufladka na testy logowania, haseł i tokenów.
namespace Biblioteka.Tests.Auth;

/// <summary>
/// Po co: testy haseł: ich siły, skrótów i zmiany własnego hasła.
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test.</remarks>
public sealed class PasswordTests : ApiTest
{
    /// <summary>Adres zmiany własnego hasła.</summary>
    private const string OwnPasswordPath = "/api/account/password";

    /// <summary>Nowe hasło używane w testach.</summary>
    private const string NewPassword = "srebrny-rower-9";

    /// <summary>Po co: każdy może zmienić swoje hasło, a wtedy kończą się wszystkie jego sesje (wymaganie 3.9).</summary>
    /// <param name="role">Rola osoby, która zmienia hasło.</param>
    [Theory]
    [InlineData(Role.Admin)]
    [InlineData(Role.Librarian)]
    [InlineData(Role.Client)]
    public async Task OwnPasswordCanBeChanged(Role role)
    {
        // Ktoś loguje się na jednym komputerze.
        var user = await App.LogInAsync(role, "jan");
        // Ta sama osoba ma drugi komputer.
        var otherComputer = App.CreateVisitor(role);
        // Loguje się także na nim.
        await otherComputer.LogInAsync("jan", TestApp.Password);

        // Zmienia hasło.
        Assert.Equal(HttpStatusCode.NoContent,
            await user.TryAsync(HttpMethod.Put, OwnPasswordPath, new { currentPassword = TestApp.Password, password = NewPassword }));

        // JWT z pierwszego komputera nie działa.
        Assert.Equal(HttpStatusCode.Unauthorized, await user.TryAsync(HttpMethod.Put, OwnPasswordPath, new { }));
        // Refresh token z drugiego też nie.
        Assert.Equal(HttpStatusCode.Unauthorized, await otherComputer.RefreshAsync());
        // Stare hasło nie działa.
        Assert.Equal(HttpStatusCode.Unauthorized, await user.LogInAsync("jan", TestApp.Password));
        // Nowe działa.
        Assert.Equal(HttpStatusCode.OK, await user.LogInAsync("jan", NewPassword));
    }

    /// <summary>Po co: bez znajomości starego hasła nie da się ustawić nowego.</summary>
    [Fact]
    public async Task WrongCurrentPasswordChangesNothing()
    {
        // Zalogowany klient.
        var client = await App.LogInAsync(Role.Client, "ola");
        // Podaje złe stare hasło.
        Assert.Equal(HttpStatusCode.BadRequest,
            await client.TryAsync(HttpMethod.Put, OwnPasswordPath, new { currentPassword = "nie-pamietam", password = NewPassword }));

        // Sesja trwa dalej.
        Assert.Equal(HttpStatusCode.OK, await client.TryAsync(HttpMethod.Get, "/api/loans"));
        // Dotychczasowe hasło nadal działa.
        Assert.Equal(HttpStatusCode.OK, await client.LogInAsync("ola", TestApp.Password));
    }

    /// <summary>Po co: hasła łatwe do zgadnięcia odpadają, a dobre przechodzą.</summary>
    /// <param name="login">Login wpisany razem z hasłem.</param>
    /// <param name="password">Hasło do oceny.</param>
    /// <param name="accepted">Czy serwer powinien je przyjąć.</param>
    [Theory]
    // Za krótkie.
    [InlineData("ola", "x7#kQ2!", false)]
    // Bardzo popularne.
    [InlineData("ola", "password", false)]
    [InlineData("ola", "12345678", false)]
    [InlineData("ola", "qwertyuiop", false)]
    // Związane z naszym programem.
    [InlineData("ola", "biblioteka", false)]
    [InlineData("ola", "bibliotekarz1", false)]
    // Podobne do loginu.
    [InlineData("krasnoludek", "krasnoludek1", false)]
    // Ocenie podlegają tylko 32 pierwsze znaki, a tutaj to same litery „a”. Ocena bardzo długiego hasła zajęłaby serwer na kilka sekund.
    [InlineData("ola", "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaazielony-parasol-7", false)]
    // Trzy przypadkowe słowa, także po polsku i ze spacjami.
    [InlineData("ola", "zielony-parasol-7", true)]
    [InlineData("ola", "żółta łódka śpi", true)]
    public async Task EasyPasswordsAreRejected(string login, string password, bool accepted)
    {
        // Próbujemy założyć konto z tym hasłem.
        var status = await App.CreateVisitor(Role.Client).TryAsync(HttpMethod.Post, "/api/auth/client/register", new { login, password });

        // Konto powstaje tylko z dobrym hasłem.
        Assert.Equal(accepted ? HttpStatusCode.Created : HttpStatusCode.BadRequest, status);
    }

    /// <summary>Po co: hasło może mieć 128 znaków, ale nie więcej.</summary>
    /// <param name="length">Długość hasła.</param>
    /// <param name="expected">Spodziewana odpowiedź.</param>
    [Theory]
    [InlineData(StrongPasswordAttribute.MaxLength, HttpStatusCode.Created)]
    [InlineData(StrongPasswordAttribute.MaxLength + 1, HttpStatusCode.BadRequest)]
    public async Task PasswordLengthIsLimited(int length, HttpStatusCode expected)
    {
        // Długie hasło z powtarzanych słów, przycięte do podanej długości.
        var password = string.Concat(Enumerable.Repeat("sowa zjada rower ", 8))[..length];

        // Próbujemy założyć konto.
        Assert.Equal(expected, await App.CreateVisitor(Role.Client).TryAsync(
            HttpMethod.Post, "/api/auth/client/register", new { login = "ola", password }));
    }

    /// <summary>Po co: skrót hasła liczymy tak, jak zaleca OWASP: metodą PBKDF2-HMAC-SHA512 i 220 000 razy.</summary>
    [Fact]
    public void PasswordHashFollowsOwaspAdvice()
    {
        // Narzędzie z prawdziwą liczbą powtórzeń, a nie z tą przyspieszoną dla testów.
        var passwords = new PasswordService(new PasswordHasher<Account>(
            Options.Create(new PasswordHasherOptions { IterationCount = TokensSetup.PasswordHashIterations })));

        // Skrót to bajty zapisane literami. Na początku stoi opis, jak powstał.
        var hash = Convert.FromBase64String(passwords.Hash(TestApp.Password));

        // Liczba 2 na miejscu od 1 do 4 oznacza metodę HMAC-SHA512.
        Assert.Equal(2u, BinaryPrimitives.ReadUInt32BigEndian(hash.AsSpan(1)));
        // Liczba na miejscu od 5 do 8 mówi, ile było powtórzeń.
        Assert.Equal(220_000u, BinaryPrimitives.ReadUInt32BigEndian(hash.AsSpan(5)));
    }

    /// <summary>Po co: dwie osoby z tym samym hasłem mają w bazie różne skróty.</summary>
    [Fact]
    public void SamePasswordGivesDifferentHashes()
    {
        // Zwykłe narzędzie z domyślnymi ustawieniami.
        var passwords = new PasswordService(new PasswordHasher<Account>());

        // Liczymy skrót dwa razy. Losowa „sól” sprawia, że wyniki są różne.
        Assert.NotEqual(passwords.Hash(TestApp.Password), passwords.Hash(TestApp.Password));
    }

    /// <summary>Po co: nieistniejący login kosztuje tyle samo pracy co złe hasło, więc czas odpowiedzi niczego nie zdradza.</summary>
    [Fact]
    public void UnknownLoginTakesTheSameWork()
    {
        // Narzędzie, które pamięta, z czym porównywało hasło.
        var hasher = new RememberingHasher();
        // Sprawdzanie haseł za pomocą tego narzędzia.
        var passwords = new PasswordService(hasher);

        // Konta nie ma, więc żadne hasło nie jest dobre.
        Assert.False(passwords.IsCorrect(null, TestApp.Password));
        // Mimo to program policzył skrót. Pierwsze 12 znaków mówi, jaką metodą i ile razy. Tak samo jak przy prawdziwym haśle.
        Assert.StartsWith(passwords.Hash(TestApp.Password)[..12], hasher.ComparedWith);
    }

    /// <summary>
    /// Po co: prawdziwe narzędzie do skrótów, które dodatkowo pamięta ostatnie porównanie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście <see cref="UnknownLoginTakesTheSameWork"/>. Mierzenie czasu dawałoby za każdym razem trochę inny wynik.</remarks>
    private sealed class RememberingHasher : PasswordHasher<Account>
    {
        /// <summary>Skrót, z którym ostatnio porównywano hasło. Null oznacza, że żadnego porównania nie było.</summary>
        public string? ComparedWith { get; private set; }

        /// <summary>
        /// Po co: porównuje hasło ze skrótem i zapamiętuje ten skrót.
        /// </summary>
        /// <remarks>Gdzie i w jakim celu: woła ją <see cref="PasswordService"/>.</remarks>
        /// <param name="user">Konto.</param>
        /// <param name="hashedPassword">Zapisany skrót.</param>
        /// <param name="providedPassword">Hasło wpisane przez człowieka.</param>
        /// <returns>Wynik porównania.</returns>
        public override PasswordVerificationResult VerifyHashedPassword(Account user, string hashedPassword, string providedPassword)
        {
            // Zapamiętujemy skrót dla testu.
            ComparedWith = hashedPassword;
            // Resztę robi prawdziwe narzędzie.
            return base.VerifyHashedPassword(user, hashedPassword, providedPassword);
        }
    }
}
