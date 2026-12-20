// Wbudowana w ASP.NET Core 11 ochrona przed żądaniami z cudzych stron.
using Microsoft.AspNetCore.Antiforgery;

// Szufladka na logowanie, hasła i tokeny.
namespace Biblioteka.Api.Auth;

/// <summary>
/// Po co: wpuszcza tylko żądania wysłane z naszej strony albo z programu takiego jak Postman.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: stoi przed odświeżaniem i wylogowaniem w <see cref="AuthEndpoints"/>. Tylko te adresy
/// korzystają z ciasteczka, a przeglądarka dołącza ciasteczka sama. Bez filtra cudza strona mogłaby
/// po cichu wysłać takie żądanie w imieniu użytkownika. Ten atak nazywa się CSRF (OWASP ASVS 3.5.1).
/// </remarks>
/// <param name="protection">Sprawdzanie nagłówków Sec-Fetch-Site i Origin, które wysyła przeglądarka.</param>
public class SameOriginFilter(ICsrfProtection protection) : IEndpointFilter
{
    /// <summary>
    /// Po co: decyduje, czy żądanie może iść dalej.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: ASP.NET Core woła ją tuż przed właściwą metodą adresu API.</remarks>
    /// <param name="context">Informacje o żądaniu.</param>
    /// <param name="next">Następny krok, czyli właściwa metoda.</param>
    /// <returns>Wynik właściwej metody albo odmowa.</returns>
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        // Pytamy wbudowaną ochronę, czy żądanie przyszło z naszej strony.
        var verdict = await protection.ValidateAsync(context.HttpContext);

        // Zaufane żądanie idzie dalej, a obce dostaje odmowę.
        return verdict.IsAllowed
            // Uruchamiamy właściwą metodę.
            ? await next(context)
            // Kod 403 znaczy „wiem, o co prosisz, ale nie pozwalam”.
            : TypedResults.Problem("To żądanie przyszło z innej strony, więc je odrzucam.", statusCode: StatusCodes.Status403Forbidden);
    }
}
