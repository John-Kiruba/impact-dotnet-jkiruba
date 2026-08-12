public class Repository<T> where T : class, new()
{
    private readonly List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public void Update(T oldItem, T newItem)
    {
        var index = items.IndexOf(oldItem);
        if (index >= 0)
        {
            items[index] = newItem;
        }
    }

    public void Delete(T item)
    {
        items.Remove(item);
    }

    public List<T> GetAll()
    {
        return items;
    }
}

public class Student
{
    public string Name { get; set; } = string.Empty;
    public int RollNumber { get; set; }

    public override string ToString()
    {
        return $"Student: {Name}, Roll: {RollNumber}";
    }
}

public class Product
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public override string ToString()
    {
        return $"Product: {Name}, Price: {Price}";
    }
}

public class Program
{
    public static void Main()
    {
        var studentRepo = new Repository<Student>();
        studentRepo.Add(new Student { Name = "Ravi", RollNumber = 1 });
        studentRepo.Add(new Student { Name = "Priya", RollNumber = 2 });

        var productRepo = new Repository<Product>();
        productRepo.Add(new Product { Name = "Laptop", Price = 55000m });
        productRepo.Add(new Product { Name = "Mouse", Price = 500m });

        foreach (var student in studentRepo.GetAll())
        {
            Console.WriteLine(student);
        }

        foreach (var product in productRepo.GetAll())
        {
            Console.WriteLine(product);
        }

        Console.WriteLine();
        Console.WriteLine("where T : class, new() restricts T to reference types that expose a public parameterless");
        Console.WriteLine("constructor, so the repository can be reused generically without knowing the concrete type upfront.");
    }
}
