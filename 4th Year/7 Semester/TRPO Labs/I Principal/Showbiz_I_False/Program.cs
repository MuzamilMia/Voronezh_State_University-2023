using System;
using System.Collections.Generic;

namespace Showbiz_I_False
{
    class Program
    {
        static void Main(string[] args)
        {
            List<IArtist> participants = new List<IArtist>
            {
                new RockMusician(),
                new DramaActor()
            };

            ShowManager manager = new ShowManager();
            manager.StartShow(participants);
        }
    }
}