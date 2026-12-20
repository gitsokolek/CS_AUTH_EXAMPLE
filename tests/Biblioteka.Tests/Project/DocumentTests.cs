// Wyrażenia regularne, czyli wzory do szukania w tekście.
using System.Text.RegularExpressions;
// Czytanie plików projektu.
using Biblioteka.Tests.Tools;

// Szufladka na testy, które porównują projekt z jego opisem.
namespace Biblioteka.Tests.Project;

/// <summary>
/// Po co: pilnuje, żeby dokumenty spec-kit były kompletne, krótkie i dobrze ze sobą połączone (wymagania od 8.1 do 8.4).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test. Czytają tylko pliki, więc nie włączają programu.</remarks>
public sealed class DocumentTests
{
    /// <summary>Najdłuższy dozwolony dokument. Tyle znaków zmieści się w pamięci nawet skromnego AI (wymaganie 8.2).</summary>
    private const int MaxLength = 12_000;

    /// <summary>Dokumenty, które według standardu spec-kit ma każdy moduł.</summary>
    private static readonly string[] Standard = ["spec.md", "plan.md", "research.md", "data-model.md", "quickstart.md", "tasks.md"];

    /// <summary>Gdzie leżą opisy wszystkich testów.</summary>
    private const string TestContracts = "specs/001-biblioteka/08-tests/contracts/tests-";

    /// <summary>Tabele śledzenia: najpierw wymagania użytkownika, a potem wymagania szczegółowe (FR).</summary>
    private static readonly string[] Traceability = ["specs/traceability.md", "specs/001-biblioteka/traceability.md"];

    /// <summary>Po co: cała aplikacja i każdy moduł mają komplet dokumentów i co najmniej jeden kontrakt (wymaganie 8.1).</summary>
    [Fact]
    public void EveryModuleHasAllDocuments()
    {
        // Foldery, w których leży jakikolwiek dokument aplikacji, na przykład „01-data/”. Pusty tekst to cała aplikacja.
        var modules = ProjectFiles.Find(string.Join('\n', ProjectFiles.Documents), "^specs/001-biblioteka/(\\d\\d-[^/]+/)").Append("").Distinct();

        // Szukamy brakujących plików.
        ProjectFiles.ExpectNone(
            // Bierzemy po kolei każdy moduł.
            from module in modules
            // Jego folder.
            let folder = $"specs/001-biblioteka/{module}"
            // Sprawdzamy każdy dokument ze standardu, a dodatkowo to, czy jest choć jeden kontrakt.
            from missing in Standard.Where(name => !ProjectFiles.Documents.Contains(folder + name))
                .Concat(ProjectFiles.Documents.Any(path => path.StartsWith(folder + "contracts/")) ? [] : ["contracts/"])
            // Tego brakuje.
            select $"Brakuje pliku {folder}{missing}");
    }

    /// <summary>Po co: żaden dokument nie urósł zbyt wielki (wymaganie 8.2).</summary>
    [Fact]
    public void DocumentsAreShort() => ProjectFiles.ExpectNone(
        // Mierzymy każdy dokument.
        from path in ProjectFiles.Documents
        let length = ProjectFiles.Read(path).Length
        // Zostawiamy tylko za długie.
        where length > MaxLength
        select $"{path} ma {length} znaków, a może mieć najwyżej {MaxLength}. Podziel go na mniejsze.");

    /// <summary>Po co: każdy odnośnik prowadzi do pliku i nagłówka, który istnieje.</summary>
    [Fact]
    public void EveryLinkWorks() => ProjectFiles.ExpectNone(
        // Przeglądamy wszystkie odnośniki we wszystkich dokumentach.
        from document in ProjectFiles.Documents
        from link in FindLinks(document)
        // Zostawiamy tylko zepsute.
        where !Works(link.File, link.Anchor)
        select $"{document}: zepsuty odnośnik {link.File}#{link.Anchor}");

