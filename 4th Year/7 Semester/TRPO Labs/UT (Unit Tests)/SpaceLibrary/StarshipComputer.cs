using System;
using System.Collections.Generic;
using System.Linq;

namespace SpaceLibrary
{
    public class StarshipComputer
    {
        private const double FuelConsPerDistance = 0.5;
        private const double FuelConsPerWeight = 0.1;
        private const double SafetyMargin = 1.1;

        // 1. Расчет топлива для прыжка
        public double CalculateJumpFuel(double distance, double shipWeight)
        {
            if (distance <= 0 || shipWeight <= 0)
                throw new ArgumentException("Дистанция и вес должны быть больше нуля.");

            return (distance * FuelConsPerDistance) + (shipWeight * FuelConsPerWeight);
        }

        // 2. Проверка безопасности прыжка
        public bool IsJumpSafe(double fuelAvailable, double fuelRequired)
        {
            // Должно быть минимум 10% запаса топлива
            return fuelAvailable >= (fuelRequired * SafetyMargin);
        }

        // 3. Генерация кода доступа к шлюзу (с шифрованием)
        public string GenerateAccessCode(string crewName, int rankLevel)
        {
            if (string.IsNullOrWhiteSpace(crewName))
                //throw new DivideByZeroException("");
                throw new ArgumentException("Имя члена экипажа не может быть пустым.");

            if (rankLevel < 1 || rankLevel > 5)
                return "Доступ запрещен: неверный уровень допуска";

            // Простое "шифрование" для вида
            string reversedName = new string(crewName.Reverse().ToArray());
            return $"ACCESS-{reversedName.ToUpper()}-{rankLevel * 100}";
        }

        // 4. Расчет времени полета (в часах)
        public double CalculateTravelTime(double distance, double speed)
        {
            if (speed <= 0)
                throw new DivideByZeroException("Скорость не может быть нулевой."); //

            return distance / speed;
        }

        // 5. Проверка готовности экипажа к полету (коллекции)
        public bool IsCrewReady(List<string> crewMembers)
        {
            if (crewMembers == null)
                throw new NullReferenceException("Список экипажа не может быть null.");

            // Экипаж готов, если есть хотя бы 3 человека и среди них нет "Предателя"
            return crewMembers.Count >= 3 && !crewMembers.Contains("Предатель");
        }

        // 6. Расчет энергии для щитов (с учетом урона)
        public int CalculateShieldPower(int basePower, int incomingDamage)
        {
            if (basePower < 0 || incomingDamage < 0)
                throw new ArgumentOutOfRangeException("Значения не могут быть отрицательными.");

            int finalPower = basePower - incomingDamage;
            return finalPower < 0 ? 0 : finalPower; // Щит не может уйти в минус
        }

        // 7. Поиск критических систем корабля (работа с массивами)
        public string[] GetCriticalSystems(double[] systemStatuses)
        {
            if (systemStatuses == null || systemStatuses.Length == 0)
                throw new ArgumentException("Массив статусов систем пуст.");

            // Критическая система - это та, у которой заряд меньше 20%
            return systemStatuses
                .Select((status, index) => new { status, index })
                .Where(x => x.status < 20)
                .Select(x => $"System_{x.index}")
                .ToArray();
        }

        // 8. Расчет дистанции по координатам (евклидово расстояние)
        public double CalculateDistance(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        }
    }
}