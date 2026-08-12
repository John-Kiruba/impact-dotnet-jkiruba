public interface IShape
{
    double CalculateArea();
    double CalculatePerimeter();
}

public interface IDrawable
{
    void Draw();
}

public class Square : IShape, IDrawable
{
    public double Side { get; set; }

    public Square(double side)
    {
        Side = side;
    }

    public double CalculateArea()
    {
        return Side * Side;
    }

    public double CalculatePerimeter()
    {
        return 4 * Side;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing a square with side {Side}");
    }
}

public class Program
{
    public static void Main()
    {
        var square = new Square(5);
        square.Draw();
        Console.WriteLine($"Area: {square.CalculateArea()}");
        Console.WriteLine($"Perimeter: {square.CalculatePerimeter()}");

        Console.WriteLine();
        Console.WriteLine("Interface vs abstract class:");
        Console.WriteLine("An interface only declares a contract with no implementation and no state,");
        Console.WriteLine("and a class can implement multiple interfaces at once, as Square does here with IShape and IDrawable.");
        Console.WriteLine("An abstract class can hold shared state and partially implemented behaviour,");
        Console.WriteLine("but a class can only inherit from a single abstract class.");
    }
}
