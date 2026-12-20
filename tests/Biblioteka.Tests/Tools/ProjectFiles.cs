// Wyrażenia regularne, czyli wzory do szukania w tekście.
using System.Text.RegularExpressions;

// Szufladka na narzędzia, z których korzystają testy.
namespace Biblioteka.Tests.Tools;

/// <summary>
/// Po co: czyta pliki projektu: kod, dokumenty i kolekcje Postmana.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: testy z folderu Project porównują dzięki niej kod ze spec-kit.
/// Ścieżki liczymy od głównego folderu i piszemy z ukośnikami, na przykład „src/Biblioteka.Api/Program.cs”.
/// </remarks>
public static class ProjectFiles
{
    /// <summary>Foldery, które tworzą programy, a nie ludzie. Nie zaglądamy do nich.</summary>
    private static readonly string[] Generated = [".git", ".vs", "bin", "obj", "TestResults"];

    /// <summary>Główny folder projektu na dysku.</summary>
    private static readonly string Root = FindRoot();

    /// <summary>Wszystkie pliki projektu.</summary>
    public static IReadOnlyList<string> All { get; } =
        [.. Walk(Root).Select(path => Path.GetRelativePath(Root, path).Replace('\\', '/')).Order(StringComparer.Ordinal)];

    /// <summary>Wszystkie dokumenty napisane dla tego projektu. Licencja cudzej biblioteki do nich nie należy.</summary>
    public static IReadOnlyList<string> Documents { get; } =
        [.. All.Where(path => path.EndsWith(".md") && !path.Contains("/lib/"))];

    /// <summary>Treść całego spec-kit jako jeden tekst.</summary>
    public static string SpecKit { get; } = string.Join('\n', Documents.Where(path => path.StartsWith("specs/")).Select(Read));

    /// <summary>
    /// Po co: czyta cały plik.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w każdym teście, który coś porównuje. Każdy koniec linii zamieniamy na jeden znak, żeby wzory były prostsze.</remarks>
    /// <param name="path">Ścieżka pliku.</param>
    /// <returns>Treść pliku.</returns>
    public static string Read(string path) => File.ReadAllText(Path.Combine(Root, path)).ReplaceLineEndings("\n");

    /// <summary>
    /// Po co: szuka pliku, na który wskazuje odnośnik w dokumencie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: odnośniki liczą się od folderu dokumentu, na przykład „../spec.md”, a my potrzebujemy ścieżki od głównego folderu.</remarks>
    /// <param name="document">Dokument, w którym jest odnośnik.</param>
    /// <param name="link">Adres z odnośnika.</param>
    /// <returns>Ścieżka liczona od głównego folderu.</returns>
    public static string Resolve(string document, string link) =>
        Path.GetRelativePath(Root, Path.GetFullPath(Path.Combine(Root, Path.GetDirectoryName(document)!, link))).Replace('\\', '/');

    /// <summary>
    /// Po co: wyciąga z tekstu wszystkie kawałki pasujące do wzoru.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w prawie każdym teście z folderu Project, na przykład żeby znaleźć wszystkie odnośniki.</remarks>
    /// <param name="text">Przeszukiwany tekst.</param>
    /// <param name="pattern">Wzór. Interesuje nas tylko to, co pasuje do jego pierwszego nawiasu.</param>
    /// <returns>Znalezione kawałki, w kolejności z tekstu.</returns>
    public static IEnumerable<string> Find(string text, string pattern) =>
        Regex.Matches(text, pattern, RegexOptions.Multiline).Select(match => match.Groups[1].Value);

    /// <summary>
    /// Po co: kończy test błędem, jeśli znalazły się jakieś problemy, i wypisuje je wszystkie naraz.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach z folderu Project. Widać wtedy całą listę rzeczy do poprawienia, a nie tylko pierwszą.</remarks>
    /// <param name="problems">Opisy problemów. Pusta lista znaczy, że wszystko jest w porządku.</param>
    public static void ExpectNone(IEnumerable<string> problems)
    {
        // Każdy problem w osobnej linijce.
        var list = string.Join('\n', problems.Distinct());
        // Pusty tekst to brak problemów.
        Assert.True(list.Length == 0, list);
    }

    /// <summary>
    /// Po co: znajduje główny folder projektu.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: raz, przy pierwszym użyciu klasy. Program z testami działa głęboko w folderze bin, więc szukamy coraz wyżej.</remarks>
    /// <returns>Pełna ścieżka na dysku.</returns>
    private static string FindRoot()
    {
        // Zaczynamy tam, gdzie leży program z testami.
        var folder = new DirectoryInfo(AppContext.BaseDirectory);

        // Główny folder poznajemy po pliku rozwiązania.
        while (!File.Exists(Path.Combine(folder.FullName, "CS_AUTH_EXAMPLE.slnx")))
        {
            // Idziemy piętro wyżej.
            folder = folder.Parent ?? throw new InvalidOperationException("Nie widać głównego folderu projektu.");
        }

        // Znaleziony folder.
        return folder.FullName;
    }

    /// <summary>
    /// Po co: wypisuje pliki z folderu i ze wszystkich jego podfolderów.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: przy tworzeniu listy <see cref="All"/>. Metoda woła samą siebie dla każdego podfolderu. Pliki z końcówką .user to prywatne ustawienia Visual Studio, więc je pomija.</remarks>
    /// <param name="folder">Folder na dysku.</param>
    /// <returns>Pełne ścieżki plików.</returns>
    private static IEnumerable<string> Walk(string folder) =>
        Directory.EnumerateFiles(folder).Where(path => !path.EndsWith(".user")).Concat(
            Directory.EnumerateDirectories(folder).Where(path => !Generated.Contains(Path.GetFileName(path))).SelectMany(Walk));
}
