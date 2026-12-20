# Klasy i metody: Books

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt kodu: wszystkie klasy, pola i metody tego modułu. Nazwy i sygnatury muszą zostać takie same, bo korzystają z nich inne moduły i testy.

## `BookContracts.cs`

`public record NewBook(string Title, string Author)`

Dane nowej książki. Wysyła je bibliotekarz, a przyjmuje `BookEndpoints` (wymaganie 3.12).

`public record BookResponse(int Id, string Title, string Author)`

Opis książki wysyłany do przeglądarki. Odsyła go `BookEndpoints` i lista klientów w `ClientEndpoints`.

`public record NewLoan(int BookId)`

Numer książki, którą klient chce wypożyczyć. Wysyła go klient, a przyjmuje `LoanEndpoints`.

`public record LoanResponse(int Id, int BookId, string Title, string Author)`

Opis jednego wypożyczenia. Odsyła go `LoanEndpoints`. Numer wypożyczenia jest potrzebny przy oddawaniu.

`public record LoansResponse(int Limit, List<LoanResponse> Items)`

Lista książek klienta razem z jego limitem. Odsyła ją `LoanEndpoints`. Strona pokazuje z niej napis w rodzaju „2 z 5”.

## `BookEndpoints.cs`

`public static class BookEndpoints`

Adresy API z kolekcją książek: lista i dodawanie. Program.cs woła `MapBookEndpoints`, a z adresów korzystają panele klienta i bibliotekarza oraz Postman.

| Element | Po co |
|---|---|
| `public static void MapBookEndpoints(this IEndpointRouteBuilder app)` | Wypisuje adresy i mówi, kto może pod nie wejść. |
| `private static Task<List<BookResponse>> ListAsync(LibraryDb db)` | Podaje wszystkie książki z kolekcji. |
| `private static async Task<IResult> AddAsync(NewBook request, LibraryDb db)` | Dodaje książkę do kolekcji. |

## `LoanEndpoints.cs`

`public static class LoanEndpoints`

Adresy API do wypożyczania i oddawania książek. Program.cs woła `MapLoanEndpoints`, a z adresów korzystają panel klienta i Postman. Limit książek wynika ze statusu zapisanego w JWT, a nie w bazie. Dlatego po zmianie statusu nowy limit zaczyna działać dopiero z następnym biletem. Tak działa autoryzacja oparta na JWT.

| Element | Po co |
|---|---|
| `public static void MapLoanEndpoints(this IEndpointRouteBuilder app)` | Wypisuje adresy i mówi, kto może pod nie wejść. |
| `private static async Task<LoansResponse> ListAsync(ClaimsPrincipal user, LibraryDb db)` | Podaje książki, które klient ma teraz u siebie, i jego limit. |
| `private static async Task<IResult> BorrowAsync(NewLoan request, ClaimsPrincipal user, LibraryDb db)` | Wypożycza książkę zalogowanemu klientowi. |
| `private static async Task<IResult> ReturnAsync(int id, ClaimsPrincipal user, LibraryDb db)` | Oddaje wypożyczoną książkę. |

## `LoanLimits.cs`

`public static class LoanLimits`

Mówi, ile książek naraz może mieć klient z danym statusem (wymaganie 5.3). Korzysta z niej `LoanEndpoints` przy wypożyczaniu i przy pokazywaniu limitu.

| Element | Po co |
|---|---|
| `public static int For(ClientStatus status)` | Zamienia status na liczbę książek. |
