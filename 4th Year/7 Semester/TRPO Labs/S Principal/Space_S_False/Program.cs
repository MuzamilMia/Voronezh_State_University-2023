using System;

namespace Space_S_False
{
    class Program
    {
        static void Main(string[] args)
        {
            SpaceStationManager station = new SpaceStationManager();

            station.AddCrewMember("Иван", "Пилот", 100);
            station.AddCrewMember("Анна", "Ученый", 120);

            station.PrintOxygenReport();
            station.SaveToDatabase();
        }
    }
}