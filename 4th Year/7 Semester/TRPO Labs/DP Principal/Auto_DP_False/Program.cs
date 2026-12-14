using System;

namespace Auto_DP_False
{
    class Program
    {
        static void Main(string[] args)
        {
            AutoSalon salon = new AutoSalon();

            Car myCar = new Car { Model = "Toyota Camry", FuelPer100Km = 8.5 };
            Truck myTruck = new Truck { Model = "Volvo FH", FuelPer100Km = 25.0 };

            // Вызываем разные методы для разных типов
            salon.CalculateAndPrintCarFuel(myCar, 500);
            salon.CalculateAndPrintTruckFuel(myTruck, 1000);
        }
    }
}