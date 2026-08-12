public class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }

    public Vehicle(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Year} {Make} {Model}");
    }
}

public class Car : Vehicle
{
    public int NumberOfDoors { get; set; }

    public Car(string make, string model, int year, int numberOfDoors)
        : base(make, model, year)
    {
        NumberOfDoors = numberOfDoors;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Car with {NumberOfDoors} doors");
    }
}

public class Bike : Vehicle
{
    public bool HasSidecar { get; set; }

    public Bike(string make, string model, int year, bool hasSidecar)
        : base(make, model, year)
    {
        HasSidecar = hasSidecar;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Bike, has sidecar: {HasSidecar}");
    }
}

public class ElectricCar : Car
{
    public int BatteryCapacity { get; set; }

    public ElectricCar(string make, string model, int year, int numberOfDoors, int batteryCapacity)
        : base(make, model, year, numberOfDoors)
    {
        BatteryCapacity = batteryCapacity;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Electric car with {BatteryCapacity} kWh battery");
    }
}

public class Program
{
    public static void Main()
    {
        var car = new Car("Toyota", "Corolla", 2022, 4);
        var bike = new Bike("Honda", "CB350", 2023, false);
        var electricCar = new ElectricCar("Tesla", "Model 3", 2024, 4, 75);

        car.DisplayInfo();
        bike.DisplayInfo();
        electricCar.DisplayInfo();
    }
}
