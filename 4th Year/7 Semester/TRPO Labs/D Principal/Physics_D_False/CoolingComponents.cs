using System;

namespace Physics_D_False
{
    // Конкретный водяной насос (низкий уровень)
    public class WaterPump
    {
        public void PumpWater(double liters)
        {
            Console.WriteLine($"[Водяной насос]: Закачано {liters} литров воды для охлаждения.");
        }
    }

    // Конкретный генератор частиц (низкий уровень)
    public class ParticleGenerator
    {
        public void EmitParticles(int count)
        {
            Console.WriteLine($"[Генератор частиц]: Выпущено {count} частиц для эксперимента.");
        }
    }
}