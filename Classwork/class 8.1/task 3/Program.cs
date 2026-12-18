namespace task_3
{
    internal class Program
    {
        static void PrintArray(Array array)
        {
            if (array.Length == 0)
            {
                Console.WriteLine("[empty]");
                return;
            }

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
                if (i < array.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Array num = new Array();
            num.Add(10);
            num.Add(-3);
            num.Add(23);
            num.Add(2);
            num.Add(6);
            num.Add(-4);

            Console.Write("Initial: ");
            PrintArray(num);

            num.SortAsc();
            Console.Write("In ascending order (SortAsc): ");
            PrintArray(num);

            num.SortDesc();
            Console.Write("Descending (SortDesc): ");
            PrintArray(num);

            num.SortByParam(true);
            Console.Write("SortByParam (true): ");
            PrintArray(num);

            num.SortByParam(false);
            Console.Write("SortByParam (false): ");
            PrintArray(num);

            ISort sorter = num;
            sorter.SortAsc();
            Console.Write("via ISort.SortAsc(): ");
            PrintArray(num);

            Array empty = new Array();
            empty.SortAsc();
            empty.SortDesc();
            empty.SortByParam(true);
            Console.WriteLine($"Empty array, Length: {empty.Length}");
        }
    }
}