    /// <summary>Po co: do każdego dokumentu da się dojść, klikając od readme.md. Nie ma zapomnianych plików.</summary>
    [Fact]
    public void EveryDocumentCanBeReached()
    {
        // Dokumenty, do których już dotarliśmy.
        var reached = new HashSet<string> { "readme.md" };
        // Dokumenty, w których jeszcze nie szukaliśmy odnośników.
        var waiting = new Queue<string>(reached);

        // Przeglądamy je, dopóki jakieś czekają.
        while (waiting.TryDequeue(out var document))
        {
            // Każdy nowy dokument dopisujemy do odwiedzonych i ustawiamy w kolejce.
            foreach (var found in FindLinks(document).Select(link => link.File).Where(ProjectFiles.Documents.Contains).Where(reached.Add))
            {
                // Kolejka pilnuje, żebyśmy sprawdzili każdy dokument dokładnie raz.
                waiting.Enqueue(found);
            }
        }

        // Dokumenty, do których nic nie prowadzi.
        ProjectFiles.ExpectNone(ProjectFiles.Documents.Except(reached));
    }

    /// <summary>Po co: każde wymaganie użytkownika ma wiersz w tabeli śledzenia: z odnośnikiem do opisu i ze sposobem sprawdzenia (wymagania 8.3 i 10.8).</summary>
    [Fact]
    public void EveryRequirementIsTraced()
    {
        // Kotwice przy wymaganiach, na przykład p4-3 dla punktu 4.3.
        var requirements = ProjectFiles.Find(ProjectFiles.Read("specs/requirements.md"), "<a id=\"(p\\d+-\\d+)\">");
        // Wiersze tabeli śledzenia: kotwica, odnośnik do opisu i sposób sprawdzenia. Wiersz, w którym czegoś brakuje, nie pasuje do wzoru.
        var traced = ProjectFiles.Find(ProjectFiles.Read(Traceability[0]), "^\\| \\[[\\d.]+\\]\\(requirements\\.md#(p\\d+-\\d+)\\) \\| [^|]*\\]\\([^|]+\\)[^|]* \\| [^|]+ \\|$");

        // Te same numery w tej samej kolejności.
        Assert.Equal(requirements, traced);
    }

    /// <summary>Po co: każde wymaganie szczegółowe (FR) ma jedną definicję i wiersz w tabeli śledzenia.</summary>
    [Fact]
    public void EveryFunctionIsDefinedOnceAndTraced()
    {
        // Definicje w specyfikacjach wyglądają tak: „- **FR-203**: treść”.
        var defined = ProjectFiles.Find(ProjectFiles.SpecKit, "^- \\*\\*(FR-\\d+)\\*\\*:").ToList();
        // Numery na początku wierszy tabeli śledzenia.
        var traced = ProjectFiles.Find(ProjectFiles.Read(Traceability[1]), "^\\| \\[?(FR-\\d+)").ToList();

        // Żaden numer się nie powtarza.
        Assert.Equal(defined.Distinct(), defined);
        // Tabela śledzenia ma dokładnie te same numery.
        Assert.Equal(defined.Order(), traced.Order());
        // Nikt nie powołuje się na numer, którego nie ma. Ciąg „xx” to skrót całej grupy, na przykład FR-2xx.
        ProjectFiles.ExpectNone(ProjectFiles.Find(ProjectFiles.SpecKit, "(FR-\\d{3,})").Except(defined));
    }

    /// <summary>Po co: każdy test ma opis w spec-kit, a tabela śledzenia powołuje się tylko na testy, które istnieją.</summary>
    [Fact]
    public void TestsMatchTheirDescriptions()
    {
        // Nazwy testów prosto z kodu.
        var tests = ProjectFiles.All.Where(path => path.StartsWith("tests/") && path.EndsWith("Tests.cs"))
            .SelectMany(path => ProjectFiles.Find(ProjectFiles.Read(path), "^    public (?:async )?(?:Task|void) (\\w+)\\(")).ToList();
        // Nazwy testów z opisów.
        var described = ProjectFiles.Documents.Where(path => path.StartsWith(TestContracts))
            .SelectMany(path => ProjectFiles.Find(ProjectFiles.Read(path), "^\\| `(\\w+)` \\|"));

        // Obie listy muszą być takie same.
        Assert.Equal(tests.Order(), described.Order());
        // Testy wymienione w tabelach śledzenia, czyli nazwy w odwróconych apostrofach zaczynające się wielką literą.
        ProjectFiles.ExpectNone(Traceability.SelectMany(path => ProjectFiles.Find(ProjectFiles.Read(path), "`([A-Z][a-z]+[A-Z]\\w+)`")).Except(tests));
    }

