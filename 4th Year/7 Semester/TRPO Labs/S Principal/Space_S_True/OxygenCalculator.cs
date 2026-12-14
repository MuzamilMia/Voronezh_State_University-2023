using System.Collections.Generic;

namespace Space_S_True
{
    // Отвечает ТОЛЬКО за расчеты.
    public class OxygenCalculator
    {
        public double CalculateTotalOxygenNeeded(IReadOnlyList<CrewMember> crew)
        {
            double total = 0;
            foreach (var member in crew)
            {
                double multiplier = member.Role == "Ученый" ? 1.5 : 1.0;
                total += member.BaseOxygen * multiplier;
            }
            return total;
        }
    }
}
