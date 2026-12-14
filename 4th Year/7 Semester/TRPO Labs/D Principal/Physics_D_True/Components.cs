using System;

namespace Physics_D_True
{
    // Конкретные реализации (детали)
    public class WaterPump : ICoolingSystem
    {
        public void CoolDown(double intensity)
        {
            Console.WriteLine($"[Водяной насос]: Подача воды с интенсивностью {intensity}%");
        }
    }

    public class LiquidNitrogenSystem : ICoolingSystem
    {
        public void CoolDown(double intensity)
        {
            Console.WriteLine($"[Азотная установка]: Выпуск жидкого азота с интенсивностью {intensity}%");
        }
    }

    public class ParticleGenerator : IParticleEmitter
    {
        public void EmitParticles(int count)
        {
            Console.WriteLine($"[Генератор частиц]: Выпущено {count} частиц.");
        }
    }
}