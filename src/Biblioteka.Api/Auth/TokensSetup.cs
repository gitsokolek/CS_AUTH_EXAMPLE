// Losowanie tajnego klucza.
using System.Security.Cryptography;
// Konta użytkowników.
using Biblioteka.Api.Data;
// Metoda ToApiName, która zamienia na przykład Role.Client na tekst „client”.
using Biblioteka.Api.Hosting;
// Sprawdzanie JWT dołączonych do żądań.
using Microsoft.AspNetCore.Authentication.JwtBearer;
// Zasady mówiące, komu co wolno.
using Microsoft.AspNetCore.Authorization;
// Liczenie skrótów haseł.
using Microsoft.AspNetCore.Identity;
// IOptions, czyli gotowy sposób odczytywania ustawień.
using Microsoft.Extensions.Options;
// Klucz i zasady sprawdzania podpisu.
using Microsoft.IdentityModel.Tokens;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: ustawia wszystko, co dotyczy haseł, JWT i uprawnień.
/// </summary>
/// <remarks>Gdzie i w jakim celu: Program.cs woła <see cref="AddTokens"/>, a pliki z adresami API wołają RequireRole.</remarks>
public static class TokensSetup
{
    /// <summary>Ile razy powtarzamy liczenie skrótu hasła. Tyle zaleca OWASP dla PBKDF2-HMAC-SHA512.</summary>
    public const int PasswordHashIterations = 220_000;

    /// <summary>Długość tajnego klucza w bajtach. 32 bajty to 256 bitów, czyli tyle, ile wymaga HMAC-SHA256.</summary>
    private const int SigningKeyBytes = 32;

    /// <summary>
    /// Po co: dokłada do aplikacji hasła, tokeny i strażnika, który sprawdza JWT.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją raz, przed zbudowaniem aplikacji.</remarks>
    /// <param name="builder">Budowniczy aplikacji, do którego dokładamy kolejne części.</param>
    public static void AddTokens(this WebApplicationBuilder builder)
    {
        // Skrócona nazwa listy części programu.
        var services = builder.Services;

        // Ustawienia tokenów z pliku appsettings.json.
        services.AddOptions<TokenSettings>()
            // Nazwa sekcji w pliku.
            .BindConfiguration("Tokens")
            // Sprawdź zasady zapisane nad polami klasy TokenSettings.
            .ValidateDataAnnotations()
            // Zrób to od razu przy starcie.
            .ValidateOnStart();

        // Prawdziwy zegar. Testy podstawiają w jego miejsce zegar, który można przesuwać.
        services.AddSingleton(TimeProvider.System);

        // Tajny klucz do podpisywania JWT. Losujemy go przy każdym starcie, więc nie leży w żadnym pliku i nie da się go wykraść.
        services.AddSingleton(_ => new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(SigningKeyBytes)));

        // Notatnik, z którego korzysta lista zakończonych sesji.
        services.AddMemoryCache();

        // Lista zakończonych sesji, jedna na cały program.
        services.AddSingleton<EndedSessions>();

        // Drukarka biletów JWT, jedna na cały program.
        services.AddSingleton<JwtIssuer>();

        // Obsługa sesji. Korzysta z bazy, więc każde żądanie dostaje własny egzemplarz.
        services.AddScoped<SessionService>();

        // Ustawiamy liczbę powtórzeń przy liczeniu skrótu hasła.
        services.Configure<PasswordHasherOptions>(options => options.IterationCount = PasswordHashIterations);

        // Gotowe narzędzie Microsoftu do skrótów haseł.
        services.AddSingleton<IPasswordHasher<Account>, PasswordHasher<Account>>();

        // Nasza klasa, która używa tego narzędzia.
        services.AddSingleton<PasswordService>();

        // Włączamy uwierzytelnianie (sprawdzanie, kim jesteś) za pomocą JWT.
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Zasady sprawdzania JWT ustawia metoda ConfigureJwt poniżej.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            // Lista w nawiasach ostrych mówi, jakich części programu potrzebuje ConfigureJwt.
            .Configure<IOptions<TokenSettings>, SymmetricSecurityKey, TimeProvider, EndedSessions>(ConfigureJwt);

