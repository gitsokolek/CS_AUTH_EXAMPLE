// Zamiana zapisów takich jak &nbsp; na zwykłe znaki.
using System.Net;
// Wyrażenia regularne, czyli wzory do szukania w tekście.
using System.Text.RegularExpressions;
// Sprawdzanie, czy każdy otwarty znacznik jest zamknięty.
using System.Xml.Linq;
// Czytanie plików projektu.
using Biblioteka.Tests.Tools;

// Szufladka na testy, które porównują projekt z jego opisem.
namespace Biblioteka.Tests.Project;

/// <summary>
/// Po co: pilnuje, żeby dokumentację HTML z folderu docs dało się odtworzyć ze spec-kit i żeby mówiła prawdę (wymagania od 10.1 do 10.11).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test. Czytają tylko pliki, więc nie otwierają przeglądarki.</remarks>
public sealed class DocsTests
{
    /// <summary>Wzór na treść strony, czyli wszystko między jej nagłówkiem a końcem części main. Używa go też test komentarzy.</summary>
    public const string Content = "(?<=</header>).*(?=</main>)";

    /// <summary>Wzór na CSS zapisany na stronie. Używa go też test komentarzy.</summary>
    public const string Styles = "(?<=<style>).*(?=</style>)";

    /// <summary>Folder ze stronami.</summary>
    private const string Docs = "docs/";

    /// <summary>Folder z ich opisem.</summary>
    private const string Contracts = "specs/001-biblioteka/10-docs/contracts/";

    /// <summary>Zamiana HTML-a na Markdown: wzór i to, co wstawiamy w jego miejsce. Znacznik, którego tu nie ma, zostaje w tekście i test się nie udaje.</summary>
    private static readonly (string Tag, string Mark)[] Marks =
    [
        // Tabela nazywa się tak jak nagłówek, pod którym stoi. Gdy nie ma nazwy albo ma inną, zostaje bez zmian.
        ("([^<>]+)(</h[23]>(?:(?!</h[23]>).)*?)<table aria-label=\"\\1\">", "$1$2\n"),
        // Dział, punkt i podpunkt wymagań. Numer w adresie musi być taki sam jak numer, który widać.
        ("<section id=\"dzial-(\\d+)\">\\s*<h2><span class=\"nr\">\\1\\. </span>", "\n## $1. "),
        ("<li id=\"p(\\d+)-(\\d+)\"><span class=\"nr\">\\1\\.\\2 </span>", "\n<a id=\"p$1-$2\"></a>**$1.$2** "),
        ("<li id=\"p\\d+-\\d+([a-z])\"><span class=\"nr\">\\1\\) </span>", "\n- $1) "),
        // Odnośnik.
        ("<a href=\"([^\"]+)\">(.*?)</a>", "[$2]($1)"),
        // Nagłówki.
        ("<h2>", "\n## "),
        ("<h3>", "\n### "),
        // Punkt zwykłej listy.
        ("<li>", "\n- "),
        // Wyróżnione pudełko.
        ("<div class=\"notka\">\\s*<p>", "\n> "),
        // Polecenie do wpisania w konsoli.
        ("<pre><code>", "\n```powershell\n"),
        ("</code></pre>", "\n```\n"),
        // Wiersz tabeli i jego komórki.
        ("<tr>", "\n|"),
        ("<th scope=\"col\">|<td>", " "),
        ("</th>|</td>", " |"),
        // Wyróżnienia w środku zdania.
        ("</?code>", "`"),
        ("</?strong>", "**"),
        ("</?em>", "*"),
        // Pozostałe znaczniki tylko dzielą tekst na kawałki.
        ("</?(?:p|ul|ol|thead|tbody)>|<ol class=\"podpunkty\">|</(?:h2|h3|li|tr|table|div|section)>", "\n")
    ];

