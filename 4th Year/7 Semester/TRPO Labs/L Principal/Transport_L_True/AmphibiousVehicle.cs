using System;

namespace Transport_L_True
{
    // Амфибия умеет плавать, поэтому реализует интерфейс
    public class AmphibiousVehicle : Vehicle, IFloatable
    {
        public void Float()
        {
            Console.WriteLine($"{Name} успешно плывет по воде.");
        }
    }

    // Обычная машина плавать не умеет, поэтому интерфейс IFloatable НЕ реализует.
    public class GasCar : Vehicle
    {
        public void Drive()
        {
            Console.WriteLine($"{Name} едет по шоссе.");
        }
    }
}