using System;

namespace Physics_D_True
{
    // ВЫСОКИЙ УРОВЕНЬ
    public class ReactorController
    {
        // ИСПРАВЛЕНИЕ: Зависимости передаются через интерфейсы
        private readonly ICoolingSystem _coolingSystem;
        private readonly IParticleEmitter _emitter;

        public ReactorController(ICoolingSystem coolingSystem, IParticleEmitter emitter)
        {
            _coolingSystem = coolingSystem;
            _emitter = emitter;
        }

        public void RunExperiment(string experimentName, double temperature)
        {
            Console.WriteLine($"\n--- Запуск эксперимента: {experimentName} ---");
            _emitter.EmitParticles(5000);

            Console.WriteLine($"Текущая температура: {temperature}°C");
            if (temperature > 400)
            {
                Console.WriteLine("Перегрев! Активация охлаждения.");
                _coolingSystem.CoolDown(85);
            }
            else
            {
                Console.WriteLine("Температура в норме.");
            }
        }

        public void ShutdownReactor()
        {
            Console.WriteLine("\n--- Экстренное отключение реактора ---");
            _coolingSystem.CoolDown(100);
            Console.WriteLine("Реактор остановлен.");
        }
    }
}