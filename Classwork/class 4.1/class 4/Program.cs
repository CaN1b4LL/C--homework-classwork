using System.ComponentModel;
using System.Net;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

namespace class_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter 1st equation (A1, B1, C1): ");
                LinearEquation eq1 = LinearEquation.Parse(Console.ReadLine());

                Console.Write("Enter 2st equation (A2, B2, C2): ");
                LinearEquation eq2 = LinearEquation.Parse(Console.ReadLine());

                eq1.Print();
                eq2.Print();

                double[] solution = LinearEquation.Solve(eq1, eq2);
                Console.WriteLine($"Solution: x = {solution[0]}, y = {solution[1]}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format error: {ex.Message}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Math error: {ex.Message}");
            }
        }
    }
}
