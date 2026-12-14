using System;
using System.Collections.Generic;

namespace Transport_L_True
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Создаем список ТОЛЬКО для того, что умеет плавать
            List<IFloatable> ferryList = new List<IFloatable>();
            ferryList.Add(new AmphibiousVehicle { Name = "Амфибия", FuelAmount = 50 });

            Console.WriteLine("--- Начинаем погрузку на паром ---");
            foreach (IFloatable item in ferryList)
            {
                item.Float();
            }

            // 2. Обычная машина обрабатывается отдельно (например, едет в обход)
            GasCar car = new GasCar { Name = "Обычная легковушка", FuelAmount = 40 };
            Console.WriteLine("\n--- Обычный транспорт ---");
            car.Drive();
        }
    }
}