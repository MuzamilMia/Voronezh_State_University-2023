using System;

namespace Auto_DP_True
{
    class Program
    {
        static void Main(string[] args)
        {
            AutoSalon salon = new AutoSalon();

            IVehicle myCar = new Car { Model = "Toyota Camry", FuelPer100Km = 8.5 };
            IVehicle myTruck = new Truck { Model = "Volvo FH", FuelPer100Km = 25.0 };
            IVehicle myMoto = new Motorcycle { Model = "Yamaha", FuelPer100Km = 4.0 };

            // Теперь метод один, и он работает с любым видом транспорта!
            salon.PrintFuelReport(myCar, 500);
            salon.PrintFuelReport(myTruck, 1000);
            salon.PrintFuelReport(myMoto, 200);
        }
    }
}