// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: 20 książek, które są w bibliotece od samego początku (wymaganie 5.1).
/// </summary>
/// <remarks>Gdzie i w jakim celu: <see cref="DatabaseSetup"/> wkłada je do pustej bazy przy starcie programu.</remarks>
public static class StartingBooks
{
    /// <summary>
    /// Po co: tworzy świeżą listę książek.
    /// </summary>
    /// <remarks>Gdzie i w jakim celu: woła ją <see cref="DatabaseSetup.FillDatabaseAsync"/>, żeby biblioteka nie była pusta.</remarks>
    /// <returns>Lista 20 książek gotowych do zapisania w bazie.</returns>
    public static List<Book> Create() =>
    [
        // Każda linijka poniżej to jedna książka: najpierw tytuł, potem autor.
        new() { Title = "Akademia pana Kleksa", Author = "Jan Brzechwa" },
        new() { Title = "Ania z Zielonego Wzgórza", Author = "Lucy Maud Montgomery" },
        new() { Title = "Bajki robotów", Author = "Stanisław Lem" },
        new() { Title = "Chłopcy z Placu Broni", Author = "Ferenc Molnár" },
        new() { Title = "Dzieci z Bullerbyn", Author = "Astrid Lindgren" },
        new() { Title = "Harry Potter i Kamień Filozoficzny", Author = "J.K. Rowling" },
        new() { Title = "Hobbit, czyli tam i z powrotem", Author = "J.R.R. Tolkien" },
        new() { Title = "Karolcia", Author = "Maria Krüger" },
        new() { Title = "Król Maciuś Pierwszy", Author = "Janusz Korczak" },
        new() { Title = "Krzyżacy", Author = "Henryk Sienkiewicz" },
        new() { Title = "Kubuś Puchatek", Author = "A.A. Milne" },
        new() { Title = "Lalka", Author = "Bolesław Prus" },
        new() { Title = "Lew, czarownica i stara szafa", Author = "C.S. Lewis" },
        new() { Title = "Mały Książę", Author = "Antoine de Saint-Exupéry" },
        new() { Title = "Pan Tadeusz", Author = "Adam Mickiewicz" },
        new() { Title = "Pinokio", Author = "Carlo Collodi" },
        new() { Title = "Przygody Tomka Sawyera", Author = "Mark Twain" },
        new() { Title = "Tajemniczy ogród", Author = "Frances Hodgson Burnett" },
        new() { Title = "W osiemdziesiąt dni dookoła świata", Author = "Juliusz Verne" },
        new() { Title = "W pustyni i w puszczy", Author = "Henryk Sienkiewicz" }
    ];
}
