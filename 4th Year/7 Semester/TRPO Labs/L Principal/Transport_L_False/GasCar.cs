using System;

namespace Transport_L_False
{
    // НАРУШИТЕЛЬ ПРИНЦИПА L: Бензиновая машина не умеет плавать!
    public class GasCar : Vehicle
    {
        public override void Float()
        {
            // Наследник ломает поведение базового класса, выбрасывая исключение
            throw new NotSupportedException($"Ошибка! {Name} не умеет плавать, она утонет!");
        }
    }
}