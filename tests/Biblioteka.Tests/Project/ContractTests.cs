// Zamiana tekstu na bajty.
using System.Text;
// Wyrażenia regularne, czyli wzory do szukania w tekście.
using System.Text.RegularExpressions;
// Czytanie plików XML, na przykład listy pakietów.
using System.Xml.Linq;
// Książki, które są w bibliotece na start.
using Biblioteka.Api.Data;
// Nazwy ról używane w API.
using Biblioteka.Api.Hosting;
// Lista wszystkich adresów programu.
using Biblioteka.Tests.Hosting;
// Czytanie plików projektu.
using Biblioteka.Tests.Tools;
// Czytanie ustawień tak samo, jak robi to program.
using Microsoft.Extensions.Configuration;

// Szufladka na testy, które porównują projekt z jego opisem.
namespace Biblioteka.Tests.Project;

/// <summary>
/// Po co: pilnuje, żeby spec-kit opisywał dokładnie to, co jest w kodzie. Tylko wtedy da się z niego odtworzyć projekt (wymagania 8.3 i 8.4).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test. Gdy coś się nie zgadza, trzeba poprawić kod albo opis.</remarks>
public sealed class ContractTests
{
    /// <summary>Folder z opisem aplikacji.</summary>
    private const string Specs = "specs/001-biblioteka/";

    /// <summary>Folder z plikami strony.</summary>
    private const string Page = "src/Biblioteka.Api/wwwroot/";

    /// <summary>Po co: każdy plik projektu jest wymieniony w którymś planie, więc wiadomo, do czego służy.</summary>
    [Fact]
    public void EveryFileIsDescribed()
    {
        // Wszystkie plany jako jeden tekst.
        var plans = string.Join('\n', ProjectFiles.Documents.Where(path => path.EndsWith("/plan.md")).Select(ProjectFiles.Read));

        // Szukamy plików bez opisu. Dokumentów pilnuje test EveryDocumentCanBeReached.
        ProjectFiles.ExpectNone(
            from path in ProjectFiles.All.Except(ProjectFiles.Documents)
            let parts = path.Split('/')
            // Plan może podać samą nazwę pliku albo też foldery, na przykład `js/app.js`.
            where !Enumerable.Range(0, parts.Length).Any(start => plans.Contains($"`{string.Join('/', parts[start..])}`"))
            select $"Żaden plan nie wymienia pliku {path}");
    }

    /// <summary>Po co: tabela adresów w spec-kit zgadza się z programem: te same metody, adresy i role.</summary>
    [Fact]
    public void EndpointTableMatchesTheProgram()
    {
        // Wiersze tabeli: metoda, adres i kto może wejść.
        var table = ProjectFiles.Find(ProjectFiles.Read(Specs + "contracts/README.md"), "^\\| ([A-Z]+ \\| `/api/[^`]+` \\| [^|]+) \\|");

        // Tak powinny wyglądać wiersze adresów otwartych i chronionych.
        var expected = AccessTests.OpenAddresses.Select(address => $"{address}` | każdy")
            .Concat(AccessTests.ProtectedAddresses.Select(row => $"{row.Data.Item1} {row.Data.Item2}` | {NameRoles(row.Data.Item3)}"))
            // W tabeli metoda i adres są w osobnych kolumnach.
            .Select(row => row.Replace(" /api", " | `/api"));

        // Obie listy muszą być takie same.
        Assert.Equal(expected.Order(), table.Order());
    }

