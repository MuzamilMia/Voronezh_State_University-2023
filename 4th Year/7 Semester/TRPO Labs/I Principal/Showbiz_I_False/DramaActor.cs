using System;

namespace Showbiz_I_False
{
    public class DramaActor : IArtist
    {
        public void ActInMovie()
        {
            Console.WriteLine("Актер драматического театра играет Гамлета.");
        }

        public void GiveInterview()
        {
            Console.WriteLine("Актер дает интервью журналу 'Искусство'.");
        }

        // МИНУС: Актер не поет и не танцует в мюзиклах (если он драматический)
        public void Sing() => throw new NotImplementedException("Актер не умеет петь!");
        public void Dance() => throw new NotImplementedException("Актер не умеет танцевать!");
    }
}