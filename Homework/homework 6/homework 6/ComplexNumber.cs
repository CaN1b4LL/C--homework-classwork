using System;
using System.Collections.Generic;
using System.Text;

namespace homework_6
{
    internal class ComplexNumber
    {
        public double X { get; set; }
        public double Y { get; set; }

        public ComplexNumber() { }

        public ComplexNumber(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static ComplexNumber operator +(ComplexNumber l, ComplexNumber r)
        {
            return new ComplexNumber(l.X + r.X, l.Y + r.Y);
        }

        public static ComplexNumber operator -(ComplexNumber l, ComplexNumber r)
        {
            return new ComplexNumber(l.X - r.X, l.Y - r.Y);
        }

        public static ComplexNumber operator *(ComplexNumber l, ComplexNumber r)
        {
            double real = l.X * r.X - l.Y * r.Y;
            double imag = l.X * r.Y + r.X * l.Y;
            return new ComplexNumber(real, imag);
        }

        public static ComplexNumber operator /(ComplexNumber l, ComplexNumber r)
        {
            double denom = r.X * r.X + r.Y * r.Y;

            if (denom == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero complex number.");
            }

            double real = (l.X * r.X + l.Y * r.Y) / denom;
            double imag = (r.X * l.Y - l.X * r.Y) / denom;
            return new ComplexNumber(real, imag);
        }

        public override string ToString()
        {
            if (Y >= 0)
            {
                return $"{X} + {Y}i";
            }
            else
            {
                return $"{X} - {-Y}i";
            }
        }
    }
}
