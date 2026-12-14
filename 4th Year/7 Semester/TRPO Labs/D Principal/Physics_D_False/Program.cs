using System;

namespace Physics_D_False
{
    class Program
    {
        static void Main(string[] args)
        {
            ReactorController controller = new ReactorController();

            controller.RunExperiment("Синтез изотопов", 450);
            controller.ShutdownReactor();
        }
    }
}