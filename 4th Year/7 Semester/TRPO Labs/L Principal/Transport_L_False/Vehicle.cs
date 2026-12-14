using System;

namespace Transport_L_False
{
    public class Vehicle
    {
        public string Name { get; set; }
        public double FuelAmount { get; set; }

        // Базовый класс предполагает, что ЛЮБОЙ транспорт умеет плавать
        public virtual void Float()
        {
            Console.WriteLine($"{Name} успешно плывет по воде.");
        }
    }
}