using System;

namespace Showbiz_I_True
{
    // Музыкант реализует ТОЛЬКО те интерфейсы, которые ему нужны.
    public class RockMusician : ISinger, IInterviewable
    {
        public void Sing()
        {
            Console.WriteLine("Рок-музыкант играет соло на гитаре.");
        }

        public void GiveInterview()
        {
            Console.WriteLine("Музыкант дает интервью журналу 'Рок-Звезда'.");
        }
    }
}