    /// <summary>Po co: każda klasa, metoda i funkcja jest w spec-kit, i to z dokładnie taką samą sygnaturą.</summary>
    [Fact]
    public void CodeMatchesItsContracts()
    {
        // Kod programu, skrypty strony i narzędzia testów.
        var files = ProjectFiles.All.Where(path => path.StartsWith("src/") && path.EndsWith(".cs") || path.Contains("/Tools/") || path.StartsWith(Page + "js/")).ToList();
        // Ten kod bez komentarzy, bez zasad przy polach i bez zbędnych spacji, jako jeden tekst.
        var code = Squeeze(Regex.Replace(string.Join('\n', files.Select(ReadCode)), "^ +\\[(?:Required|StringLength|RegularExpression|StrongPassword)\\b.*\\]$", "", RegexOptions.Multiline));

        // Opisane sygnatury, czyli pierwsza kolumna tabel i osobne linijki z nazwami klas.
        var described = ProjectFiles.Documents.Where(path => path.StartsWith(Specs) && Path.GetFileName(path).StartsWith("code"))
            .SelectMany(path => ProjectFiles.Find(ProjectFiles.Read(path), "^(?:\\| )?`([^`]+)`(?: \\||$)")).ToList();
        // Początki sygnatur prosto z kodu. W C# zaczynają się słowem public, private albo protected, a w JavaScript stoją pod opisem.
        var written = files.SelectMany(path => ProjectFiles.Find(path.EndsWith(".cs") ? ReadCode(path) : ProjectFiles.Read(path),
            path.EndsWith(".cs") ? "^(?: {4})?((?:public|private|protected) .+?)(?= =| \\{|;|$)" : "\\*/\\n *(.+?)(?: \\{)?$"));

        // Czego brakuje w opisie, a co w opisie jest nieaktualne?
        ProjectFiles.ExpectNone(
            written.Where(signature => !described.Any(text => text.StartsWith(signature))).Select(signature => $"Brak opisu: {signature}")
                .Concat(described.Where(signature => !code.Contains(signature)).Select(signature => $"Nieaktualny opis: {signature}")));
    }

    /// <summary>Po co: wygląd strony jest opisany reguła po regule.</summary>
    [Fact]
    public void StylesMatchTheirContract()
    {
        // Każda reguła CSS to selektor i właściwości w klamrach. Zapisujemy ją tak jak w tabeli.
        var rules = Regex.Matches(ReadCode(Page + "css/site.css"), "([^{}]+)\\{([^}]+)\\}")
            .Select(rule => $"{Squeeze(rule.Groups[1].Value).Trim()}` | `{Squeeze(rule.Groups[2].Value).Trim()}");
        // Wiersze tabeli.
        var table = ProjectFiles.Find(ProjectFiles.Read(Specs + "06-web-page/contracts/styles.md"), "^\\| `(.+)` \\|$");

        // Te same reguły w tej samej kolejności, bo w CSS kolejność ma znaczenie.
        Assert.Equal(rules, table);
    }

    /// <summary>Po co: każdy tekst, który może zobaczyć użytkownik, jest w spec-kit.</summary>
    [Fact]
    public void EveryMessageIsDescribed()
    {
        // Cały spec-kit bez podziału na linijki.
        var specs = Squeeze(ProjectFiles.SpecKit);

        // Przeglądamy wszystkie teksty z programu i ze strony.
        ProjectFiles.ExpectNone(
            from path in ProjectFiles.All
            where path.StartsWith("src/") && !path.Contains("/lib/")
            // Jak wygląda tekst, zależy od języka.
            let pattern = Path.GetExtension(path) switch
            {
                // W C# tekst jest w cudzysłowach.
                ".cs" => "\"([^\"\\n]*)\"",
                // W JavaScript jest w apostrofach, zwykłych albo odwróconych.
                ".js" => "['`]([^'`\\n]*)['`]",
                // W HTML jest między znacznikami, w atrybucie aria-label albo w apostrofach.
                ".html" => ">([^<>]+)(?=<)| aria-label=\"(?<1>[^\"]+)|'(?<1>[^'\\n]*)'",
                // Inne pliki nie mają tekstów dla użytkownika.
                _ => null
            }
            // Dlatego je pomijamy.
            where pattern is not null
            from text in ProjectFiles.Find(ReadCode(path), pattern)
            // Miejsca na wartości, na przykład {limit}, dzielą tekst na kawałki.
            from part in Regex.Split(Squeeze(text), "\\$?\\{[^}]*\\}")
            // Pojedyncze słowa to zwykle nazwy techniczne. Sprawdzamy zdania.
            where part.Trim().Contains(' ') && !specs.Contains(part.Trim())
            select $"{path}: {part.Trim()}");
    }

    /// <summary>Po co: lista książek na start jest taka sama w kodzie i w spec-kit.</summary>
    [Fact]
    public void StartingBooksMatchTheTable() => Assert.Equal(
        // Wiersze tabeli: numer, tytuł i autor.
        ProjectFiles.Find(ProjectFiles.Read(Specs + "01-data/data-model.md"), "^\\| (\\d+ \\| [^|]+ \\| [^|]+) \\|$"),
        // Książki z kodu zapisane tak samo.
        StartingBooks.Create().Select((book, index) => $"{index + 1} | {book.Title} | {book.Author}"));

