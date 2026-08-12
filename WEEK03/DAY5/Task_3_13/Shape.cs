namespace Task_3_13;

// Abstract class favors this scenario: all shapes share state (Name) and a
// concrete, reusable implementation (Describe), while only Area() varies
// per shape. An interface couldn't hold the shared Name field or give a
// default Describe() implementation for free.
public abstract class Shape
{
    public string Name { get; }

    protected Shape(string name)
    {
        Name = name;
    }

    public abstract double Area();

    public string Describe() => $"{Name} has an area of {Area():F2}";
}

public class Circle : Shape
{
    private readonly double _radius;

    public Circle(double radius) : base("Circle")
    {
        _radius = radius;
    }

    public override double Area() => Math.PI * _radius * _radius;
}

public class Rectangle : Shape
{
    private readonly double _width;
    private readonly double _height;

    public Rectangle(double width, double height) : base("Rectangle")
    {
        _width = width;
        _height = height;
    }

    public override double Area() => _width * _height;
}
