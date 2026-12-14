using System;

namespace Auto_DP_True
{
    public class AutoSalon
    {
        // ИСПРАВЛЕНИЕ НЕПОДВИЖНОСТИ: Логика вывода (печать) отделена от логики расчета.
        // Метод принимает любую абстракцию IVehicle.
        public void PrintFuelReport(IVehicle vehicle, double distance)
        {
            double fuel = vehicle.CalculateFuel(distance);
            Console.WriteLine($"[Хороший код] Транспорт {vehicle.Model} потратит {fuel} литров.");
        }
    }
}