        // Włączamy autoryzację (sprawdzanie, co ci wolno).
        services.AddAuthorizationBuilder()
            // Zasada domyślna: bez ważnego JWT nie wejdziesz nigdzie, chyba że adres wyraźnie na to pozwala (OWASP A01).
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
    }

    /// <summary>
    /// Po co: wpuszcza pod dany adres tylko wybrane role.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: używają jej wszystkie pliki z adresami API oprócz logowania.</remarks>
    /// <typeparam name="TBuilder">Rodzaj adresu: jeden adres albo cała grupa.</typeparam>
    /// <param name="endpoint">Adres, który chronimy.</param>
    /// <param name="roles">Role, które mają prawo wejść.</param>
    /// <returns>Ten sam adres, żeby można było dopisać następne zasady.</returns>
    public static TBuilder RequireRole<TBuilder>(this TBuilder endpoint, params Role[] roles)
        // Metoda działa dla wszystkiego, co w ASP.NET Core opisuje adres.
        where TBuilder : IEndpointConventionBuilder =>
        // Rola z biletu musi być jedną z podanych.
        endpoint.RequireAuthorization(policy => policy.RequireRole(roles.Select(role => role.ToApiName())));

    /// <summary>
    /// Po co: opisuje, jaki JWT uznajemy za prawdziwy i ważny.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: ASP.NET Core woła ją raz, przed sprawdzeniem pierwszego biletu.</remarks>
    /// <param name="options">Ustawienia strażnika, które wypełniamy.</param>
    /// <param name="settings">Ustawienia tokenów z pliku.</param>
    /// <param name="key">Tajny klucz, ten sam, którym podpisujemy bilety.</param>
    /// <param name="clock">Zegar do sprawdzania ważności.</param>
    /// <param name="endedSessions">Lista zakończonych sesji.</param>
    private static void ConfigureJwt(
        JwtBearerOptions options,
        IOptions<TokenSettings> settings,
        SymmetricSecurityKey key,
        TimeProvider clock,
        EndedSessions endedSessions)
    {
        // Zostaw krótkie nazwy napisów (sub, role), zamiast zamieniać je na długie nazwy ze starych systemów.
        options.MapInboundClaims = false;

        // Lista kontrolna strażnika.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Podpis musi być zrobiony naszym kluczem.
            IssuerSigningKey = key,
            // Przyjmujemy tylko jedną metodę podpisu. Bilet bez podpisu („none”) odpada (OWASP ASVS 9.1.2).
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            // Przyjmujemy tylko bilety wstępu do API, a nie inne rodzaje JWT (OWASP ASVS 9.2.2).
            ValidTypes = [JwtIssuer.TokenType],
            // Bilet musi wystawić nasz serwer.
            ValidIssuer = settings.Value.Issuer,
            // Bilet musi być przeznaczony dla naszego API.
            ValidAudience = settings.Value.Audience,
            // Gotowy strażnik przymyka oko na 5 minut spóźnienia, a nasz bilet żyje 15 sekund. Dlatego czas sprawdzamy dokładnie.
            LifetimeValidator = (validFrom, validTo, _, _) => IsWithin(validFrom, validTo, clock),
            // W którym napisie jest login.
            NameClaimType = CurrentUser.NameClaim,
            // W którym napisie jest rola.
            RoleClaimType = CurrentUser.RoleClaim
        };

        // Dodatkowe zadania strażnika.
        options.Events = new JwtBearerEvents
        {
            // Ten kod działa, gdy bilet przeszedł już całą listę kontrolną.
            OnTokenValidated = context =>
            {
                // Ostatnie pytanie: czy ta sesja nie została zakończona przez wylogowanie?
                if (endedSessions.Contains(context.Principal!.GetSessionId()))
                {
                    // Odrzucamy bilet, chociaż podpis i data są w porządku.
                    context.Fail("The session has ended.");
                }

                // Nie mamy na co czekać, więc od razu zgłaszamy koniec pracy.
                return Task.CompletedTask;
            }
        };
    }

    /// <summary>
    /// Po co: sprawdza, czy bilet jest ważny właśnie teraz.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: strażnik woła ją przy każdym żądaniu z JWT (wymaganie 4.3).</remarks>
    /// <param name="validFrom">Od kiedy bilet działa albo null, gdy tego nie napisano.</param>
    /// <param name="validTo">Do kiedy bilet działa albo null, gdy tego nie napisano.</param>
    /// <param name="clock">Zegar, według którego sprawdzamy.</param>
    /// <returns>Prawda, gdy bilet jest ważny. Bilet bez którejś daty zawsze odpada.</returns>
    private static bool IsWithin(DateTime? validFrom, DateTime? validTo, TimeProvider clock)
    {
        // Która jest teraz godzina (w czasie uniwersalnym).
        var now = clock.GetUtcNow().UtcDateTime;

        // Teraz musi być po początku ważności i przed jej końcem.
        return validFrom <= now && now < validTo;
    }
}
