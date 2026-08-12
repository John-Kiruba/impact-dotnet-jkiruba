public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }

    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Add(params double[] values)
    {
        double sum = 0;
        foreach (var value in values)
        {
            sum += value;
        }
        return sum;
    }
}

public abstract class Shape
{
    public abstract double CalculateArea();
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea()
    {
        return Width * Height;
    }
}

public class Logger
{
    public void Log(string message)
    {
        Console.WriteLine($"Logger: {message}");
    }
}

public class FileLogger : Logger
{
    public new void Log(string message)
    {
        Console.WriteLine($"FileLogger: {message}");
    }
}

public class Program
{
    public static void Main()
    {
        var calculator = new Calculator();
        Console.WriteLine(calculator.Add(2, 3));
        Console.WriteLine(calculator.Add(2.5, 3.5));
        Console.WriteLine(calculator.Add(1, 2, 3));
        Console.WriteLine(calculator.Add(1.0, 2.0, 3.0, 4.0));

        var shapes = new List<Shape>
        {
            new Circle(4),
            new Rectangle(3, 5)
        };

        foreach (var shape in shapes)
        {
            Console.WriteLine($"{shape.GetType().Name} area: {shape.CalculateArea()}");
        }

        Logger logger = new FileLogger();
        FileLogger fileLogger = new FileLogger();

        logger.Log("via base reference");
        fileLogger.Log("via derived reference");

        Console.WriteLine();
        Console.WriteLine("logger.Log calls Logger.Log because Log is hidden with 'new', not overridden,");
        Console.WriteLine("so the method resolved is based on the compile time type of the reference.");
        Console.WriteLine("fileLogger.Log calls FileLogger.Log since its compile time type is FileLogger.");
    }
}
