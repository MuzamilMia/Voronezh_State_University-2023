using System;

namespace Farm_O_False
{
    public class FeedCalculator
    {
        // НАРУШЕНИЕ OCP: Класс ОТКРЫТ для модификации.
        // Если мы добавим Свинью (Pig), нам придется дописывать сюда новый case.
        public double CalculateProfit(Animal animal)
        {
            switch (animal.Type)
            {
                case AnimalType.Cow:
                    return animal.MilkLiters * 50; // 50 руб за литр молока
                case AnimalType.Chicken:
                    return animal.EggsCount * 10;  // 10 руб за яйцо
                default:
                    throw new ArgumentException("Неизвестное животное");
            }
        }
    }
}