using System;

namespace Showbiz_I_True
{
    // Поп-звезда умеет и петь, и танцевать, и давать интервью.
    public class PopStar : ISinger, IDancer, IInterviewable
    {
        public void Sing()
        {
            Console.WriteLine("Поп-звезда поет под фанеру.");
        }

        public void Dance()
        {
            Console.WriteLine("Поп-звезда танцует зажигательный танец.");
        }

        public void GiveInterview()
        {
            Console.WriteLine("Поп-звезда дает интервью светской хронике.");
        }
    }
}