    /// <summary>Strony z treścią, prosto z tabeli w spec-kit: plik, tytuł, podtytuł i dokument, z którego powstały.</summary>
    public static TheoryData<string, string, string, string> Pages { get; } = new(
        Regex.Matches(ProjectFiles.Read(Contracts + "pages.md"), "^\\| `([^`]+\\.html)` \\| (.+) \\| (.+) \\| \\[.+\\]\\((.+)\\) \\|$", RegexOptions.Multiline)
            .Select(row => (row.Groups[1].Value, row.Groups[2].Value, row.Groups[3].Value, ProjectFiles.Resolve(Contracts + "pages.md", row.Groups[4].Value))));

    /// <summary>Po co: strona główna ma dokładnie te znaczniki i teksty, które są w spec-kit.</summary>
    [Fact]
    public void IndexMatchesTheContract() => Assert.Equal(ReadExample("Strona główna"), ReadPage("index.html"));

    /// <summary>Po co: każda strona z treścią ma szkielet z kontraktu i te same słowa co dokument, z którego powstała.</summary>
    /// <param name="file">Plik strony.</param>
    /// <param name="title">Tytuł.</param>
    /// <param name="subtitle">Podtytuł.</param>
    /// <param name="source">Dokument z treścią.</param>
    [Theory]
    [MemberData(nameof(Pages))]
    public void PageMatchesItsDescription(string file, string title, string subtitle, string source)
    {
        // Cała strona w jednej linijce.
        var page = ReadPage(file);
        // Szkielet z wpisanym tytułem i podtytułem.
        var frame = ReadExample("Szkielet strony z treścią").Replace("{tytuł}", title).Replace("{podtytuł}", subtitle);

        // Poza treścią strona jest dokładnie taka jak szkielet.
        Assert.Equal(frame, Regex.Replace(page, Content, " {treść} "));

        // Treść strony zamieniona na Markdown.
        var actual = ToMarkdown(Regex.Match(page, Content).Value);
        // Treść dokumentu, czyli wszystko pod kreską. Puste linijki i kreski pod nagłówkami tabel pomijamy, a \* to zwykła gwiazdka.
        // W odnośniku do innej strony zostaje sama nazwa pliku, bo strony leżą w jednym folderze.
        var expected = ProjectFiles.Read(source).Split("\n---\n", 2)[1].Split('\n')
            .Where(line => line.Length > 0 && !line.StartsWith("|---")).Select(line => line.Replace("\\*", "*").Replace($"](../../../../{Docs}", "](")).ToList();

        // Ile linijek od początku jest takich samych?
        var same = expected.Zip(actual).TakeWhile(pair => pair.First == pair.Second).Count();
        // Powinny być wszystkie. Jeśli nie są, pokazujemy pierwszą, która się różni.
        Assert.True(same == Math.Max(expected.Count, actual.Count), $"{source}: {expected.ElementAtOrDefault(same)}\n{file}: {actual.ElementAtOrDefault(same)}");
    }

    /// <summary>Po co: wygląd stron jest opisany reguła po regule: wspólny plik i reguły zapisane na stronach.</summary>
    [Fact]
    public void DocsStylesMatchTheirContract()
    {
        // CSS z każdego pliku: cały plik .css albo to, co strona ma w elemencie <style>. Strony bez własnego CSS pomijamy.
        var written =
            from path in ProjectFiles.All
            where path.StartsWith(Docs)
            let code = ContractTests.ReadCode(path)
            let css = path.EndsWith(".css") ? code : Regex.Match(code, Styles, RegexOptions.Singleline).Value
            where css.Length > 0
            select $"{path[Docs.Length..]} {css}";
        // To samo ze spec-kit: nazwa pliku z nagłówka i blok, który pod nim stoi.
        var described = Regex.Matches(ProjectFiles.Read(Contracts + "styles.md"), "^## `([^`]+)`$.*?^```css$(.*?)^```$", RegexOptions.Multiline | RegexOptions.Singleline)
            .Select(style => $"{style.Groups[1].Value} {style.Groups[2].Value}");

        // Porównujemy kawałek po kawałku. Kolejność ma znaczenie, bo w CSS wygrywa późniejsza reguła.
        Assert.Equal(described.SelectMany(SplitCss), written.SelectMany(SplitCss));
    }

