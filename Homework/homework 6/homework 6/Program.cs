namespace homework_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ComplexNumber z1 = new ComplexNumber(3, 2);
            ComplexNumber z2 = new ComplexNumber(1, -4);

            Console.WriteLine($"z1 = {z1}");
            Console.WriteLine($"z2 = {z2}");
            Console.WriteLine($"z1 + z2 = {z1 + z2}");
            Console.WriteLine($"z1 - z2 = {z1 - z2}");
            Console.WriteLine($"z1 * z2 = {z1 * z2}");
            Console.WriteLine($"z1 / z2 = {z1 / z2}");
        }
    }
}
