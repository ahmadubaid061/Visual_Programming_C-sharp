using System;

namespace Humsafar
{
   
    public interface IVehicle
    {
        string LicenceNo { get; }
        string Type { get; }
        string Model { get; }
        decimal RatePerKm { get; }
        decimal SpeedPerMin { get; }   
        int MinutesAway { get; }
        bool IsAvailable { get; }

        decimal CalculateRent(decimal distanceKm);
        int CalculateMinutes(decimal distanceKm);
    }

    public abstract class Vehicle : IVehicle
    {
        public string LicenceNo { get; private set; }
        public string Model { get; private set; }
        public decimal RatePerKm { get; private set; }
        public decimal SpeedPerMin { get; private set; }
        public int MinutesAway { get; private set; }
        public bool IsAvailable { get; private set; }

        public abstract string Type { get; }

        protected Vehicle(string licenceNo, string model, decimal ratePerKm,
                          decimal speedPerMin, int minutesAway, bool isAvailable)
        {
            LicenceNo = licenceNo;
            Model = model;
            RatePerKm = ratePerKm;
            SpeedPerMin = speedPerMin;
            MinutesAway = minutesAway;
            IsAvailable = isAvailable;
        }

        public decimal CalculateRent(decimal distanceKm)
        {
            return distanceKm * RatePerKm;
        }

        public int CalculateMinutes(decimal distanceKm)
        {
            return (int)Math.Ceiling(distanceKm / SpeedPerMin);
        }
    }

    public class Car : Vehicle
    {
        public Car(string licenceNo, string model, decimal ratePerKm,
                   decimal speedPerMin, int minutesAway, bool isAvailable)
            : base(licenceNo, model, ratePerKm, speedPerMin, minutesAway, isAvailable) { }

        public override string Type { get { return "Car"; } }
    }

    public class Bike : Vehicle
    {
        public Bike(string licenceNo, string model, decimal ratePerKm,
                    decimal speedPerMin, int minutesAway, bool isAvailable)
            : base(licenceNo, model, ratePerKm, speedPerMin, minutesAway, isAvailable) { }

        public override string Type { get { return "Bike"; } }
    }
}