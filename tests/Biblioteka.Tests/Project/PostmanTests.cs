// Czytanie formatu JSON.
using System.Text.Json;
// Wyrażenia regularne, czyli wzory do szukania w tekście.
using System.Text.RegularExpressions;
// Lista wszystkich adresów programu.
using Biblioteka.Tests.Hosting;
// Czytanie plików projektu.
using Biblioteka.Tests.Tools;

// Szufladka na testy, które porównują projekt z jego opisem.
namespace Biblioteka.Tests.Project;

/// <summary>
/// Po co: pilnuje, żeby kolekcje Postmana były kompletne, opisane i zgodne ze spec-kit (wymagania 6.3 i 6.4).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test. Żądań nie wysyłają, bo do tego służy Postman.</remarks>
public sealed class PostmanTests
{
    /// <summary>Folder z opisami kolekcji.</summary>
    private const string Contracts = "specs/001-biblioteka/07-postman/contracts/";

    /// <summary>Po co: trzy kolekcje razem wywołują każdy adres programu.</summary>
    [Fact]
    public void CollectionsUseEveryAddress()
    {
        // Adresy z kolekcji. Zmienne, na przykład {{clientId}}, zastępuje w programie {id:int}.
        var used = AllRequests().Select(request => Regex.Replace(Describe(request.Item), "\\{\\{\\w+\\}\\}", "{id:int}"));
        // Prawdziwe adresy programu. Ukośnik na końcu nic nie zmienia.
        var existing = AccessTests.AllAddresses.Select(address => address.TrimEnd('/'));

        // Obie listy muszą być takie same.
        Assert.Equal(existing.Order(), used.Distinct().Order());
    }

    /// <summary>Po co: każde żądanie ma opis, a ten opis, treść, testy i adres są też w spec-kit.</summary>
    [Fact]
    public void EveryRequestIsDescribed() => ProjectFiles.ExpectNone(
        // Przeglądamy wszystkie żądania ze wszystkich kolekcji.
        from request in AllRequests()
        // Opis tej kolekcji w spec-kit, na przykład klient.md.
        let contract = ProjectFiles.Read(Contracts + request.Collection.ToLowerInvariant() + ".md")
        // To wszystko musi w nim być: nazwa, adres, opis i nazwy testów.
        from text in ProjectFiles.Find(request.Script, "pm\\.test\\('([^']+)'").Select(name => $"„{name}”")
            .Append($"### {request.Item.GetProperty("name").GetString()}\n")
            .Append($"`{Describe(request.Item)}`")
            .Append(request.Item.GetProperty("request").GetProperty("description").GetString()!)
        // Zostawiamy to, czego brakuje.
        where !contract.Contains(text)
        select $"W opisie kolekcji {request.Collection} brakuje: {text}");

    /// <summary>Po co: każde żądanie coś sprawdza, a każda linijka skryptu ma komentarz.</summary>
    [Fact]
    public void ScriptsAreTestedAndExplained() => ProjectFiles.ExpectNone(
        // Skrypty żądań.
        from request in AllRequests()
        // Luki w komentarzach, a do nich brak testu.
        from problem in CommentTests.FindGaps(request.Script).Concat(request.Script.Contains("pm.test(") ? [] : ["brak testu"])
        select $"{request.Collection}, {request.Item.GetProperty("name").GetString()}: {problem}");

    /// <summary>Po co: skrypt, który sam odświeża JWT, jest w każdej kolekcji i dokładnie taki jak w spec-kit.</summary>
    /// <param name="collection">Nazwa kolekcji.</param>
    [Theory]
    [InlineData("Klient")]
    [InlineData("Bibliotekarz")]
    [InlineData("Admin")]
    public void RefreshScriptMatchesTheContract(string collection)
    {
        // Skrypt wspólny dla całej kolekcji.
        var script = ReadScript(Open(collection));
        // Ten sam skrypt przepisany w spec-kit.
        var expected = ProjectFiles.Find(ProjectFiles.Read(Contracts + "format.md"), "^```js\\n((?:.*\\n)*?)```").Single();

        // Porównujemy całość.
        Assert.Equal(expected.TrimEnd(), script);
        // Ten skrypt też musi mieć komentarze.
        Assert.Empty(CommentTests.FindGaps(script));
    }

