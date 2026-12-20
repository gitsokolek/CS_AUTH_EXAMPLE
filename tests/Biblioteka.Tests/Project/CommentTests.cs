// Wyrażenia regularne, czyli wzory do szukania w tekście.
using System.Text.RegularExpressions;
// Czytanie plików projektu.
using Biblioteka.Tests.Tools;

// Szufladka na testy, które porównują projekt z jego opisem.
namespace Biblioteka.Tests.Project;

/// <summary>
/// Po co: pilnuje, żeby cały kod był objaśniony komentarzami (wymaganie 7.3).
/// </summary>
/// <remarks>Gdzie i w jakim celu: uruchamia je okno testów w Visual Studio albo polecenie dotnet test. Metody <see cref="FindGaps"/> używa też test kolekcji Postmana.</remarks>
public sealed class CommentTests
{
    /// <summary>Po co: każda instrukcja w C#, JavaScript i CSS ma komentarz nad sobą albo na końcu linijki.</summary>
    [Fact]
    public void EveryStatementIsExplained() => ProjectFiles.ExpectNone(
        from path in CodeFiles(".cs", ".js", ".css", ".html")
        let text = ProjectFiles.Read(path)
        // Ze strony HTML bierzemy tylko CSS z elementu <style>. Gdy go nie ma, nie ma też czego sprawdzać.
        from line in FindGaps(path.EndsWith(".html") ? Regex.Match(text, DocsTests.Styles, RegexOptions.Singleline).Value : text)
        select $"{path}: {line}");

    /// <summary>Po co: każdy znacznik na stronie ma komentarz linijkę wyżej.</summary>
    [Fact]
    public void EveryTagIsExplained() => ProjectFiles.ExpectNone(
        from path in CodeFiles(".html", ".svg")
        let text = ProjectFiles.Read(path)
        // Treść stron z folderu docs to tekst do czytania, a nie kod, więc ją pomijamy.
        let tags = path.StartsWith("docs/") ? Regex.Replace(text, DocsTests.Content, "\n", RegexOptions.Singleline) : text
        // Szukamy linijek, które zaczynają się znacznikiem, a linijka nad nimi nie kończy się komentarzem.
        from line in ProjectFiles.Find(tags, "^(?<!-->\\n) *(<\\w.*)$")
        select $"{path}: {line}");

    /// <summary>Po co: opis każdej klasy, metody i funkcji mówi, po co ona jest oraz gdzie i w jakim celu się jej używa (wymaganie 7.3a).</summary>
    [Fact]
    public void EveryMethodSaysWhyAndWhere() => ProjectFiles.ExpectNone(
        from path in CodeFiles(".cs", ".js")
        // Metody z testami mają tylko „po co”, bo gdzie się ich używa, mówi opis całej klasy.
        where !path.EndsWith("Tests.cs")
        // Opis to linijki zaczynające się od /// albo od gwiazdki. Zaraz po nim, czasem za atrybutami, stoi klasa, metoda albo funkcja.
        from description in ProjectFiles.Find(ProjectFiles.Read(path),
            "((?:^ *(?:///|/?\\*).*\\n)+)(?:^ *\\[.*\\n)*^ *(?:.*\\b(?:class|record|enum|function)\\b|(?:public|private|protected)[^=\\n]*\\w(?:<\\w+>)?\\(|(?:async )?#?\\w+\\(.*\\) \\{$)")
        // Zostawiamy opisy, w których czegoś brakuje.
        where !description.Contains("Po co: ") || !description.Contains("Gdzie i w jakim celu: ")
        select $"{path}: {description.Trim()}");

    /// <summary>
    /// Po co: znajduje instrukcje bez komentarza.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w teście kodu i w teście skryptów Postmana.</remarks>
    /// <param name="code">Kod w C#, JavaScript albo CSS.</param>
    /// <returns>Linijki, którym brakuje komentarza.</returns>
    public static IEnumerable<string> FindGaps(string code)
    {
        // Teksty w potrójnych cudzysłowach skracamy do pustych, bo mogą mieć w środku średniki, klamry i ukośniki.
        code = Regex.Replace(code, "\"\"\".*?\"\"\"", "\"\"", RegexOptions.Singleline);
        // To samo robimy z pozostałymi tekstami: w cudzysłowach, w apostrofach i w odwróconych apostrofach.
        code = Regex.Replace(code, "\"(?:\\\\.|[^\"\\\\\\n])*\"|'(?:\\\\.|[^'\\\\\\n])*'|`[^`\\n]*`", "\"\"");
        // Komentarz /* ... */ zamieniamy na zwykły, żeby dalej był tylko jeden rodzaj.
        code = Regex.Replace(code, "/\\*.*?\\*/", "//", RegexOptions.Singleline);

        // Czy linijkę wyżej był komentarz?
        var explained = false;
        // Czy poprzednia instrukcja już się skończyła? Jeśli nie, to następna linijka jest jej dalszym ciągiem.
        var finished = true;

        // Idziemy linijka po linijce.
        foreach (var line in code.Split('\n').Select(line => line.Trim()))
        {
            // Ta linijka jest komentarzem, więc objaśnia następną.
            if (line.StartsWith("//"))
            {
                // Zapamiętujemy to.
                explained = true;
                // Więcej z tą linijką nie robimy.
                continue;
            }

            // Linijka, która tylko coś zamyka, na przykład „}” albo „} else {”, nie potrzebuje komentarza. Pusta też nie.
            var closing = line.Length == 0 || "}])".Contains(line[0]);

            // Nowa instrukcja bez komentarza nad sobą i bez komentarza na końcu to luka.
            if (finished && !closing && !explained && !line.Contains("//"))
            {
                // Dopisujemy ją do wyniku.
                yield return line;
            }

            // Atrybut, na przykład [Fact], należy do tego, co stoi pod nim, więc komentarz nad nim obejmuje oba.
            if (finished && line.StartsWith('[') && line.EndsWith(']'))
            {
                // Następna linijka korzysta z tego samego komentarza.
                continue;
            }

            // Komentarz objaśnia tylko jedną instrukcję.
            explained = false;
            // Instrukcja kończy się średnikiem albo klamrą. To, co stoi za nią, to już tylko komentarz.
            finished = closing || Regex.IsMatch(line, "[;{}](?:\\s*//.*)?$");
        }
    }

    /// <summary>
    /// Po co: podaje pliki z naszym kodem.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: w testach powyżej. Cudzą bibliotekę z folderu lib pomijamy.</remarks>
    /// <param name="extensions">Końcówki nazw, które nas interesują.</param>
    /// <returns>Ścieżki plików.</returns>
    private static IEnumerable<string> CodeFiles(params string[] extensions) => ProjectFiles.All.Where(path =>
        Regex.IsMatch(path, "^(?:src|tests|docs)/") && !path.Contains("/lib/") && extensions.Contains(Path.GetExtension(path)));
}
