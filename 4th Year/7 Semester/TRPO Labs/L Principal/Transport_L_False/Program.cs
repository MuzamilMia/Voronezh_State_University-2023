using System;
using System.Collections.Generic;

namespace Transport_L_False
{
    class Program
    {
        static void Main(string[] args)
        {
            // Собираем список транспорта на паромной переправе
            List<Vehicle> ferryList = new List<Vehicle>();
            ferryList.Add(new Vehicle { Name = "Амфибия", FuelAmount = 50 });
            ferryList.Add(new GasCar { Name = "Обычная легковушка", FuelAmount = 40 });

            Console.WriteLine("--- Начинаем погрузку на паром ---");

            try
            {
                foreach (Vehicle item in ferryList)
                {
                    // Ожидаем, что раз это Vehicle, то оно умеет Float()
                    item.Float();
                }
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
        }
    }
}