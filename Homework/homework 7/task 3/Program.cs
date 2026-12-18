using System.Security.Permissions;

namespace task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Worker[] workers = new Worker[]
            {
                new President("Atrhur Pendelton", "President", "Horizon Corp"),
                new Security("Marcus Vance", "Security Officer", "Main Gate"),
                new Manager("Elena Rostova", "Project Manager", "Software Delivery"),
                new Engineer("Victor Koval", "Systems Engineer", "Embedded Electronics")
            };

            foreach (Worker worker in workers)
            {
                worker.Print();
            }
        }
    }
}
