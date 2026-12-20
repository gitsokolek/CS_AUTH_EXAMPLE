// ClaimsPrincipal, czyli „użytkownik odczytany z JWT”.
using System.Security.Claims;
// Zakładanie kont i sprawdzanie haseł.
using Biblioteka.Api.Accounts;
// Role użytkowników.
using Biblioteka.Api.Data;
// Nazwy ról w adresach i ograniczanie liczby prób.
using Biblioteka.Api.Hosting;
// Typ Ok, czyli odpowiedź „udało się” z kodem 200.
using Microsoft.AspNetCore.Http.HttpResults;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: adresy API do logowania, odświeżania JWT, wylogowania, zakładania konta i zmiany własnego hasła.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: Program.cs woła <see cref="MapAuthEndpoints"/>, a z adresów korzystają strona
/// (plik wwwroot/js/session.js) i Postman.
/// </remarks>
public static class AuthEndpoints
{
    /// <summary>
    /// Po co: wypisuje adresy i mówi, która metoda obsługuje który adres.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: Program.cs woła ją raz przy starcie.</remarks>
    /// <param name="app">Aplikacja, do której dokładamy adresy.</param>
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        // Dla każdej roli powstaje osobny zestaw adresów. Stąd trzy oddzielne endpointy logowania (wymaganie 4.1).
        foreach (var role in Enum.GetValues<Role>())
        {
            // Wspólny początek, na przykład /api/auth/client. Wolno tu wejść bez JWT, bo dopiero tu się go dostaje.
            var group = app.MapGroup($"/api/auth/{role.ToApiName()}").AllowAnonymous();

            // Logowanie hasłem. Liczbę prób ograniczamy, żeby nikt nie zgadywał haseł automatem.
            group.MapPost("/login", (Credentials credentials, AccountService accounts, SessionService sessions, HttpContext http) =>
                    LoginAsync(role, credentials, accounts, sessions, http))
                .RequireRateLimiting(LoginRateLimit.PolicyName);

            // Wymiana refresh tokena na nowy JWT. Działa na ciasteczku, więc sprawdzamy, skąd przyszło żądanie.
            group.MapPost("/refresh", (SessionService sessions, HttpContext http) => RefreshAsync(role, sessions, http))
                .AddEndpointFilter<SameOriginFilter>();

            // Wylogowanie. Też działa na ciasteczku, więc ma ten sam filtr.
            group.MapPost("/logout", (SessionService sessions, HttpContext http) => LogoutAsync(role, sessions, http))
                .AddEndpointFilter<SameOriginFilter>();
        }

        // Zakładanie konta istnieje tylko przy logowaniu klientów (wymaganie 4.2).
        app.MapPost("/api/auth/client/register", RegisterAsync)
            // Nowy klient nie ma jeszcze JWT, więc wpuszczamy każdego.
            .AllowAnonymous()
            // Ograniczamy liczbę prób, żeby automat nie założył tysiąca kont.
            .RequireRateLimiting(LoginRateLimit.PolicyName);

