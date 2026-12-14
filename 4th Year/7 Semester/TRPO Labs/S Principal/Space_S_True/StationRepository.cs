using System;

namespace Space_S_True
{
    // Отвечает ТОЛЬКО за сохранение (в файлы).
    public class StationRepository
    {
        public void Save(SpaceStation station)
        {
            Console.WriteLine("Данные станции сохранены в бортовой компьютер.");
        }
    }
}