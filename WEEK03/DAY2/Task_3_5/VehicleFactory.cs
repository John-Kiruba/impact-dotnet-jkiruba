using Program;

public class Car : IVehicle
{
    public void Drive()
    {
        Console.WriteLine("Driving a Car");
    }
}
public class Bike : IVehicle
{
    public void Drive()
    {
        Console.WriteLine("Riding a Bike");
    }
}
public class Truck : IVehicle
{
    public void Drive()
    {
        Console.WriteLine("Driving a Truck");
    }
}


public class VehicleFactory
{
    public static IVehicle CreateVehicle(string type)
    {
        switch (type.ToLower())
        {
            case "car":
                return new Car();

            case "bike":
                return new Bike();

            case "truck":
                return new Truck();

            default:
                throw new ArgumentException("Invalid vehicle type");
        }
    }
}