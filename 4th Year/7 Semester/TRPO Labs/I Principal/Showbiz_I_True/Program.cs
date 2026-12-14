using System;
using System.Collections.Generic;

namespace Showbiz_I_True
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем артистов
            RockMusician rocker = new RockMusician();
            PopStar popStar = new PopStar();
            DramaActor actor = new DramaActor();

            // Собираем списки под конкретные задачи (согласно интерфейсам)
            List<ISinger> singers = new List<ISinger> { rocker, popStar };
            List<IDancer> dancers = new List<IDancer> { popStar };
            List<IInterviewable> interviewers = new List<IInterviewable> { rocker, popStar };

            ShowManager manager = new ShowManager();

            // Запускаем программу без ошибок!
            manager.OrganizeSinging(singers);
            manager.OrganizeDancing(dancers);
            manager.OrganizeInterviews(interviewers);
        }
    }
}