    /// <summary>Po co: każdy skill jest opisany w spec-kit: ma ten sam nagłówek i te same kroki (wymaganie 8.6).</summary>
    [Fact]
    public void SkillsMatchTheirContract()
    {
        // Opis wszystkich skilli.
        var contract = ProjectFiles.Read("specs/001-biblioteka/09-skills/contracts/skills.md");

        // Szukamy tego, czego w nim brakuje.
        ProjectFiles.ExpectNone(
            // Skill to plik SKILL.md w folderze o nazwie tego skilla.
            from path in ProjectFiles.Documents
            where path.EndsWith("/SKILL.md")
            let skill = ProjectFiles.Read(path)
            // Nagłówek między kreskami musi zaczynać się od nazwy folderu. Dalej są tytuły kroków.
            from text in ProjectFiles.Find(skill, "\\A(---\\n(?:.+\\n)+---\\n)").DefaultIfEmpty("---")
                .Append($"---\nname: {path.Split('/')[^2]}\n").Concat(ProjectFiles.Find(skill, "^## (.+)$"))
            // Zostawiamy tylko braki.
            where !contract.Contains(text)
            select $"{path}: w opisie skilli brakuje „{text}”");
    }

    /// <summary>
    /// Po co: znajduje w dokumencie wszystkie odnośniki do innych miejsc w projekcie.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach odnośników. Adresów internetowych nie sprawdzamy, żeby testy działały bez internetu.</remarks>
    /// <param name="document">Przeszukiwany dokument.</param>
    /// <returns>Plik i nagłówek, do którego prowadzi każdy odnośnik.</returns>
    private static IEnumerable<(string File, string Anchor)> FindLinks(string document) =>
        // Odnośnik wygląda tak: [tekst](adres#nagłówek).
        from link in ProjectFiles.Find(ProjectFiles.Read(document), "\\]\\(([^)\\s]+)\\)")
        // Pomijamy strony internetowe.
        where !link.StartsWith("https://")
        // Znak # oddziela plik od nagłówka.
        let parts = link.Split('#')
        // Sam nagłówek bez pliku oznacza ten sam dokument.
        select (parts[0].Length == 0 ? document : ProjectFiles.Resolve(document, parts[0]), parts.ElementAtOrDefault(1) ?? "");

    /// <summary>
    /// Po co: sprawdza, czy miejsce, do którego prowadzi odnośnik, istnieje.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście <see cref="EveryLinkWorks"/>.</remarks>
    /// <param name="file">Plik albo folder.</param>
    /// <param name="anchor">Nagłówek w tym pliku. Pusty tekst, gdy odnośnik prowadzi do całego pliku.</param>
    /// <returns>Prawda, gdy miejsce istnieje.</returns>
    private static bool Works(string file, string anchor)
    {
        // Odnośnik do folderu działa, gdy w folderze są jakieś pliki.
        if (anchor.Length == 0)
        {
            // Porównujemy też wielkość liter, bo na GitHubie ma znaczenie.
            return ProjectFiles.All.Any(path => path == file || path.StartsWith(file.TrimEnd('/') + "/"));
        }

        // Nagłówek można znaleźć tylko w dokumencie, który istnieje.
        return ProjectFiles.Documents.Contains(file)
            // Nagłówki zaczynają się znakiem #. GitHub tworzy z nich adresy, a kotwice <a id="..."> to adresy podane wprost.
            && ProjectFiles.Find(ProjectFiles.Read(file), "^#+ (.+)$").Select(ToAnchor)
                .Concat(ProjectFiles.Find(ProjectFiles.Read(file), "<a id=\"([^\"]+)\">")).Contains(anchor);
    }

    /// <summary>
    /// Po co: zamienia nagłówek na adres, tak samo jak GitHub.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w metodzie <see cref="Works"/>. Na przykład „Kto co może” to „kto-co-może”.</remarks>
    /// <param name="heading">Tekst nagłówka.</param>
    /// <returns>Adres nagłówka.</returns>
    private static string ToAnchor(string heading) =>
        // Zostają małe litery, cyfry, myślniki i podkreślenia, a spacje zamieniają się w myślniki.
        Regex.Replace(heading.ToLowerInvariant(), "[^\\p{L}\\p{N}_ -]", "").Replace(' ', '-');
}
