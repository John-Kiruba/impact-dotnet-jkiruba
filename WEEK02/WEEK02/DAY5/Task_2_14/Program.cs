public static class StringExtensions
{
    public static string ToTitleCase(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return input;
        }

        var words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < words.Length; i++)
        {
            words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
        }
        return string.Join(' ', words);
    }
}

public static class ListExtensions
{
    public static bool IsNullOrEmpty<T>(this List<T>? list)
    {
        return list == null || list.Count == 0;
    }
}

public static class IntExtensions
{
    private static readonly string[] ones =
    {
        "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine",
        "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
    };

    private static readonly string[] tens =
    {
        "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
    };

    public static string ToWords(this int number)
    {
        if (number < 0 || number > 999)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Value must be between 0 and 999");
        }

        if (number < 20)
        {
            return ones[number];
        }

        if (number < 100)
        {
            var tensWord = tens[number / 10];
            var remainder = number % 10;
            return remainder == 0 ? tensWord : $"{tensWord} {ones[remainder]}";
        }

        var hundredsWord = $"{ones[number / 100]} Hundred";
        var rest = number % 100;
        return rest == 0 ? hundredsWord : $"{hundredsWord} {rest.ToWords()}";
    }
}

public class Employee
{
    public string Name { get; set; } = string.Empty;
    public decimal Salary { get; set; }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("hello there world".ToTitleCase());

        List<int>? emptyList = new List<int>();
        List<int>? nullList = null;
        List<int>? filledList = new List<int> { 1, 2, 3 };

        Console.WriteLine(emptyList.IsNullOrEmpty());
        Console.WriteLine(nullList.IsNullOrEmpty());
        Console.WriteLine(filledList.IsNullOrEmpty());

        Console.WriteLine(7.ToWords());
        Console.WriteLine(42.ToWords());
        Console.WriteLine(305.ToWords());
        Console.WriteLine(999.ToWords());

        var employee = new Employee { Name = "Ravi", Salary = 60000m };
        var projected = new { employee.Name, AnnualSalary = employee.Salary * 12 };
        Console.WriteLine($"{projected.Name}: {projected.AnnualSalary}");

        Console.WriteLine();
        Console.WriteLine("An anonymous type cannot be returned from a method because its compiler generated");
        Console.WriteLine("type name is not known at the call site, so there is no type that can be written");
        Console.WriteLine("as the method's return type outside the method itself.");
    }
}
