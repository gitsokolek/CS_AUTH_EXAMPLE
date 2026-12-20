// Pamięć podręczna, czyli notatnik, z którego stare wpisy znikają same.
using Microsoft.Extensions.Caching.Memory;
// IOptions, czyli gotowy sposób odczytywania ustawień.
using Microsoft.Extensions.Options;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: krótka lista zakończonych sesji. Bez niej JWT działałby jeszcze do 15 sekund po wylogowaniu.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: <see cref="SessionService"/> dopisuje tu kończone sesje, a <see cref="TokensSetup"/>
/// sprawdza listę przy każdym żądaniu. Wydanego biletu nie da się „oddrukować”, dlatego strażnik przy wejściu
/// ma listę unieważnionych biletów (OWASP ASVS 7.4.1).
/// </remarks>
/// <param name="cache">Notatnik, z którego wpisy znikają po podanym czasie.</param>
/// <param name="settings">Ustawienia tokenów. Potrzebny jest czas ważności JWT.</param>
public class EndedSessions(IMemoryCache cache, IOptions<TokenSettings> settings)
{
    /// <summary>
    /// Po co: dopisuje sesję do listy zakończonych.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="SessionService"/> przy wylogowaniu, zmianie hasła i kasowaniu konta.</remarks>
    /// <param name="sessionId">Numer zakończonej sesji.</param>
    public void Add(Guid sessionId) =>
        // Wpis znika po czasie ważności JWT. Wtedy wszystkie bilety tej sesji i tak są już przeterminowane.
        cache.Set(sessionId, true, settings.Value.AccessTokenLifetime);

    /// <summary>
    /// Po co: sprawdza, czy sesja jest na liście zakończonych.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="TokensSetup"/> przy każdym żądaniu z JWT.</remarks>
    /// <param name="sessionId">Numer sesji z biletu.</param>
    /// <returns>Prawda, gdy sesję zakończono.</returns>
    public bool Contains(Guid sessionId) =>
        // Interesuje nas tylko to, czy wpis istnieje, a nie jego treść.
        cache.TryGetValue(sessionId, out _);
}
