namespace task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Array numbers = new Array();
            for (int i = 0; i <= 10; i++)
            {
                numbers.Add(i);
            }

            numbers.Add(11);
            numbers.Add(12);
            numbers.Add(13);
            numbers.Add(14);
            numbers.Add(15);

            Console.WriteLine($"Length: {numbers.Length}");
            Console.WriteLine($"Max: {numbers.Max()}");
            Console.WriteLine($"Min: {numbers.Min()}");
            Console.WriteLine($"Avg: {numbers.Avg()}");
            Console.WriteLine($"Search 12: {numbers.Search(12)}");
            Console.WriteLine($"Search 99: {numbers.Search(99)}");

        }
    }
}
