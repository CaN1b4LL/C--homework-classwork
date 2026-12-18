namespace CsInterfacesPV621
{
    internal class Program
    {
        static void Main(string[] args)
        {

            WorkerArray arr = new WorkerArray();

            var rand = new Random();

            for (int i = 0; i < 5; i++)
            {
                arr.AddWorker(rand.Next(0, 3) switch
                {
                    0 => new Worker { Name = "Worker", Age = rand.Next(18,100) },
                    1 => new Robot { SerialNumber = $"{rand.Next(1000000, 1000000000)}" },
                    2 => new Digger { Name = "Digger", Age = rand.Next(24,69) }
                });
            }
            //arr.StartWorking();

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}
            arr.SortByAge();
            foreach (var worker in arr)
            {
                Console.WriteLine(worker);
            }

            //Worker d1 = new Digger { Name = "Worker" };
            //Digger d2 = new Digger { Name = "Digger" };
            //IWork d3 = new Digger { Name = "IWork" };
            //d1.Work();
            //d2.Work();
            //d3.Work();
            //IWork[] arr = new IWork[10];
            //var rand = new Random();

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    arr[i] = rand.Next(0, 3) switch
            //    {
            //        0 => new Worker { Name = "Worker", Age = 23 },
            //        1 => new Robot { SerialNumber = $"{rand.Next(1000000,1000000000)}" },
            //        2 => new Digger { Name = "Digger", Age=34 }
            //    };

            //}

            //foreach (var i in arr)
            //{
            //    i.Work();
            //}
        }
    }
}
