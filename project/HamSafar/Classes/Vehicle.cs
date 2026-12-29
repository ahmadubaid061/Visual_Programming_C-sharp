namespace HamSafar.Classes
{
    public enum VehicleType { Car, Bike }
    public enum VehicleStatus { Available, Booked, Removed }
    public enum RideStatus { Booked, Completed, Cancelled }

    public interface IVehicle
    {
        int Id { get; }
        VehicleType Type { get; }
        decimal FarePerKm { get; }
        decimal CalculateFare(decimal distanceKm);
    }

    public abstract class Vehicle : IVehicle
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string LicenseNo { get; set; }
        public decimal FarePerKm { get; set; }
        public abstract VehicleType Type { get; }

        public virtual decimal CalculateFare(decimal distanceKm)
        {
            return distanceKm * FarePerKm;
        }
    }

    public class Car : Vehicle
    {
        public override VehicleType Type { get { return VehicleType.Car; } }
    }

    public class Bike : Vehicle
    {
        public override VehicleType Type { get { return VehicleType.Bike; } }
    }
}