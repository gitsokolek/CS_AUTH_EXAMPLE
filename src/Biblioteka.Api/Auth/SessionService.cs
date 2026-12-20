// Narzędzia kryptograficzne: losowanie i liczenie skrótów.
using System.Security.Cryptography;
// Zamiana tekstu na bajty.
using System.Text;
// Base64Url, czyli zapis bajtów literami bezpiecznymi w ciasteczku.
using System.Buffers.Text;
// Konta, sesje i baza danych.
using Biblioteka.Api.Data;
// EF Core: zapytania do bazy.
using Microsoft.EntityFrameworkCore;
// IOptions, czyli gotowy sposób odczytywania ustawień.
using Microsoft.Extensions.Options;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: komplet tokenów wydany przy logowaniu albo odświeżaniu.
/// </summary>
/// <remarks>Gdzie i w jakim celu: <see cref="SessionService"/> go tworzy, a <see cref="AuthEndpoints"/> odsyła użytkownikowi.</remarks>
/// <param name="AccessToken">JWT, czyli bilet na 15 sekund.</param>
/// <param name="ExpiresInSeconds">Za ile sekund JWT straci ważność.</param>
/// <param name="RefreshToken">Jednorazowy kwit, za który dostaje się następny bilet.</param>
/// <param name="SessionEndsAt">Kiedy skończy się cała sesja i trzeba będzie podać hasło.</param>
public record IssuedTokens(string AccessToken, int ExpiresInSeconds, string RefreshToken, DateTimeOffset SessionEndsAt);

