using System.Collections;

public class Book
{
    public string Title { get; set; } = string.Empty;

    public Book(string title)
    {
        Title = title;
    }
}

public class BookCollection : IEnumerable<Book>
{
    private readonly List<Book> books = new List<Book>();

    public void Add(Book book)
    {
        books.Add(book);
    }

    public IEnumerator<Book> GetEnumerator()
    {
        foreach (var book in books.OrderBy(b => b.Title))
        {
            yield return book;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class Program
{
    public static IEnumerable<int> GetEvenNumbers(int max)
    {
        for (int i = 0; i <= max; i++)
        {
            if (i % 2 == 0)
            {
                yield return i;
            }
        }
    }

    public static void Main()
    {
        foreach (var number in GetEvenNumbers(20))
        {
            Console.Write($"{number} ");
        }
        Console.WriteLine();

        var collection = new BookCollection();
        collection.Add(new Book("Zebra Tales"));
        collection.Add(new Book("Alpha Chronicles"));
        collection.Add(new Book("Middle Ground"));

        foreach (var book in collection)
        {
            Console.WriteLine(book.Title);
        }
    }
}