    /// <summary>Po co: każda strona z folderu docs ma kafelek na stronie głównej i dwa odnośniki z powrotem.</summary>
    [Fact]
    public void EveryPageIsOneClickFromTheIndex()
    {
        // Nazwy wszystkich stron oprócz głównej.
        var pages = ProjectFiles.All.Where(path => path.StartsWith(Docs) && path.EndsWith(".html")).Select(path => path[Docs.Length..]).Except(["index.html"]).Order().ToList();

        // Wszystkie są w tabeli w spec-kit.
        Assert.Equal(pages, Pages.Select(row => row.Data.Item1).Order());
        // Do każdej prowadzi kafelek, a żaden kafelek nie prowadzi donikąd.
        Assert.Equal(pages, ProjectFiles.Find(ReadPage("index.html"), "<a class=\"kafelek\" href=\"([^\"]+)\">").Order());
        // Z każdej można wrócić: strzałką z paska na górze i ze stopki.
        ProjectFiles.ExpectNone(pages.Where(page => ProjectFiles.Find(ReadPage(page), "<a [^>]*(href=\"index\\.html\")").Count() != 2)
            .Select(page => $"Strona {page} powinna mieć dwa odnośniki do strony głównej"));
    }

    /// <summary>Po co: numery linii podane w opisie plików prowadzą do właściwych miejsc w kodzie.</summary>
    [Fact]
    public void LineNumbersAreTrue()
    {
        // Opis plików ze spec-kit: nad kreską jest tabela numerów, a pod kreską treść strony.
        var parts = ProjectFiles.Read(Contracts + "opis-plikow.md").Split("\n---\n", 2);
        // Wiersze tabeli: plik, numer linii i początek tego, co w niej stoi.
        var table = Regex.Matches(parts[0], "^\\| `([^`]+)` \\| (\\d+) \\| `(.+)` \\|$", RegexOptions.Multiline)
            .Select(row => (File: row.Groups[1].Value, Number: int.Parse(row.Groups[2].Value), Text: row.Groups[3].Value)).ToList();

        // Sprawdzamy każdy numer w kodzie.
        ProjectFiles.ExpectNone(
            from row in table
            // W opisie ścieżki są skrócone, więc szukamy pliku po końcówce.
            let path = ProjectFiles.All.Single(path => $"/{path}".EndsWith($"/{row.File}"))
            // Linie liczymy od jedynki, a komputer liczy od zera.
            let line = ProjectFiles.Read(path).Split('\n').ElementAtOrDefault(row.Number - 1) ?? ""
            where !line.Trim().StartsWith(row.Text)
            select $"{row.File}, linia {row.Number}: miało tam być „{row.Text}”, a jest „{line.Trim()}”");

        // Treść strony wymienia te same numery w tej samej kolejności.
        Assert.Equal(table.Select(row => $"{row.Number}"), ProjectFiles.Find(parts[1], "(?:\\(|–|\\.cs |linia )(\\d+)(?=[),–])"));
    }

    /// <summary>Po co: plik readme.md ma nazwę z małych liter i odnośnik do strony głównej dokumentacji (wymagania 10.7 i 10.9).</summary>
    [Fact]
    public void ReadmeLeadsToTheDocs()
    {
        // Lista plików podaje nazwę dokładnie tak, jak jest zapisana na dysku, więc README.md tu nie pasuje.
        Assert.Contains("readme.md", ProjectFiles.All);
        // W środku jest odnośnik do strony głównej.
        Assert.Contains($"]({Docs}index.html)", ProjectFiles.Read("readme.md"));
    }

    /// <summary>Po co: strona o uruchamianiu podaje prawdziwe polecenie, adres i port serwera oraz skrót, którym się go wyłącza (wymaganie 10.11).</summary>
    [Fact]
    public void ServerPageTellsTheTruth()
    {
        // Z tego pliku polecenie dotnet run bierze adres serwera.
        const string Settings = "/Properties/launchSettings.json";
        // Folder programu, czyli to, co w nazwie pliku stoi przed tą końcówką.
        var program = ProjectFiles.All.Single(path => path.EndsWith(Settings))[..^Settings.Length];
        // Prawdziwy adres serwera.
        var address = ProjectFiles.Find(ProjectFiles.Read(program + Settings), "\"applicationUrl\": \"([^\"]+)\"").Single();
        // Strona, którą sprawdzamy.
        var page = ReadPage("uruchamianie_i_wyłączanie.html");

        // Muszą na niej być: polecenie, adres, port i skrót.
        ProjectFiles.ExpectNone(
            from text in new[] { $"<code>dotnet run --project {program}</code>", $"<code>{address}</code>", $"<strong>{new Uri(address).Port}</strong>", "<strong>Ctrl + C</strong>" }
            // Zostawiamy to, czego brakuje.
            where !page.Contains(text)
            select $"Na stronie o uruchamianiu powinno być: {text}");
    }

