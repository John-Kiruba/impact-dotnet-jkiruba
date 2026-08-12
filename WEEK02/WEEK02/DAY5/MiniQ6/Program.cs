public class Book
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int Year { get; set; }
    public bool IsAvailable { get; set; }
}

public class Program
{
    public static void Main()
    {
        var books = new List<Book>
        {
            new Book { Title = "The Silent Forest", Author = "Anita Rao", Genre = "Fiction", Year = 2015, IsAvailable = true },
            new Book { Title = "Code Craft", Author = "Dev Sharma", Genre = "Technology", Year = 2020, IsAvailable = false },
            new Book { Title = "Winds of Change", Author = "Anita Rao", Genre = "Fiction", Year = 2018, IsAvailable = true },
            new Book { Title = "Data Structures Simplified", Author = "Dev Sharma", Genre = "Technology", Year = 2012, IsAvailable = true },
            new Book { Title = "The Last Kingdom", Author = "Rohan Mehta", Genre = "History", Year = 2005, IsAvailable = false },
            new Book { Title = "Modern Physics", Author = "Kavita Iyer", Genre = "Science", Year = 2019, IsAvailable = true },
            new Book { Title = "Cooking with Herbs", Author = "Sunita Nair", Genre = "Lifestyle", Year = 2021, IsAvailable = true },
            new Book { Title = "The Silk Route", Author = "Rohan Mehta", Genre = "History", Year = 2009, IsAvailable = true },
            new Book { Title = "Quantum Leap", Author = "Kavita Iyer", Genre = "Science", Year = 2022, IsAvailable = false },
            new Book { Title = "The Startup Manual", Author = "Dev Sharma", Genre = "Business", Year = 2016, IsAvailable = true },
            new Book { Title = "Ocean Whispers", Author = "Anita Rao", Genre = "Fiction", Year = 2011, IsAvailable = true },
            new Book { Title = "Garden of Time", Author = "Sunita Nair", Genre = "Fiction", Year = 2023, IsAvailable = false },
            new Book { Title = "Building Bridges", Author = "Rohan Mehta", Genre = "Business", Year = 2014, IsAvailable = true },
            new Book { Title = "The Human Mind", Author = "Kavita Iyer", Genre = "Science", Year = 2008, IsAvailable = true },
            new Book { Title = "Rustic Recipes", Author = "Sunita Nair", Genre = "Lifestyle", Year = 2017, IsAvailable = true }
        };

        Console.WriteLine("Available books by Anita Rao:");
        var byAuthor = books.Where(b => b.Author == "Anita Rao" && b.IsAvailable);
        foreach (var b in byAuthor)
        {
            Console.WriteLine(b.Title);
        }

        Console.WriteLine("Books grouped by genre:");
        var byGenre = books.GroupBy(b => b.Genre).Select(g => new { Genre = g.Key, Count = g.Count() });
        foreach (var g in byGenre)
        {
            Console.WriteLine($"{g.Genre}: {g.Count}");
        }

        var oldestBook = books.OrderBy(b => b.Year).First();
        Console.WriteLine($"Oldest book: {oldestBook.Title} ({oldestBook.Year})");

        Console.WriteLine("Books after 2010, sorted by title:");
        var recentBooks = books.Where(b => b.Year > 2010).OrderBy(b => b.Title);
        foreach (var b in recentBooks)
        {
            Console.WriteLine($"{b.Title} ({b.Year})");
        }
    }
}
