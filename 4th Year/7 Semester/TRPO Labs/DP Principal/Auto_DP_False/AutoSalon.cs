using System;

namespace Auto_DP_False
{
    public class AutoSalon
    {
        // НАРУШЕНИЕ ЖЕСТКОСТИ: Класс напрямую зависит от конкретных классов Car и Truck.
        // Если добавится Мотоцикл, придется переписывать методы.

        // НАРУШЕНИЕ НЕПОДВИЖНОСТИ: Метод делает и расчет, и вывод. 
        // Мы не можем использовать расчет отдельно.

        public void CalculateAndPrintCarFuel(Car c, double d)
        {
            double fuel = (d / 100) * c.FuelPer100Km;
            Console.WriteLine($"[Плохой код] Легковая {c.Model} потратит {fuel} литров.");
        }

        public void CalculateAndPrintTruckFuel(Truck t, double d)
        {
            double fuel = (d / 100) * t.FuelPer100Km;
            Console.WriteLine($"[Плохой код] Грузовик {t.Model} потратит {fuel} литров.");
        }
    }
}