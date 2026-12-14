using System;
using System.Collections.Generic;

namespace Space_S_False
{
    // НАРУШЕНИЕ SRP: Этот класс "делает всё" и имеет 4 разные причины для изменения.
    public class SpaceStationManager
    {
        private List<CrewMember> _crew = new List<CrewMember>();

        // 1. Управление экипажем
        public void AddCrewMember(string name, string role, int baseOxygen)
        {
            _crew.Add(new CrewMember { Name = name, Role = role, BaseOxygen = baseOxygen });
        }

        // 2. Расчет кислорода
        public double CalculateTotalOxygenNeeded()
        {
            double total = 0;
            foreach (var member in _crew)
            {
                // Например, ученым нужно больше кислорода из-за нагрузок
                double multiplier = member.Role == "Ученый" ? 1.5 : 1.0;
                total += member.BaseOxygen * multiplier;
            }
            return total;
        }

        // 3. Вывод отчета
        public void PrintOxygenReport()
        {
            double total = CalculateTotalOxygenNeeded();
            Console.WriteLine($"[Отчет] Экипаж из {_crew.Count} человек требует {total} литров кислорода в сутки.");
        }

        // 4. Сохранение данных
        public void SaveToDatabase()
        {
            Console.WriteLine("Данные станции сохранены в бортовой компьютер.");
        }
    }
}
