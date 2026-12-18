namespace CsOverloadOperatorsPV621
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var rand = new Random();

            FractionArray arr = new FractionArray(5);
            Console.WriteLine(arr.Length);
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = new Fraction(rand.Next(10), rand.Next(1, 10));
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            //var a = new Fraction(1, 2);
            //Fraction b = new(3, 5);


            //double d = (double)a;
            //Console.WriteLine(d);
            ////Console.WriteLine(a++);
            
            //Console.WriteLine(a);



            //Fraction c = a * b;
            //Fraction c = a * 3;
            //Fraction c = 3 * a;
            //Fraction c = a + b;

            //Console.WriteLine($"{c}");


            //Console.WriteLine($"{a == b}");

            //if(a)
            //{
            //    Console.WriteLine("True");
            //}
            //else
            //{
            //    Console.WriteLine("False");
            //}


        }
    }
}
