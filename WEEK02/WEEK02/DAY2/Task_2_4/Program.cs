public abstract class Shape
{
    public abstract double CalculateArea();

    public void DisplayArea()
    {
        Console.WriteLine($"{GetType().Name} area: {CalculateArea()}");
    }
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

public class Program
{
    public static void Main()
    {
        var circle = new Circle(5);
        var rectangle = new Rectangle(4, 6);

        circle.DisplayArea();
        rectangle.DisplayArea();

        Console.WriteLine();
        Console.WriteLine("Attempting new Shape() produces:");
        Console.WriteLine("CS0144: Cannot create an instance of the abstract class or interface 'Shape'");
    }
}