/// <summary>
/// Po co: pilnuje sesji i refresh tokenów. To najważniejsza klasa tego projektu.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: używa jej <see cref="AuthEndpoints"/> (logowanie, odświeżanie, wylogowanie)
/// oraz <see cref="Accounts.AccountService"/> (zmiana hasła i kasowanie konta kończą sesje).
/// Refresh token to kwit na nowy bilet. Każdy kwit działa tylko raz, a w zamian dostaje się nowy bilet i nowy kwit.
/// Gdy ktoś pokaże zużyty kwit, znaczy to, że istnieje kopia, więc kończymy całą sesję (OWASP ASVS 10.4.5).
/// </remarks>
/// <param name="db">Drzwi do bazy danych.</param>
/// <param name="jwt">Drukarka biletów JWT.</param>
/// <param name="endedSessions">Lista zakończonych sesji.</param>
/// <param name="settings">Ustawienia tokenów, czyli czasy ważności.</param>
/// <param name="clock">Zegar, który w testach można przesuwać.</param>
/// <param name="logger">Dziennik zdarzeń.</param>
public class SessionService(
    LibraryDb db,
    JwtIssuer jwt,
    EndedSessions endedSessions,
    IOptions<TokenSettings> settings,
    TimeProvider clock,
    ILogger<SessionService> logger)
{
    /// <summary>Ile losowych bajtów ma tajna część refresh tokena. 32 bajty to 256 bitów, nie do zgadnięcia.</summary>
    private const int SecretBytes = 32;

    /// <summary>
    /// Po co: zaczyna nową sesję i wydaje pierwszy komplet tokenów.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="AuthEndpoints"/>, gdy login i hasło się zgadzają.</remarks>
    /// <param name="account">Konto, które właśnie się zalogowało.</param>
    /// <returns>JWT i pierwszy refresh token albo null, gdy konto właśnie się zmieniło.</returns>
    public async Task<IssuedTokens?> StartAsync(Account account)
    {
        // Losowy numer nowej sesji.
        var sessionId = Guid.NewGuid();

        // Pierwszy kwit na nowy bilet.
        var refreshToken = CreateRefreshToken(sessionId);

        // Wiersz do tabeli Sessions.
        var session = new Session
        {
            // Numer sesji.
            Id = sessionId,
            // Czyja to sesja.
            AccountId = account.Id,
            // Zapisujemy tylko skrót kwitu. Złodziej bazy nie zrobi z niego użytku.
            RefreshTokenHash = Hash(refreshToken),
            // Koniec sesji jest ustalony z góry i odświeżanie go nie przesuwa (OWASP ASVS 10.4.8).
            ExpiresAt = clock.GetUtcNow() + settings.Value.RefreshTokenLifetime
        };

        // Zajmujemy bazę na chwilę, żeby nikt nie wcisnął się między sprawdzenie a zapis.
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Sprawdzanie hasła trwało ułamek sekundy. Może w tym czasie ktoś zmienił hasło albo skasował konto?
        if (!await db.Accounts.AnyAsync(a => a.Id == account.Id && a.PasswordHash == account.PasswordHash))
        {
            // Stare hasło nie otworzy już sesji.
            return null;
        }

        // Odkładamy wiersz do zapisania.
        db.Sessions.Add(session);
        // Zapisujemy go w bazie.
        await db.SaveChangesAsync();

        // Potwierdzamy zmiany i zwalniamy bazę.
        await transaction.CommitAsync();

        // Oddajemy komplet: bilet i kwit.
        return Issue(account, session, refreshToken);
    }

    /// <summary>
    /// Po co: wymienia refresh token na nowy JWT i nowy refresh token.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="AuthEndpoints"/>, gdy JWT się przeterminował (wymaganie 4.4).</remarks>
    /// <param name="role">Rola, dla której jest adres odświeżania. Musi zgadzać się z rolą konta.</param>
    /// <param name="refreshToken">Kwit przysłany przez przeglądarkę albo null, gdy go nie było.</param>
    /// <returns>Nowy komplet tokenów albo null, gdy odświeżyć się nie da.</returns>
    public async Task<IssuedTokens?> RefreshAsync(Role role, string? refreshToken)
    {
        // Bez poprawnie zapisanego kwitu nie ma czego wymieniać.
        if (refreshToken is null || !TryReadSessionId(refreshToken, out var sessionId))
        {
            // Null oznacza „nie da się odświeżyć”.
            return null;
        }

        // Szukamy sesji razem z kontem. Dane konta są świeże, więc nowy bilet dostanie aktualną rolę i status.
        var session = await db.Sessions
            // Tylko czytamy, więc EF Core nie musi śledzić zmian.
            .AsNoTracking()
            // Dołącz konto właściciela sesji.
            .Include(s => s.Account)
            // Numer sesji i rola muszą się zgadzać.
            .SingleOrDefaultAsync(s => s.Id == sessionId && s.Account.Role == role);

        // Nie ma takiej sesji: użytkownik się wylogował, zmieniono mu hasło albo skasowano konto.
        if (session is null)
        {
            // Nie da się odświeżyć.
            return null;
        }

        // Sesja trwa zbyt długo. Pora znowu podać hasło.
        if (session.ExpiresAt <= clock.GetUtcNow())
        {
            // Sprzątamy przeterminowaną sesję.
            await EndAsync(sessionId);
            // Nie da się odświeżyć.
            return null;
        }

        // Nowy kwit, który zastąpi stary.
        var newRefreshToken = CreateRefreshToken(sessionId);

        // Skrót starego kwitu.
        var oldHash = Hash(refreshToken);
        // Skrót nowego kwitu.
        var newHash = Hash(newRefreshToken);

        // Podmieniamy skrót jednym poleceniem SQL, ale tylko wtedy, gdy stary kwit jest tym aktualnym.
        // Gdy dwie osoby przyjdą z tym samym kwitem w tej samej chwili, uda się tylko jednej.
        var changedRows = await db.Sessions
            // Znajdź tę sesję z tym dokładnie kwitem.
            .Where(s => s.Id == sessionId && s.RefreshTokenHash == oldHash)
            // Wpisz skrót nowego kwitu i powiedz, ile wierszy się zmieniło.
            .ExecuteUpdateAsync(change => change.SetProperty(s => s.RefreshTokenHash, newHash));

        // Zero zmian oznacza, że kwit był już zużyty. Ktoś ma kopię, więc dla bezpieczeństwa kończymy sesję.
        if (changedRows == 0)
        {
            // Zapisujemy podejrzane zdarzenie. Samego tokena do dziennika nie wpisujemy nigdy.
            logger.LogWarning("Refresh token użyty drugi raz. Kończę sesję konta {AccountId}.", session.AccountId);
            // Kończymy sesję i złodziejowi, i właścicielowi.
            await EndAsync(sessionId);
            // Nie da się odświeżyć.
            return null;
        }

        // Udało się: nowy bilet i nowy kwit.
        return Issue(session.Account, session, newRefreshToken);
    }

    /// <summary>
    /// Po co: kończy jedną sesję, rozpoznaną po refresh tokenie.
    /// </summary>
    /// <remarks>
    /// Gdzie i w jakim celu: woła ją <see cref="AuthEndpoints"/> przy wylogowaniu oraz przy ponownym logowaniu,
    /// żeby stara sesja nie została otwarta (OWASP ASVS 7.2.4).
    /// </remarks>
    /// <param name="refreshToken">Kwit przysłany przez przeglądarkę albo null, gdy go nie było.</param>
    /// <returns>Zadanie, które kończy się po zamknięciu sesji.</returns>
    public async Task EndAsync(string? refreshToken)
    {
        // Gdy kwitu nie ma albo jest zepsuty, nie ma też czego kończyć.
        if (refreshToken is not null && TryReadSessionId(refreshToken, out var sessionId))
        {
            // Kończymy sesję o tym numerze.
            await EndAsync(sessionId);
        }
    }

    /// <summary>
    /// Po co: kończy wszystkie sesje jednego konta.
    /// </summary>
    /// <remarks>
    /// Gdzie i w jakim celu: woła ją <see cref="Accounts.AccountService"/> po zmianie hasła i przed skasowaniem konta.
    /// Dzięki temu ktoś, kto znał stare hasło, traci dostęp od razu (OWASP ASVS 7.4.2 i 7.4.3).
    /// </remarks>
    /// <param name="accountId">Numer konta.</param>
    /// <returns>Zadanie, które kończy się po zamknięciu sesji.</returns>
    public async Task EndAllAsync(int accountId)
    {
        // Numery wszystkich sesji tego konta.
        var sessionIds = await db.Sessions.Where(s => s.AccountId == accountId).Select(s => s.Id).ToListAsync();

        // Każdą z nich kończymy po kolei.
        foreach (var sessionId in sessionIds)
        {
            // Kończymy jedną sesję.
            await EndAsync(sessionId);
        }
    }

    /// <summary>
    /// Po co: kończy sesję o podanym numerze.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wspólny pomocnik pozostałych metod tej klasy.</remarks>
    /// <param name="sessionId">Numer sesji.</param>
    /// <returns>Zadanie, które kończy się po zamknięciu sesji.</returns>
    private async Task EndAsync(Guid sessionId)
    {
        // Kasujemy wiersz z bazy. Od tej chwili refresh token nic nie znaczy i nie powstanie z niego nowy bilet.
        await db.Sessions.Where(s => s.Id == sessionId).ExecuteDeleteAsync();

        // Unieważniamy bilety JWT, które jeszcze działają. Robimy to na końcu, żeby objąć też bilet wydany przed chwilą.
        endedSessions.Add(sessionId);
    }

    /// <summary>
    /// Po co: składa komplet tokenów w jedną paczkę.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: pomocnik logowania i odświeżania, bo obie czynności kończą się tak samo.</remarks>
    /// <param name="account">Konto, dla którego wystawiamy bilet.</param>
    /// <param name="session">Sesja, do której należy bilet.</param>
    /// <param name="refreshToken">Nowy kwit.</param>
    /// <returns>Komplet tokenów.</returns>
    private IssuedTokens Issue(Account account, Session session, string refreshToken) => new(
        // Świeży bilet.
        AccessToken: jwt.Create(account, session.Id),
        // Ile sekund bilet będzie działał.
        ExpiresInSeconds: (int)settings.Value.AccessTokenLifetime.TotalSeconds,
        // Kwit na następny bilet.
        RefreshToken: refreshToken,
        // Koniec całej sesji.
        SessionEndsAt: session.ExpiresAt);

    /// <summary>
    /// Po co: tworzy nowy, losowy refresh token.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: używany przy logowaniu i przy każdym odświeżeniu.</remarks>
    /// <param name="sessionId">Numer sesji, do której należy kwit.</param>
    /// <returns>Tekst w postaci „numer sesji, kropka, tajna część”.</returns>
    private static string CreateRefreshToken(Guid sessionId) =>
        // Numer sesji mówi, gdzie szukać w bazie. Tajna część udowadnia, że kwit jest prawdziwy.
        $"{sessionId:N}.{Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(SecretBytes))}";

    /// <summary>
    /// Po co: odczytuje numer sesji z początku refresh tokena.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: używany przy odświeżaniu i wylogowaniu, żeby znaleźć właściwy wiersz w bazie.</remarks>
    /// <param name="refreshToken">Kwit przysłany przez przeglądarkę.</param>
    /// <param name="sessionId">Tu trafi odczytany numer sesji.</param>
    /// <returns>Prawda, gdy udało się odczytać numer.</returns>
    private static bool TryReadSessionId(string refreshToken, out Guid sessionId) =>
        // Bierzemy wszystko przed pierwszą kropką i sprawdzamy, czy wygląda jak numer sesji.
        Guid.TryParseExact(refreshToken.Split('.')[0], "N", out sessionId);

    /// <summary>
    /// Po co: liczy skrót, czyli „odcisk palca” tekstu. Z odcisku nie da się odtworzyć tekstu.
    /// </summary>
    /// <remarks>
    /// Gdzie i w jakim celu: w bazie trzymamy tylko skróty refresh tokenów. Szybki SHA-256 tu wystarcza,
    /// bo token jest długi i losowy. Hasła wymyślone przez ludzi potrzebują wolniejszej metody (<see cref="PasswordService"/>).
    /// </remarks>
    /// <param name="text">Tekst, którego odcisk liczymy.</param>
    /// <returns>Skrót zapisany cyframi i literami od A do F.</returns>
    private static string Hash(string text) =>
        // Tekst zamieniamy na bajty, bajty na skrót, a skrót znowu na tekst.
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
}
