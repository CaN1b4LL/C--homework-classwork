using System.Text;
using System.Transactions;

namespace homework_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // task 1

            //int[] A = new int[5];
            //double[,] B = new double[3, 4];

            //Console.WriteLine("Enter 5 integer elements for array A: ");
            //for (int i = 0; i < A.Length; i++)
            //{
            //    Console.Write($"A[{i}] = ");
            //    A[i] = int.Parse(Console.ReadLine());
            //}

            //Random rand = new Random();
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        B[i, j] = Math.Round(rand.NextDouble() * 10, 1);
            //    }
            //}

            //Console.WriteLine("\nArray A:");
            //foreach (int item in A)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();

            //Console.WriteLine("\nMatrix B: ");
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        Console.Write($"{B[i, j],6:F1}");
            //    }
            //    Console.WriteLine();
            //}

            //double max = A[0];
            //double min = A[0];
            //double totalSum = 0;
            //double totalProduct = 1;
            //int evenSumA = 0;
            //double oddColumnsSumB = 0;

            //for (int i = 0; i < A.Length; i++)
            //{
            //    if (A[i] > max) { max = A[i]; }
            //    if (A[i] < min) { min = A[i]; }

            //    totalSum += A[i];
            //    totalProduct *= A[i];

            //    if (A[i] % 2 == 0)
            //    {
            //        evenSumA += A[i];
            //    }
            //}

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        if (B[i, j] > max) { max = B[i, j]; }
            //        if (B[i, j] < min) { min = B[i, j]; }

            //        totalSum += B[i, j];
            //        totalProduct *= B[i, j];

            //        if ((j + 1) % 2 != 0)
            //        {
            //            oddColumnsSumB += B[i, j];
            //        }
            //    }
            //}

            //Console.WriteLine("\nResults:");
            //Console.WriteLine($"Overall max: {max}");
            //Console.WriteLine($"Overall min: {min}");
            //Console.WriteLine($"Total sum: {Math.Round(totalSum, 2)}");
            //Console.WriteLine($"Total product: {Math.Round(totalProduct, 4)}");
            //Console.WriteLine($"Sum of even elements in A: {evenSumA}");
            //Console.WriteLine($"sum of odd columns in B: {Math.Round(oddColumnsSumB)}");

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 2

            //Console.Write("Enter a string: ");
            //string text = Console.ReadLine() ?? "";

            //Console.Write("Enter shift: ");
            //int shift = int.Parse(Console.ReadLine() ?? "");

            //StringBuilder encryptedBuilder = new StringBuilder();
            //foreach (char ch in text)
            //{
            //    if (ch >= 'A' && ch <= 'Z')
            //    {
            //        int s = ((shift % 26) + 26) % 26;
            //        encryptedBuilder.Append((char)('A' + (ch - 'a' + s) % 26));
            //    }
            //    else if (ch >= 'a' && ch <= 'z')
            //    {
            //        int s = ((shift % 26) + 26) % 26;
            //        encryptedBuilder.Append((char)('a' + (ch - 'a' + s) % 26));
            //    }
            //    else
            //    {
            //        encryptedBuilder.Append(ch);
            //    }
            //}

            //string encrypted = encryptedBuilder.ToString();

            //StringBuilder decryptedBuilder = new StringBuilder();
            //foreach (char ch in encrypted)
            //{
            //    if (ch >= 'A' && ch <= 'Z')
            //    {
            //        int s = ((-shift % 26) + 26) % 26;
            //        decryptedBuilder.Append((char)('A' + (ch - 'A' + s) % 26));
            //    }
            //    else if (ch >= 'a' && ch <= 'z')
            //    {
            //        int s = ((-shift % 26) + 26) % 26;
            //        decryptedBuilder.Append((char)('a' + (ch - 'a' + s) % 26));
            //    }
            //    else
            //    {
            //        decryptedBuilder.Append(ch);
            //    }
            //}

            //string decrypted = decryptedBuilder.ToString();

            //Console.WriteLine($"Encrypted: {encrypted}");
            //Console.WriteLine($"Decrypted: {decrypted}");

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            // task 3

            //Console.Write("Enter expression: ");
            //string input = Console.ReadLine() ?? "";

            //string expr = input.Replace(" ", "").Replace('-', '-');

            //int result = 0;
            //int curNumber = 0;
            //char sign = '+';
            //bool hasNumber = false;

            //for (int i = 0; i < expr.Length; i++)
            //{
            //    char ch = expr[i];

            //    if (char.IsDigit(ch))
            //    {
            //        curNumber = curNumber * 10 + (ch - '0');
            //        hasNumber = true;
            //    }
            //    else if (ch == '+' || ch == '-')
            //    {
            //        if (hasNumber)
            //        {
            //            result = (sign == '+') ? result + curNumber : result - curNumber;
            //            curNumber = 0;
            //            hasNumber = false;
            //        }

            //        sign = ch;
            //    }
            //}

            //if (hasNumber)
            //{
            //    result = (sign == '+') ? result + curNumber : result - curNumber;
            //}

            //Console.WriteLine($"Result: {result}");

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        }
    }
}