        // Zmiana własnego hasła. Może to zrobić każdy zalogowany, także bibliotekarz (wymaganie 3.9).
        app.MapPut("/api/account/password", ChangePasswordAsync)
            // Potrzebny jest ważny JWT, ale rola nie ma znaczenia.
            .RequireAuthorization()
            // Tu też podaje się hasło, więc też liczymy próby.
            .RequireRateLimiting(LoginRateLimit.PolicyName);
    }

    /// <summary>
    /// Po co: loguje użytkownika i wydaje mu tokeny.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje adresy /api/auth/admin/login, /api/auth/librarian/login i /api/auth/client/login.</remarks>
    /// <param name="role">Rola, dla której jest ten adres.</param>
    /// <param name="credentials">Login i hasło.</param>
    /// <param name="accounts">Sprawdzanie kont.</param>
    /// <param name="sessions">Wydawanie tokenów.</param>
    /// <param name="http">Żądanie i odpowiedź, w których są ciasteczka.</param>
    /// <returns>JWT (kod 200) albo odmowa (kod 401).</returns>
    private static async Task<IResult> LoginAsync(
        Role role, Credentials credentials, AccountService accounts, SessionService sessions, HttpContext http)
    {
        // Szukamy konta, w którym zgadzają się naraz: login, hasło i rola.
        var account = await accounts.FindByPasswordAsync(role, credentials.Login, credentials.Password);

        // Gdy takie konto jest, zaczynamy nową sesję.
        var tokens = account is null ? null : await sessions.StartAsync(account);

        // Coś się nie zgadza. Nie mówimy co, żeby nie podpowiadać zgadującemu.
        if (tokens is null)
        {
            // Kod 401 znaczy „nie wiem, kim jesteś”.
            return TypedResults.Problem("Zły login lub hasło.", statusCode: StatusCodes.Status401Unauthorized);
        }

        // Jeśli w tej przeglądarce była otwarta starsza sesja tej roli, zamykamy ją.
        await sessions.EndAsync(RefreshCookie.Read(http, role));

        // Odsyłamy tokeny.
        return Send(http, role, tokens);
    }

    /// <summary>
    /// Po co: wymienia refresh token z ciasteczka na nowy JWT.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje trzy adresy kończące się na /refresh. Strona woła je, gdy minie 15 sekund.</remarks>
    /// <param name="role">Rola, dla której jest ten adres.</param>
    /// <param name="sessions">Wymiana tokenów.</param>
    /// <param name="http">Żądanie i odpowiedź, w których są ciasteczka.</param>
    /// <returns>Nowy JWT (kod 200) albo odmowa (kod 401).</returns>
    private static async Task<IResult> RefreshAsync(Role role, SessionService sessions, HttpContext http)
    {
        // Próbujemy wymienić kwit z ciasteczka na nowy bilet.
        var tokens = await sessions.RefreshAsync(role, RefreshCookie.Read(http, role));

        // Udało się: odsyłamy nowy komplet.
        if (tokens is not null)
        {
            // Stary kwit przestał działać, a nowy trafia do ciasteczka.
            return Send(http, role, tokens);
        }

        // Nie udało się, więc bezużyteczne ciasteczko można wyrzucić.
        RefreshCookie.Delete(http, role);

        // Trzeba zalogować się hasłem.
        return TypedResults.Problem(
            "Nie da się odświeżyć JWT: refresh tokena brak, wygasł, był już użyty albo sesję zakończono. Zaloguj się ponownie.",
            statusCode: StatusCodes.Status401Unauthorized);
    }

    /// <summary>
    /// Po co: kończy sesję.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje trzy adresy kończące się na /logout. Woła je przycisk „Wyloguj”.</remarks>
    /// <param name="role">Rola, dla której jest ten adres.</param>
    /// <param name="sessions">Kończenie sesji.</param>
    /// <param name="http">Żądanie i odpowiedź, w których są ciasteczka.</param>
    /// <returns>Potwierdzenie bez treści (kod 204).</returns>
    private static async Task<IResult> LogoutAsync(Role role, SessionService sessions, HttpContext http)
    {
        // Kończymy sesję po stronie serwera. Od teraz nie działa ani JWT, ani refresh token.
        await sessions.EndAsync(RefreshCookie.Read(http, role));

        // Każemy przeglądarce wyrzucić ciasteczko.
        RefreshCookie.Delete(http, role);

        // Kod 204 znaczy „zrobione, nie mam nic do dodania”.
        return TypedResults.NoContent();
    }

    /// <summary>
    /// Po co: zakłada konto nowemu klientowi.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje adres /api/auth/client/register (wymaganie 3.13). Potem trzeba się jeszcze zalogować.</remarks>
    /// <param name="request">Login i hasło nowego konta.</param>
    /// <param name="accounts">Zakładanie kont.</param>
    /// <returns>Dane konta (kod 201) albo informacja, że login jest zajęty (kod 409).</returns>
    private static async Task<IResult> RegisterAsync(NewAccount request, AccountService accounts)
    {
        // Rolę klienta wpisuje serwer. Użytkownik nie ma na nią żadnego wpływu.
        var account = await accounts.CreateAsync(request, Role.Client);

        // Pusta wartość oznacza, że ktoś już ma taki login.
        return account is null
            // Kod 409 znaczy „to się kłóci z tym, co już jest”.
            ? TypedResults.Problem(AccountService.LoginTaken, statusCode: StatusCodes.Status409Conflict)
            // Kod 201 znaczy „utworzono”. Odsyłamy dane konta, oczywiście bez hasła.
            : TypedResults.Created((string?)null, AccountResponse.From(account));
    }

    /// <summary>
    /// Po co: zmienia hasło zalogowanemu użytkownikowi.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: obsługuje adres /api/account/password. Woła go formularz „Moje hasło”.</remarks>
    /// <param name="request">Stare i nowe hasło.</param>
    /// <param name="user">Użytkownik odczytany z JWT.</param>
    /// <param name="accounts">Zmiana hasła.</param>
    /// <returns>Potwierdzenie (kod 204) albo informacja o błędnym starym haśle (kod 400).</returns>
    private static async Task<IResult> ChangePasswordAsync(OwnPasswordChange request, ClaimsPrincipal user, AccountService accounts)
    {
        // Numer konta bierzemy z biletu, więc można zmienić tylko swoje hasło.
        var changed = await accounts.ChangeOwnPasswordAsync(user.GetAccountId(), request.CurrentPassword, request.Password);

        // Mówimy, jak poszło. Po udanej zmianie wszystkie sesje są zakończone i trzeba się zalogować nowym hasłem.
        return changed
            // Zrobione.
            ? TypedResults.NoContent()
            // Kod 400 znaczy „w danych jest błąd”.
            : TypedResults.Problem("Dotychczasowe hasło się nie zgadza.", statusCode: StatusCodes.Status400BadRequest);
    }

    /// <summary>
    /// Po co: odsyła komplet tokenów: JWT w treści, a refresh token w ciasteczku.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wspólne zakończenie logowania i odświeżania.</remarks>
    /// <param name="http">Odpowiedź, do której dołączamy ciasteczko.</param>
    /// <param name="role">Rola, dla której jest ciasteczko.</param>
    /// <param name="tokens">Komplet tokenów.</param>
    /// <returns>Odpowiedź z JWT (kod 200).</returns>
    private static Ok<TokenResponse> Send(HttpContext http, Role role, IssuedTokens tokens)
    {
        // Refresh token chowamy w ciasteczku, którego skrypty nie widzą.
        RefreshCookie.Write(http, role, tokens.RefreshToken, tokens.SessionEndsAt);

        // JWT odsyłamy w treści, bo strona musi go dołączać do żądań.
        return TypedResults.Ok(new TokenResponse(tokens.AccessToken, tokens.ExpiresInSeconds));
    }
}
