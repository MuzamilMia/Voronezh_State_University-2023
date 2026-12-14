using System;

namespace SpaceLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StarshipComputer computer = new StarshipComputer();

            Console.WriteLine("--- ТЕСТИРОВАНИЕ БОРТОВОГО КОМПЬЮТЕРА ---");

            double fuel = computer.CalculateJumpFuel(1000, 500);
            Console.WriteLine($"Топливо для прыжка: {fuel}");

            string code = computer.GenerateAccessCode("Pilot", 3);
            Console.WriteLine($"Код доступа: {code}");

            // И так далее...
        }
    }
}