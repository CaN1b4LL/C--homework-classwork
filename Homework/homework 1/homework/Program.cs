using System.Net.WebSockets;
using System.Threading.Channels;

namespace homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // task 1

            //Console.Write("Enter a number between 1 and 100: ");
            //int number = int.Parse(Console.ReadLine());

            //if (number < 1 || number > 100)
            //{
            //    Console.WriteLine("Error! The number must be between 1 and 100.");
            //}
            //else if (number % 3 == 0 && number % 5 == 0)
            //{
            //    Console.WriteLine("Fizz Buzz");
            //}
            //else if (number % 3 == 0)
            //{
            //    Console.WriteLine("Fizz");
            //}
            //else if (number % 5 == 0)
            //{
            //    Console.WriteLine("Buzz");
            //}
            //else
            //{
            //    Console.WriteLine(number);
            //}

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 2

            //Console.Write("Enter a number: ");
            //double val = double.Parse(Console.ReadLine());

            //Console.Write("Enter percentage: ");
            //double percent = double.Parse(Console.ReadLine());

            //double result = val * percent / 100;

            //Console.WriteLine($"Result: {result}");

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 3

            //Console.Write("Enter digit 1: ");
            //int d1 = int.Parse(Console.ReadLine());

            //Console.Write("Enter digit 2: ");
            //int d2 = int.Parse(Console.ReadLine());

            //Console.Write("Enter digit 3: ");
            //int d3 = int.Parse(Console.ReadLine());

            //Console.Write("Enter digit 4: ");
            //int d4 = int.Parse(Console.ReadLine());

            //int number = d1 * 1000 + d2 * 100 + d3 * 10 + d4;

            //Console.WriteLine($"Result: {number}");

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 4

            //Console.Write("Enter a six-digit number: ");
            //int number = int.Parse(Console.ReadLine());

            //if (number < 100000)
            //{
            //    Console.WriteLine("Error! The number must be six-digit.");
            //    return;
            //}

            //Console.Write("Enter first digit position (1-6): ");
            //int pos1 = int.Parse(Console.ReadLine());

            //Console.Write("Enter second digit position (1-6): ");
            //int pos2 = int.Parse(Console.ReadLine());

            //if (pos1 < 1 || pos1 > 6 || pos2 < 1 || pos2 > 6)
            //{
            //    Console.WriteLine("Error! Positions must be between 1 and 6: ");
            //}

            //int d1 = number / 100000 % 10;
            //int d2 = number / 10000 % 10;
            //int d3 = number / 1000 % 10;
            //int d4 = number / 100 % 10;
            //int d5 = number / 10 % 10;
            //int d6 = number % 10;

            //int val1 = d1;
            //if (pos1 == 2) { val1 = d2; }
            //else if (pos1 == 3) { val1 = d3; }
            //else if (pos1 == 4) { val1 = d4; }
            //else if (pos1 == 5) { val1 = d5; }
            //else if (pos1 == 6) { val1 = d6; }

            //int val2 = d1;
            //if (pos2 == 2) { val2 = d2; }
            //else if (pos2 == 3) { val2 = d3; }
            //else if (pos2 == 4) { val2 = d4; }
            //else if (pos2 == 5) { val2 = d5; }
            //else if (pos2 == 6) { val2 = d6; }

            //if (pos1 == 1) { d1 = val2; }
            //else if (pos1 == 2) { d2 = val2; }
            //else if (pos1 == 3) { d3 = val2; }
            //else if (pos1 == 4) { d4 = val2; }
            //else if (pos1 == 5) { d5 = val2; }
            //else if (pos1 == 6) { d6 = val2; }

            //if (pos2 == 1) { d1 = val1; }
            //else if (pos2 == 2) { d2 = val1; }
            //else if (pos2 == 3) { d3 = val1; }
            //else if (pos2 == 4) { d4 = val1; }
            //else if (pos2 == 5) { d5 = val1; }
            //else if (pos2 == 6) { d6 = val1; }

            //int result = d1 * 100000 + d2 * 10000 + d3 * 1000 + d4 * 100 + d5 * 10 + d6;
            //Console.WriteLine($"Result: {result}");

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 5

            //Console.Write("Enter a date (dd..mm..yyyy): ");
            //DateTime date = DateTime.Parse(Console.ReadLine());

            //string season;
            //if (date.Month == 12 || date.Month == 1 || date.Month == 2)
            //{
            //    season = "Winter";
            //}
            //else if (date.Month >= 3 && date.Month <= 5)
            //{
            //    season = "Spring";
            //}
            //else if (date.Month >= 6 && date.Month <= 8)
            //{
            //    season = "Summer";
            //}
            //else
            //{
            //    season = "Autumn";
            //}

            //Console.WriteLine($"{season} {date.DayOfWeek}");

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 6

            //Console.Write("Enter temperature: ");
            //double temp = double.Parse(Console.ReadLine());

            //Console.WriteLine("Choose conversion: ");
            //Console.WriteLine("1 - Fahrenheit to Celsius");
            //Console.WriteLine("2 - Celsius to Fahrenheit");
            //Console.Write("Your choice (1 or 2): ");
            //int choice = int.Parse(Console.ReadLine());

            //if (choice == 1)
            //{
            //    double celsius = (temp - 32) * 5.0 / 9.0;
            //    Console.WriteLine($"Celsius: {celsius}");
            //}
            //else if (choice == 2)
            //{
            //    double fahrenheit = temp * 9.0 / 5.0 + 32;
            //    Console.WriteLine($"Fahrenheit: {fahrenheit}");
            //}
            //else
            //{
            //    Console.WriteLine("Error! Choose 1 or 2.");
            //}

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 7

            //Console.Write("Enter start of range: ");
            //int start = int.Parse(Console.ReadLine());

            //Console.Write("Enter end of range: ");
            //int end = int.Parse(Console.ReadLine());

            //if (start > end)
            //{
            //    int temp = start;
            //    start = end;
            //    end = temp;
            //}

            //if (start % 2 != 0)
            //{
            //    start = start + 1;
            //}

            //Console.WriteLine($"Even numbers in range {start}..{end}: ");

            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }
            //if (start <= end) { Console.WriteLine($"{start} "); start = start + 2; }

            //Console.WriteLine();

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 8

            //Console.Write("Enter a positive number: ");
            //int number = int.Parse(Console.ReadLine());

            //int digitsCount = 0;
            //if (number >= 1 && number <= 9) { digitsCount = 1; }
            //else if (number >= 10 && number <= 99) { digitsCount = 2; }
            //else if (number >= 100 && number <= 999) { digitsCount = 3; }
            //else if (number >= 1000 && number <= 9999) { digitsCount = 4; }

            //int d1 = number / 1000 % 10;
            //int d2 = number / 100 % 10;
            //int d3 = number / 10 % 10;
            //int d4 = number % 10;

            //double p1 = (d1 > 0) ? Math.Pow(d1, digitsCount) : 0;
            //double p2 = (d2 > 0) ? Math.Pow(d2, digitsCount) : 0;
            //double p3 = (d3 > 0) ? Math.Pow(d3, digitsCount) : 0;
            //double p4 = (d4 > 0) ? Math.Pow(d4, digitsCount) : 0;

            //int sum = (int)(p1 + p2 + p3 + p4);

            //if (sum == number)
            //{
            //    Console.WriteLine($"{number} is an Armstrong number.");
            //}
            //else
            //{
            //    Console.WriteLine($"{number} is NOT an Armstrong number.");
            //}

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 9

            //Console.Write("Enter a positive number: ");
            //int num = int.Parse(Console.ReadLine());

            //int sum = 0;

            //if (num > 1 && num % 1 == 0) { sum += 1; }
            //if (num > 2 && num % 2 == 0) { sum += 2; }
            //if (num > 3 && num % 3 == 0) { sum += 3; }
            //if (num > 4 && num % 4 == 0) { sum += 4; }
            //if (num > 5 && num % 5 == 0) { sum += 5; }
            //if (num > 6 && num % 6 == 0) { sum += 6; }
            //if (num > 7 && num % 7 == 0) { sum += 7; }
            //if (num > 8 && num % 8 == 0) { sum += 8; }
            //if (num > 9 && num % 9 == 0) { sum += 9; }
            //if (num > 10 && num % 10 == 0) { sum += 10; }
            //if (num > 11 && num % 11 == 0) { sum += 11; }
            //if (num > 12 && num % 12 == 0) { sum += 12; }
            //if (num > 13 && num % 13 == 0) { sum += 13; }

            //if (num > 0 && sum == num)
            //{
            //    Console.WriteLine($"{num} is a perfect number.");
            //}
            //else
            //{
            //    Console.WriteLine($"{num} is NOT a perfect number.");
            //}

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        }
    }
}
