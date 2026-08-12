public delegate double MathOperation(double a, double b);

public class Program
{
    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    public static double Multiply(double a, double b)
    {
        return a * b;
    }

    public static double Divide(double a, double b)
    {
        return a / b;
    }

    public static void Main()
    {
        MathOperation add = Add;
        MathOperation subtract = Subtract;
        MathOperation multiply = Multiply;
        MathOperation divide = Divide;

        Console.WriteLine(add(4, 2));
        Console.WriteLine(subtract(4, 2));
        Console.WriteLine(multiply(4, 2));
        Console.WriteLine(divide(4, 2));

        MathOperation combined = Add;
        combined += Multiply;

        var results = new List<double>();
        foreach (MathOperation operation in combined.GetInvocationList())
        {
            results.Add(operation(4, 2));
        }
        Console.WriteLine($"Multicast results: {string.Join(", ", results)}");

        Func<double, double, double> addFunc = Add;
        Func<double, double, double> multiplyFunc = Multiply;

        Console.WriteLine(addFunc(4, 2));
        Console.WriteLine(multiplyFunc(4, 2));
    }
}
