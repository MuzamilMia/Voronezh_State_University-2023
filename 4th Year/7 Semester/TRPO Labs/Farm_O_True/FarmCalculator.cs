using System.Collections.Generic;

namespace Farm_O_True
{
    public class FarmCalculator
    {
        public double CalculateTotalProfit(IEnumerable<Animal> animals)
        {
            double total = 0;
            foreach (var animal in animals)
            {
                total += animal.CalculateProfit();
            }
            return total;
        }
    }
}