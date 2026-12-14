using System;
using System.Collections.Generic;

namespace Showbiz_I_False
{
    // Класс, который управляет мероприятиями. 
    // Ему приходится использовать try-catch, потому что интерфейс заставляет объекты "ломаться"
    public class ShowManager
    {
        public void StartShow(List<IArtist> artists)
        {
            Console.WriteLine("--- Начало шоу ---");
            foreach (var artist in artists)
            {
                artist.Sing();
            }

            Console.WriteLine("\n--- Танцевальный блок ---");
            foreach (var artist in artists)
            {
                try
                {
                    artist.Dance();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Ошибка]: {ex.Message}");
                }
            }

            Console.WriteLine("\n--- Блок интервью ---");
            foreach (var artist in artists)
            {
                try
                {
                    artist.GiveInterview();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Ошибка]: {ex.Message}");
                }
            }
        }
    }
}