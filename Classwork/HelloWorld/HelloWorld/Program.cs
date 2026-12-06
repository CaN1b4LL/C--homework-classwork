namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
byte        Byte
int         Int32
short       Int16
long        Int64
float       Single
double      Double
decimal     Decimal
char        Char
bool        Boolean
DateTime    DateTime

string      String
Array
*/

            //Console.Write("Enter your name: ");
            //string name = Console.ReadLine();

            //Console.WriteLine($"Hello, {name}!");

            //Console.Write("Enter the first number-> ");
            //int a = int.Parse(Console.ReadLine());
            //Console.Write("Enter the second number-> ");
            //int b = Convert.ToInt32(Console.ReadLine());


            //int result = a + b;
            //Console.WriteLine($"{a} + {b} = {result}");

            //double a = (double)5;
            //int b = (int)a;

            // +, -, *, /, %, ++, --
            // >, <, >=, <=, ==, !=
            // &&, ||, !



            //Console.Write("Enter the first number-> ");
            //int a = int.Parse(Console.ReadLine());
            //Console.Write("Enter the second number-> ");
            //int b = Convert.ToInt32(Console.ReadLine());

            //int max = a > b ? a : b;

            ////int max = 0;

            ////if(a > b)
            ////{
            ////    max = a;
            ////}
            ////else
            ////{
            ////    max = b;
            ////}

            //Console.WriteLine($"Max = {max}");




            //Console.Write("Enter a day-> ");
            //int day = int.Parse(Console.ReadLine());
            //string dayOfWeek = "";
            //switch(day)
            //{
            //    case 1:
            //        dayOfWeek = "Monday";
            //        break;
            //    case 2:
            //        dayOfWeek = "Tuesday";
            //        break;
            //    case 3:
            //        dayOfWeek = "Wednesday";
            //        break;
            //    case 4:
            //        dayOfWeek = "Thursday";
            //        break;
            //    case 5:
            //        dayOfWeek = "Friday";
            //        break;
            //    case 6:
            //        dayOfWeek = "Saturday";
            //        break;
            //    case 7:
            //        dayOfWeek = "Sunday";
            //        break;
            //    default:
            //        dayOfWeek = "Error. Wrong day";
            //        break;
            //}
            //Console.WriteLine(dayOfWeek);


            //Console.Write("Enter a day-> ");
            //int day = int.Parse(Console.ReadLine());
            //string dayOfWeek = day switch
            //{
            //    1 => "Monday",
            //    2 => "Tuesday",
            //    3 => "Wednesday",
            //    4 => "Thursday",
            //    5 => "Friday",
            //    6 => "Saturday",
            //    7 => "Sunday",
            //    _ => "Error. Wrong day",
            //};
            //Console.WriteLine(dayOfWeek);


            // for, while, do while

            //for (int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine("Hello world");
            //}

            //int n = 0;
            //while (n < 10)
            //{
            //    Console.WriteLine("Hello world");
            //    n++;
            //}

            //int n = 0;
            //do
            //{
            //    Console.WriteLine("Hello world");
            //    n++;
            //} while (n < 10);

            //foreach(char c in "Hello")
            //{
            //    Console.WriteLine(c);
            //}

            //DateTime dt = DateTime.Now;
            //DateTime dt = DateTime.Today;
            //DateTime dt = DateTime.Parse("2026.12.1 21:48:32");
            DateTime dt = new DateTime(2026, 12, 1, 21, 48, 32);
            Console.WriteLine(dt);
            Console.WriteLine(dt.ToLongDateString());
            Console.WriteLine(dt.ToShortDateString());
            Console.WriteLine(dt.ToShortTimeString());
            Console.WriteLine(dt.ToLongTimeString());
        }
    }
}
