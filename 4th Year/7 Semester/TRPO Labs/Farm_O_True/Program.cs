using System;
using System.Collections.Generic;

namespace Farm_O_True
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Animal> farm = new List<Animal>
            {
                new Cow { Name = "Буренка", MilkLiters = 20 },
                new Chicken { Name = "Ряба", EggsCount = 15 }
            };

            FarmCalculator calculator = new FarmCalculator();

            foreach (var animal in farm)
            {
                Console.WriteLine($"{animal.Name} приносит прибыли: {animal.CalculateProfit()} руб.");
            }

            Console.WriteLine($"\nОбщая прибыль фермы: {calculator.CalculateTotalProfit(farm)} руб.");
        }
    }
}