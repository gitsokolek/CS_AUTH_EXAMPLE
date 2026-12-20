// Kody odpowiedzi, na przykład OK albo Unauthorized.
using System.Net;
// Nagłówek Authorization.
using System.Net.Http.Headers;
// Wysyłanie i odbieranie danych w formacie JSON.
using System.Net.Http.Json;
// Odczytywanie dowolnego JSON-a.
using System.Text.Json;
// Role użytkowników.
using Biblioteka.Api.Data;
// Metoda ToApiName, która zamienia na przykład Role.Client na tekst „client”.
using Biblioteka.Api.Hosting;
// Odczytywanie ciasteczka z odpowiedzi serwera.
using SetCookieHeaderValue = Microsoft.Net.Http.Headers.SetCookieHeaderValue;

// Szufladka na narzędzia pomagające w testach.
namespace Biblioteka.Tests.Tools;

/// <summary>
/// Po co: udaje człowieka z przeglądarką. Pamięta JWT i ciasteczko z refresh tokenem i dołącza je do żądań.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: testy rozmawiają przez tę klasę z web service. Ciasteczka obsługujemy ręcznie,
/// bo wtedy test może „ukraść” refresh token i sprawdzić, co się stanie.
/// </remarks>
/// <param name="http">Połączenie z testowanym programem.</param>
/// <param name="role">Rola, czyli to, której strony logowania używa ten człowiek.</param>
public sealed class ApiUser(HttpClient http, Role role)
{
    /// <summary>Aktualny JWT. Pusty tekst oznacza, że go nie ma.</summary>
    public string AccessToken { get; set; } = "";

    /// <summary>Treść ciasteczka z refresh tokenem. Pusty tekst oznacza, że go nie ma.</summary>
    public string RefreshToken { get; set; } = "";

    /// <summary>Początek adresu dla tej roli, na przykład /api/auth/client.</summary>
    public string AuthPath { get; } = $"/api/auth/{role.ToApiName()}";

    /// <summary>
    /// Po co: loguje się i zapamiętuje tokeny.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: używana prawie w każdym teście.</remarks>
    /// <param name="login">Login.</param>
    /// <param name="password">Hasło.</param>
    /// <returns>Kod odpowiedzi.</returns>
    public Task<HttpStatusCode> LogInAsync(string login, string password) =>
        // Wysyłamy login i hasło pod adres tej roli.
        AskForTokensAsync("/login", new { login, password });

    /// <summary>
    /// Po co: wymienia refresh token na nowy JWT i zapamiętuje nowe tokeny.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: testy odświeżania (wymaganie 4.4).</remarks>
    /// <returns>Kod odpowiedzi.</returns>
    public Task<HttpStatusCode> RefreshAsync() =>
        // Ciasteczko dołączy metoda SendAsync.
        AskForTokensAsync("/refresh");

    /// <summary>
    /// Po co: wysyła żądanie i podaje sam kod odpowiedzi.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: gdy test chce tylko wiedzieć, czy serwer się zgodził.</remarks>
    /// <param name="method">Metoda HTTP.</param>
    /// <param name="path">Adres.</param>
    /// <param name="body">Dane do wysłania.</param>
    /// <returns>Kod odpowiedzi.</returns>
    public async Task<HttpStatusCode> TryAsync(HttpMethod method, string path, object? body = null)
    {
        // Wysyłamy żądanie. Słowo using sprząta po odpowiedzi.
        using var response = await SendAsync(method, path, body);

        // Interesuje nas tylko kod.
        return response.StatusCode;
    }

    /// <summary>
    /// Po co: wysyła żądanie i odczytuje odpowiedź w formacie JSON.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: gdy test sprawdza treść odpowiedzi.</remarks>
    /// <param name="method">Metoda HTTP.</param>
    /// <param name="path">Adres.</param>
    /// <param name="body">Dane do wysłania.</param>
    /// <returns>Treść odpowiedzi.</returns>
    public async Task<JsonElement> ReadAsync(HttpMethod method, string path, object? body = null)
    {
        // Wysyłamy żądanie.
        using var response = await SendAsync(method, path, body);

        // Zamieniamy tekst na obiekt JSON.
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    /// <summary>
    /// Po co: wysyła żądanie razem z JWT i ciasteczkiem, tak jak zrobiłaby to nasza strona.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wspólna podstawa wszystkich metod tej klasy.</remarks>
    /// <param name="method">Metoda HTTP.</param>
    /// <param name="path">Adres.</param>
    /// <param name="body">Dane do wysłania.</param>
    /// <param name="headers">Dodatkowe nagłówki, na przykład udające cudzą stronę.</param>
    /// <returns>Odpowiedź serwera.</returns>
    public async Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string path, object? body = null, params (string Name, string Value)[] headers)
    {
        // Przygotowujemy żądanie.
        using var request = new HttpRequestMessage(method, path);

        // Gdy są dane, zapisujemy je w formacie JSON.
        request.Content = body is null ? null : JsonContent.Create(body);

        // Gdy jest JWT, pokazujemy go serwerowi.
        request.Headers.Authorization = AccessToken == "" ? null : new AuthenticationHeaderValue("Bearer", AccessToken);

        // Gdy jest refresh token, dołączamy go jako ciasteczko. Tak samo robi przeglądarka.
        if (RefreshToken != "")
        {
            // Nazwa ciasteczka zależy od roli.
            request.Headers.Add("Cookie", $"__Host-refresh-{role.ToApiName()}={RefreshToken}");
        }

        // Dokładamy nagłówki podane przez test.
        foreach (var (name, value) in headers)
        {
            // Jeden nagłówek.
            request.Headers.Add(name, value);
        }

        // Wysyłamy i oddajemy odpowiedź.
        return await http.SendAsync(request);
    }

    /// <summary>
    /// Po co: prosi o tokeny i zapamiętuje je, gdy serwer się zgodzi.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: wspólna część logowania i odświeżania.</remarks>
    /// <param name="action">Końcówka adresu: /login albo /refresh.</param>
    /// <param name="body">Dane do wysłania.</param>
    /// <returns>Kod odpowiedzi.</returns>
    private async Task<HttpStatusCode> AskForTokensAsync(string action, object? body = null)
    {
        // Wysyłamy prośbę.
        using var response = await SendAsync(HttpMethod.Post, AuthPath + action, body);

        // Gdy serwer się zgodził, zapamiętujemy tokeny.
        if (response.IsSuccessStatusCode)
        {
            // Odczytujemy treść odpowiedzi.
            var answer = await response.Content.ReadFromJsonAsync<JsonElement>();
            // Jest w niej JWT.
            AccessToken = answer.GetProperty("accessToken").GetString()!;

            // Refresh token jest w ciasteczku. Gotowa klasa oddziela jego treść od nazwy i cech.
            RefreshToken = SetCookieHeaderValue.Parse(response.Headers.GetValues("Set-Cookie").Single()).Value.ToString();
        }

        // Test sam oceni kod odpowiedzi.
        return response.StatusCode;
    }
}
