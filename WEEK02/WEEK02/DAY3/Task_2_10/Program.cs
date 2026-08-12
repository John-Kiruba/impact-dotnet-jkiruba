public class Program
{
    public static void ProcessList(List<int> list, Predicate<int> filter, Func<int, int> transform, Action<string> output)
    {
        var filtered = list.FindAll(filter);
        foreach (var item in filtered)
        {
            var transformed = transform(item);
            output(transformed.ToString());
        }
    }

    public static void Main()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Predicate<int> isEven = n => n % 2 == 0;
        Func<int, int, int> multiply = (a, b) => a * b;
        Func<int, int> square = n => multiply(n, n);
        Action<string> printUpper = s => Console.WriteLine(s.ToUpper());

        ProcessList(numbers, isEven, square, printUpper);
    }
}
