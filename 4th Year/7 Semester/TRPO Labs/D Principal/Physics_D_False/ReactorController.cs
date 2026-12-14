using System;

namespace Physics_D_False
{
    // ВЫСОКИЙ УРОВЕНЬ: Контроллер реактора
    public class ReactorController
    {
        // НАРУШЕНИЕ DIP: Жесткая привязка к конкретным классам.
        private WaterPump _pump;
        private ParticleGenerator _generator;

        public ReactorController()
        {
            // Сам создаем зависимости внутри!
            _pump = new WaterPump();
            _generator = new ParticleGenerator();
        }

        public void RunExperiment(string experimentName, double temperature)
        {
            Console.WriteLine($"\n--- Запуск эксперимента: {experimentName} ---");
            _generator.EmitParticles(5000);

            Console.WriteLine($"Текущая температура: {temperature}°C");
            if (temperature > 400)
            {
                Console.WriteLine("Перегрев! Активация охлаждения.");
                _pump.PumpWater(1500);
            }
            else
            {
                Console.WriteLine("Температура в норме.");
            }
        }

        public void ShutdownReactor()
        {
            Console.WriteLine("\n--- Экстренное отключение реактора ---");
            _pump.PumpWater(5000);
            Console.WriteLine("Реактор остановлен.");
        }
    }
}