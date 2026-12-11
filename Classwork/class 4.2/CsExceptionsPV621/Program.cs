using System.Text;

namespace CsExceptionsPV621
{
    internal class Program
    {
        static (int, int) GenerateTwoRandomNumbers(int min, int max)
        {
            Random rand = new Random();

            return (rand.Next(min, max), rand.Next(min, max));
        }

        static int Quot(int a, int b)
        {
            try
            {
                return a / b;
            }
            catch (Exception ex)
            {

                throw new ArgumentException("Second arg cannot be zero", ex);
            }
        }
        static void Main(string[] args)
        {
            /*
            var p = new Point(12, 23);
            Console.WriteLine($"X = {p.X}, Y = {p.Y}");
            p.X = 1;
            p.Y = 4;
            Console.WriteLine($"X = {p.X}, Y = {p.Y}");
            (int x, int y) = p;
            Console.WriteLine($"X = {x}, Y = {y}");
            //var result = GenerateTwoRandomNumbers(-10, 10);
            //(int first, int second) result = GenerateTwoRandomNumbers(-10, 10);
            //Console.WriteLine($"First: {result.Item1}, Second: {result.Item2}");
            //Console.WriteLine($"First: {result.first}, Second: {result.second}");

            //(int first, int second) = GenerateTwoRandomNumbers(-10, 10);
            //Console.WriteLine($"First: {first}, Second: {second}");

            //int a = 3, b = 5;
            //(a, b) = (b, a);

            //Console.WriteLine($"A = {a}, B = {b}");
            */
            /*
            Console.OutputEncoding = Encoding.UTF8;
            // try, throw, catch, finally
            try
            {
                Console.Write("Enter the first number->");
                int a = int.Parse(Console.ReadLine());
                Console.Write("Enter the second number->");
                int b = int.Parse(Console.ReadLine());

                int res = Quot(a, b);

                if (res < 0)
                    throw new ArithmeticException("Result cannot be negative");

                Console.WriteLine($"{a} / {b} = {res}");
            }
            catch(Exception ex) when (ex.InnerException != null) 
            {
                Console.WriteLine($"Filter Error: {ex.Message}");
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format Error: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Divide Error: {ex.Message}");
            }
            catch (ArithmeticException ex)
            {
                Console.WriteLine($"Arithmetic Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch
            {
                Console.WriteLine("Error");
            }
            */

            int a = int.MaxValue;
            Console.WriteLine(a);
            try
            {
                unchecked
                {
                    a += 1;
                }
                Console.WriteLine(a);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"{ex.GetType()}: {ex.Message} ");
            }

        }
    }
}
