using System;
using System.Collections.Generic;

namespace Showbiz_I_True
{
    public class ShowManager
    {
        // Теперь менеджеру не нужны try-catch. Он вызывает методы только у тех, кто их поддерживает.

        public void OrganizeSinging(List<ISinger> singers)
        {
            Console.WriteLine("--- Вокальный блок ---");
            foreach (var singer in singers)
            {
                singer.Sing();
            }
        }

        public void OrganizeDancing(List<IDancer> dancers)
        {
            Console.WriteLine("\n--- Танцевальный блок ---");
            foreach (var dancer in dancers)
            {
                dancer.Dance();
            }
        }

        public void OrganizeInterviews(List<IInterviewable> celebrities)
        {
            Console.WriteLine("\n--- Пресс-конференция ---");
            foreach (var celeb in celebrities)
            {
                celeb.GiveInterview();
            }
        }
    }
}