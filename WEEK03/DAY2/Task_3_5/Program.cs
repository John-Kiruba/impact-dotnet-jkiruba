// Task 3.5 IVehicle + Car/Bike/Truck + VehicleFactory.CreateVehicle(type);
//  extend to Factory Method with CarFactory/BikeFactory.
//  ✓ Done when: the caller never uses new directly.

namespace Program
{
    public interface IVehicle
    {
        void Drive();
    }

    class Program
    {
        static void Main()
        {
            // Simple Factory
            IVehicle vehicle = VehicleFactory.CreateVehicle("car");
            vehicle.Drive();

            // Factory Method
            VehicleCreator factory = new CarFactory();
            IVehicle car = factory.CreateVehicle();
            car.Drive();

            factory = new BikeFactory();
            IVehicle bike = factory.CreateVehicle();
            bike.Drive();

            factory = new TruckFactory();
            IVehicle truck = factory.CreateVehicle();
            truck.Drive();
        }
    }
}