    /// <summary>Po co: tabela ustawień w spec-kit zgadza się z plikami appsettings.</summary>
    [Fact]
    public void SettingsMatchTheTable()
    {
        // Ustawienia dla każdego trybu.
        var common = ReadSettings("appsettings.json");
        // Ustawienia tylko dla komputera programisty.
        var development = ReadSettings("appsettings.Development.json");
        // Wiersze tabeli: nazwa i dwie wartości.
        var table = ProjectFiles.Find(ProjectFiles.Read(Specs + "05-hosting/contracts/configuration.md"), "^\\| (`[A-Z][\\w:.]+` \\| [^|]+ \\| [^|]*)\\|");

        // Tak powinny wyglądać te wiersze.
        var expected = common.Keys.Union(development.Keys)
            .Select(key => $"`{key}` | {common.GetValueOrDefault(key, "brak")} | {development.GetValueOrDefault(key, "")}".TrimEnd() + " ");

        // Obie listy muszą być takie same.
        Assert.Equal(expected.Order(), table.Order());
    }

    /// <summary>Po co: tabela pakietów w spec-kit ma te same nazwy i wersje co projekt.</summary>
    [Fact]
    public void PackagesMatchTheTable()
    {
        // Pakiety z pliku, w którym są ich wersje.
        var packages = XDocument.Parse(ProjectFiles.Read("Directory.Packages.props")).Descendants("PackageVersion")
            .Select(package => $"`{package.Attribute("Include")!.Value}` | {package.Attribute("Version")!.Value}");
        // Pakiety z planu.
        var table = ProjectFiles.Find(ProjectFiles.Read(Specs + "plan.md"), "^\\| (`[\\w.-]+` \\| \\d[\\d.]+) \\|");

        // Obie listy muszą być takie same.
        Assert.Equal(packages.Order(), table.Order());
    }

    /// <summary>
    /// Po co: nazywa role tak jak w tabeli adresów.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście tabeli adresów.</remarks>
    /// <param name="roles">Role, które mogą wejść.</param>
    /// <returns>Nazwy po przecinku albo „zalogowany”, gdy wejść może każda rola.</returns>
    private static string NameRoles(Role[] roles) =>
        roles.Length == Enum.GetValues<Role>().Length ? "zalogowany" : string.Join(", ", roles.Select(role => role.ToApiName()));

    /// <summary>
    /// Po co: czyta kod i usuwa z niego komentarze.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach, które szukają czegoś w samym kodzie. Używa jej też test wyglądu stron z folderu docs.</remarks>
    /// <param name="path">Ścieżka pliku.</param>
    /// <returns>Kod bez komentarzy.</returns>
    public static string ReadCode(string path) =>
        // Najpierw komentarze, które mogą zajmować wiele linijek, a potem te od dwóch ukośników do końca linijki.
        Regex.Replace(Regex.Replace(ProjectFiles.Read(path), "/\\*.*?\\*/|<!--.*?-->", "", RegexOptions.Singleline), "(?<=^|\\s)//.*", "", RegexOptions.Multiline);

    /// <summary>
    /// Po co: zamienia końce linii i wiele spacji na jedną spację.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: przy porównywaniu tekstów, które w jednym miejscu są w jednej linijce, a w innym w kilku. Używają jej też testy stron z folderu docs.</remarks>
    /// <param name="text">Dowolny tekst.</param>
    /// <returns>Ten sam tekst w jednej linijce.</returns>
    public static string Squeeze(string text) =>
        // Po otwartym nawiasie spacja też jest zbędna.
        Regex.Replace(text, "\\s+", " ").Replace("( ", "(");

    /// <summary>
    /// Po co: czyta plik z ustawieniami tak samo, jak robi to program.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście tabeli ustawień.</remarks>
    /// <param name="file">Nazwa pliku.</param>
    /// <returns>Nazwy ustawień, na przykład „Tokens:Issuer”, i ich wartości zapisane tak jak w tabeli.</returns>
    private static Dictionary<string, string> ReadSettings(string file)
    {
        // Treść pliku zamieniona na bajty, bo tego oczekuje czytnik ustawień.
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(ProjectFiles.Read($"src/Biblioteka.Api/{file}")));
        // Zostawiamy tylko ustawienia z wartością. Pozostałe to nazwy grup. Słowo True piszemy małą literą, jak w pliku.
        return new ConfigurationBuilder().AddJsonStream(stream).Build().AsEnumerable().Where(setting => setting.Value is not null)
            .ToDictionary(setting => setting.Key, setting => $"`{setting.Value!.Replace("True", "true")}`");
    }
}
