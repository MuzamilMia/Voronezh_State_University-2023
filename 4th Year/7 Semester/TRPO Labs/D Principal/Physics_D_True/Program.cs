using System;

namespace Physics_D_True
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Работаем на водяном насосе
            ICoolingSystem waterSystem = new WaterPump();
            IParticleEmitter standardEmitter = new ParticleGenerator();

            ReactorController standardReactor = new ReactorController(waterSystem, standardEmitter);
            standardReactor.RunExperiment("Базовая реакция", 450);

            // 2. Перешли на жидкий азот (аварийная ситуация)
            ICoolingSystem nitrogenSystem = new LiquidNitrogenSystem();

            // Код контроллера НЕ менялся! Мы просто передали другой интерфейс.
            ReactorController emergencyReactor = new ReactorController(nitrogenSystem, standardEmitter);
            emergencyReactor.RunExperiment("Аварийный запуск", 800);

            standardReactor.ShutdownReactor();
        }
    }
}