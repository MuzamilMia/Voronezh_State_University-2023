using System;
using System.Reflection;

namespace Space_S_True
{
    class Program
    {
        static void Main(string[] args)
        {
            SpaceStation station = new SpaceStation();
            station.AddCrewMember(new CrewMember{ Name = "Иван", Role = "Пилот", BaseOxygen = 100 });
            station.AddCrewMember(new CrewMember { Name = "Анна", Role = "Ученый", BaseOxygen = 120 });

                // Инициализируем сервисы
            OxygenCalculator calculator = new OxygenCalculator();
            ReportPrinter printer = new ReportPrinter();
            StationRepository repository = new StationRepository();
            
                // Выполняем операции
            var crew = station.GetCrew();
            double totalOxygen = calculator.CalculateTotalOxygenNeeded(crew);
            
            printer.PrintOxygenReport(crew.Count, totalOxygen);
            
            repository.Save(station);
            }
    }
    }