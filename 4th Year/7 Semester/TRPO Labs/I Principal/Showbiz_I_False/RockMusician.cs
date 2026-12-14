using System;

namespace Showbiz_I_False
{
    public class RockMusician : IArtist
    {
        public void Sing()
        {
            Console.WriteLine("Рок-музыкант играет соло на гитаре и орет в микрофон.");
        }

        // МИНУС: Рок-музыкант не танцует! Заглушка.
        public void Dance()
        {
            throw new NotImplementedException("Музыкант не умеет танцевать!");
        }

        // МИНУС: И не снимается в кино! Заглушка.
        public void ActInMovie()
        {
            throw new NotImplementedException("Музыкант не актер!");
        }

        // МИНУС: И терпеть не может журналистов!
        public void GiveInterview()
        {
            throw new NotSupportedException("Музыкант отказывается от интервью!");
        }
    }
}