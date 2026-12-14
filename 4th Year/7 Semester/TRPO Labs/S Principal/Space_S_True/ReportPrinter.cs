using System;

namespace Space_S_True
{
    // Отвечает ТОЛЬКО за вывод на экран.
    public class ReportPrinter
    {
        public void PrintOxygenReport(int crewCount, double totalOxygen)
        {
            Console.WriteLine($"[Отчет] Экипаж из {crewCount} человек требует {totalOxygen} литров кислорода в сутки.");
        }
    }
}
