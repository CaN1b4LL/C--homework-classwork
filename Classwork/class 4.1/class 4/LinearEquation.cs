using System;
using System.Collections.Generic;
using System.Text;

namespace class_4
{
    internal class LinearEquation
    {
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

        public LinearEquation()
        { }

        public LinearEquation(int a, int b, int c)
        {
            A = a;
            B = b;
            C = c;
        }

        public static LinearEquation Parse(string input)
        {
            if (input == null || input.Length == 0)
            {
                throw new FormatException("Input string cannot be empty.");
            }

            string[] rawParts = input.Split(' ', ',');

            string[] parts = new string[3];
            int count = 0;

            for (int i = 0; i < rawParts.Length; i++)
            {
                if (rawParts[i] != "")
                {
                    if (count == 3)
                    {
                        throw new FormatException("Wrong format");
                    }

                    parts[count] = rawParts[i];
                    count++;
                }
            }

            if (count != 3)
            {
                throw new FormatException("Wrong format");
            }

            int a = int.Parse(parts[0]);
            int b = int.Parse(parts[1]);
            int c = int.Parse(parts[2]);

            return new LinearEquation(a, b, c);
        }

        public void Print()
        {
            Console.WriteLine($"{A}*x + {B}*y = {C}");
        }

        public static double[] Solve(LinearEquation eq1, LinearEquation eq2)
        {
            int d = eq1.A * eq2.B - eq2.A * eq1.B;

            if (d == 0)
            {
                throw new ArgumentOutOfRangeException("Solution does not exist (determinant is zero).");
            }

            double x = (double)(eq1.C * eq2.B - eq2.C * eq1.B) / d;
            double y = (double)(eq1.A * eq2.C - eq2.A * eq1.C) / d;

            double[] result = new double[2];
            result[0] = x;
            result[1] = y;

            return result;
        }
    }
}
