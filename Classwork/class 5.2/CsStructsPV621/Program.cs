/*namespace MyNamespace.InnerNamespace
{
  
        class Program
        {

        }
   
}
class Program
{
    public void Info()
    {
        Console.WriteLine("Hello");
    }
}
*/

using static System.Math;

namespace CsStructsPV621
{

     enum Colors
    {
        Red = 255,
        Green=0,
        Blue
    }


    internal class Program
    {
        static void InputName(ref Person p)
        {
            Console.Write("Enter the name->");
            p.Name = Console.ReadLine();
        }
        static void Main(string[] args)
        {

            foreach (ConsoleColor color in Enum.GetValues(typeof(ConsoleColor)))
            {
                Console.ForegroundColor = color;
                Console.BackgroundColor = 15-color;
                Console.WriteLine($"{(int)color,-5}{color}".PadRight(40));
            }

            
            //Colors color = Colors.Red;

            //Console.WriteLine((int)color);


            //Console.WriteLine(Pow(2,10));
            //global::Program obj = new global::Program();
            //    Person p = new Person();
            //    InputName(ref p);
            //    Console.WriteLine(p);

            //Random? rand = null;
            //Console.Write("Make your choice (g - generate, p - pass)");
            //string? buf = Console.ReadLine();
            //if (buf == "g")
            //{
            //    rand = new Random();
            //}
            
            //    int? n = rand?.Next(0, 100);
            //    Console.WriteLine(n);

            //Person p = new Person();
            //p.Age = n ?? 0;

            ////if(n.HasValue)
            ////    p.Age = n.Value;
            ////else
            ////    p.Age = 0;

            //string? s = "null";

            //Console.WriteLine(s?.ToLower());

        }
    }
}
