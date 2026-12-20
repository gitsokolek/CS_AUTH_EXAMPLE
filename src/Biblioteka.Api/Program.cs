// Konta użytkowników.
using Biblioteka.Api.Accounts;
// Logowanie i tokeny.
using Biblioteka.Api.Auth;
// Książki i wypożyczenia.
using Biblioteka.Api.Books;
// Baza danych.
using Biblioteka.Api.Data;
// Ustawienia serwera i zabezpieczenia.
using Biblioteka.Api.Hosting;

// Tu zaczyna się program. Najpierw zbieramy części, potem składamy z nich aplikację, a na końcu ją uruchamiamy.

// CZĘŚĆ 1. Zbieranie części.

// „Budowniczy” czyta ustawienia z appsettings.json i prowadzi listę części programu.
var builder = WebApplication.CreateBuilder(args);

// Ogólne ustawienia serwera: szyfrowanie, rozmiar żądań, JSON i wiadomości o błędach.
builder.AddServer();

// Ograniczenie liczby prób logowania.
builder.AddLoginRateLimit();

// Baza danych w pamięci.
builder.AddDatabase();

// Hasła, JWT, refresh tokeny i uprawnienia.
builder.AddTokens();

// Zakładanie, zmienianie i kasowanie kont. Korzysta z bazy, więc każde żądanie dostaje własny egzemplarz.
builder.Services.AddScoped<AccountService>();

// CZĘŚĆ 2. Składanie aplikacji. Każde żądanie przechodzi przez poniższe przystanki po kolei.

// Budowniczy składa wszystkie części w gotową aplikację.
var app = builder.Build();

// Przystanek 1: dziennik, który zapisuje, kto co zmienił.
app.UseAuditLog();

// Przystanek 2: nagłówki bezpieczeństwa w każdej odpowiedzi.
app.UseSecurityHeaders();

// Przystanek 3: gdy w programie zdarzy się niespodziewany błąd, użytkownik dostanie spokojną wiadomość bez szczegółów.
app.UseExceptionHandler();

// Przystanek 4: odpowiedzi z samym kodem błędu dostają też wyjaśnienie słowami.
app.UseStatusCodePages();

// HSTS włączamy tylko na prawdziwym serwerze, bo na komputerze programisty przeszkadzałby innym projektom.
if (!app.Environment.IsDevelopment())
{
    // Przystanek 5: przeglądarka ma zawsze używać https.
    app.UseHsts();
}

// Przystanek 6: pliki strony z folderu wwwroot.
app.UseWebPage();

// Przystanek 7: uwierzytelnianie. Strażnik sprawdza JWT i ustala, kim jesteś.
app.UseAuthentication();

// Przystanek 8: liczenie prób logowania.
app.UseRateLimiter();

// Przystanek 9: autoryzacja. Strażnik sprawdza, czy twoja rola może wejść pod ten adres.
app.UseAuthorization();

// Ostatni przystanek: adresy API. Najpierw logowanie i tokeny.
app.MapAuthEndpoints();

// Adresy admina.
app.MapAdminEndpoints();

// Adresy do pracy z klientami.
app.MapClientEndpoints();

// Adresy z książkami.
app.MapBookEndpoints();

// Adresy do wypożyczania i oddawania.
app.MapLoanEndpoints();

// CZĘŚĆ 3. Start.

// Tworzymy tabele, pierwszego admina i 20 książek.
await app.FillDatabaseAsync();

// Uruchamiamy serwer. Ta linijka „trwa” aż do wyłączenia programu.
await app.RunAsync();