    /// <summary>Po co: instrukcja z folderu docs wymienia wszystkie foldery i żądania pod ich prawdziwymi nazwami i dobrze je liczy (wymaganie 10.5).</summary>
    [Fact]
    public void ManualListsEveryRequest()
    {
        // Treść instrukcji ze spec-kit. To, że strona ma te same słowa, sprawdza DocsTests.
        var manual = ProjectFiles.Read("specs/001-biblioteka/10-docs/contracts/kolekcje-postman.md");

        // Z każdej kolekcji składamy tekst, który powinien być w instrukcji. Gdy go tam nie ma, komunikat pokazuje gotowy tekst do wklejenia.
        ProjectFiles.ExpectNone(
            from path in ProjectFiles.All
            where path.StartsWith("postman/")
            let collection = Path.GetFileName(path).Split('.')[0]
            let count = AllRequests().Count(request => request.Collection == collection)
            // Pierwsze zdanie opisu kolekcji.
            let description = Open(collection).GetProperty("info").GetProperty("description").GetString()!.Split('\n')[0]
            // Każdy folder to jeden punkt listy z nazwami wszystkich żądań.
            let folders = Open(collection).GetProperty("item").EnumerateArray().Select(folder =>
                $"- **{folder.GetProperty("name").GetString()}** — {string.Join(", ", folder.GetProperty("item").EnumerateArray().Select(NameWithError))}")
            // Wiersz tabeli, nagłówek z liczbą żądań i cała lista folderów aż do następnego nagłówka.
            from text in new[] { $"| `{path}` | {collection} | {count} |", $"### {collection} — {count} żąda", $"\n\n{description}\n\n{string.Join('\n', folders)}\n\n##" }
            // Zostawiamy to, czego brakuje.
            where !manual.Contains(text)
            select $"W instrukcji powinno być: {text}");
    }

    /// <summary>
    /// Po co: podaje wszystkie żądania ze wszystkich kolekcji.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach powyżej.</remarks>
    /// <returns>Nazwa kolekcji, żądanie i jego skrypt.</returns>
    private static IEnumerable<(string Collection, JsonElement Item, string Script)> AllRequests() =>
        // Nazwa kolekcji to początek nazwy pliku.
        from path in ProjectFiles.All
        where path.StartsWith("postman/")
        let collection = Path.GetFileName(path).Split('.')[0]
        // W kolekcji są foldery, a w folderach żądania.
        from folder in Open(collection).GetProperty("item").EnumerateArray()
        from item in folder.GetProperty("item").EnumerateArray()
        select (collection, item, ReadScript(item));

    /// <summary>
    /// Po co: otwiera plik kolekcji.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach powyżej.</remarks>
    /// <param name="collection">Nazwa kolekcji, na przykład Klient.</param>
    /// <returns>Cała kolekcja.</returns>
    private static JsonElement Open(string collection) =>
        JsonDocument.Parse(ProjectFiles.Read($"postman/{collection}.postman_collection.json")).RootElement;

    /// <summary>
    /// Po co: składa skrypt z pojedynczych linijek, bo tak zapisuje go Postman.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: dla skryptu całej kolekcji i dla skryptów pojedynczych żądań.</remarks>
    /// <param name="owner">Kolekcja albo żądanie.</param>
    /// <returns>Cały skrypt.</returns>
    private static string ReadScript(JsonElement owner) => string.Join('\n',
        from script in owner.GetProperty("event").EnumerateArray()
        from line in script.GetProperty("script").GetProperty("exec").EnumerateArray()
        select line.GetString());

    /// <summary>
    /// Po co: opisuje żądanie krótko, na przykład „GET /api/books”.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: przy porównywaniu z listą adresów i ze spec-kit.</remarks>
    /// <param name="item">Żądanie z kolekcji.</param>
    /// <returns>Metoda i adres bez nazwy serwera.</returns>
    private static string Describe(JsonElement item)
    {
        // Część z metodą i adresem.
        var request = item.GetProperty("request");
        // Nazwę serwera pomijamy, bo jest w zmiennej.
        return $"{request.GetProperty("method").GetString()} {request.GetProperty("url").GetProperty("raw").GetString()!.Replace("{{baseUrl}}", "")}";
    }

    /// <summary>
    /// Po co: podaje nazwę żądania, a gdy ma ono skończyć się błędem, także jego kod, na przykład „Po wylogowaniu (401)”.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście <see cref="ManualListsEveryRequest"/>, bo tak zapisuje żądania instrukcja.</remarks>
    /// <param name="item">Żądanie z kolekcji.</param>
    /// <returns>Nazwa tak jak w instrukcji.</returns>
    private static string NameWithError(JsonElement item) =>
        // Kody błędów zaczynają się od czwórki. Gdy skrypt żadnego nie oczekuje, nic nie dopisujemy.
        item.GetProperty("name").GetString() + string.Concat(ProjectFiles.Find(ReadScript(item), "status\\((4\\d\\d)\\)").Select(code => $" ({code})"));
}
