namespace Auto_DP_True
{
    public class Car : IVehicle
    {
        public string Model { get; set; }
        public double FuelPer100Km { get; set; }

        public double CalculateFuel(double distance)
        {
            return (distance / 100) * FuelPer100Km;
        }
    }

    public class Truck : IVehicle
    {
        public string Model { get; set; }
        public double FuelPer100Km { get; set; }

        public double CalculateFuel(double distance)
        {
            return (distance / 100) * FuelPer100Km;
        }
    }

    // мы можем легко добавить новую технику, не меняя старый код!
    public class Motorcycle : IVehicle
    {
        public string Model { get; set; }
        public double FuelPer100Km { get; set; }

        public double CalculateFuel(double distance)
        {
            return (distance / 100) * FuelPer100Km;
        }
    }
}