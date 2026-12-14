using System;

namespace Farm_O_False
{
    class Program
    {
        static void Main(string[] args)
        {
            FeedCalculator calculator = new FeedCalculator();

            Animal cow = new Animal { Name = "Буренка", Type = AnimalType.Cow, MilkLiters = 20 };
            Animal chicken = new Animal { Name = "Ряба", Type = AnimalType.Chicken, EggsCount = 15 };

            Console.WriteLine($"{cow.Name} приносит прибыли: {calculator.CalculateProfit(cow)} руб.");
            Console.WriteLine($"{chicken.Name} приносит прибыли: {calculator.CalculateProfit(chicken)} руб.");
        }
    }
}