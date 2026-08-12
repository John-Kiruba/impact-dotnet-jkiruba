using Program;

public abstract class VehicleCreator
{
    public abstract IVehicle CreateVehicle();
}

public class CarFactory : VehicleCreator
{
    public override IVehicle CreateVehicle()
    {
        return new Car();
    }
}
public class BikeFactory : VehicleCreator
{
    public override IVehicle CreateVehicle()
    {
        return new Bike();
    }
}

public class TruckFactory : VehicleCreator
{
    public override IVehicle CreateVehicle()
    {
        return new Truck();
    }
}