    /// <summary>
    /// Po co: czyta stronę bez komentarzy i bez jej własnego CSS, zapisaną w jednej linijce.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach powyżej, bo w spec-kit komentarzy nie ma, a CSS jest opisany osobno.</remarks>
    /// <param name="file">Plik z folderu docs.</param>
    /// <returns>Znaczniki i teksty strony.</returns>
    private static string ReadPage(string file) =>
        ContractTests.Squeeze(Regex.Replace(ProjectFiles.Read(Docs + file), "<!--.*?-->|<style>.*?</style>(?=\\s*</head>)", "", RegexOptions.Singleline)).Trim();

    /// <summary>
    /// Po co: czyta wzór strony ze spec-kit, zapisany w jednej linijce.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach strony głównej i szkieletu pozostałych stron.</remarks>
    /// <param name="heading">Nagłówek, pod którym stoi ten wzór.</param>
    /// <returns>Znaczniki i teksty.</returns>
    private static string ReadExample(string heading) =>
        ContractTests.Squeeze(Regex.Match(ProjectFiles.Read(Contracts + "pages.md"), $"^## {heading}$.*?^```html$(.*?)^```$", RegexOptions.Multiline | RegexOptions.Singleline).Groups[1].Value).Trim();

    /// <summary>
    /// Po co: dzieli CSS na kawałki: selektory, właściwości i klamry.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście wyglądu. Przy błędzie widać wtedy jedną właściwość, a nie cały plik.</remarks>
    /// <param name="css">Dowolny CSS.</param>
    /// <returns>Kawałki w tej samej kolejności.</returns>
    private static string[] SplitCss(string css) => Regex.Split(ContractTests.Squeeze(css).Trim(), "(?<=[;{}]) ");

    /// <summary>
    /// Po co: zamienia treść strony na Markdown, czyli robi odwrotność tabeli zamian ze spec-kit.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście <see cref="PageMatchesItsDescription"/>, żeby porównać stronę z dokumentem.</remarks>
    /// <param name="content">Treść strony w HTML-u, w jednej linijce.</param>
    /// <returns>Niepuste linijki Markdownu.</returns>
    private static List<string> ToMarkdown(string content)
    {
        // Czytnik XML zgłosi błąd, gdy jakiś znacznik nie jest zamknięty. Zapisu &nbsp; nie zna, więc dajemy mu zwykłą spację.
        Assert.NotNull(XElement.Parse($"<main>{content.Replace("&nbsp;", " ")}</main>"));

        // Numery w zwykłej liście dopisuje sama przeglądarka, więc tutaj robimy to za nią: numer to liczba punktów do tego miejsca.
        content = Regex.Replace(content, "<ol>.*?</ol>", list =>
            Regex.Replace(list.Value, "<li>", item => $"\n{Regex.Count(list.Value[..item.Index], "<li>") + 1}. "));

        // Zamieniamy po kolei każdy rodzaj znacznika.
        foreach (var (tag, mark) in Marks)
        {
            // Tam, gdzie był znacznik, wstawiamy znak Markdownu.
            content = Regex.Replace(content, tag, mark);
        }

        // Zapis &nbsp; i podobne stają się zwykłymi znakami. Na koniec wyrzucamy zbędne spacje i puste linijki.
        return [.. WebUtility.HtmlDecode(content).Split('\n').Select(line => ContractTests.Squeeze(line).Trim()).Where(line => line.Length > 0)];
    }
}
