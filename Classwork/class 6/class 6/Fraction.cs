using System;
using System.Collections.Generic;
using System.Text;

namespace CsOverloadOperatorsPV621
{
    internal class Fraction
    {
        private int _numerator;
        private int _denominator;

        public int Numerator
        {
            get => _numerator;
            set => _numerator = value;
        }
        public int Denominator
        {
            get => _denominator;
            set
            {
                if (value == 0)
                    throw new DivideByZeroException("Denominator cannot be zero");
                _denominator = value;

            }
        }

        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            if (denominator == 0)
                throw new DivideByZeroException("Denominator cannot be zero");
            Denominator = denominator;
        }

        public static Fraction operator *(Fraction l, Fraction r)
        {
            Fraction tmp = new(l.Numerator * r.Numerator, l.Denominator * r.Denominator);
            return tmp;
        }
        public static Fraction operator *(Fraction l, int r)
        {
            Fraction tmp = new(l.Numerator * r, l.Denominator);
            return tmp;
        }

        public static Fraction operator *(int l, Fraction r)
        {
            return r * l;
        }


        private static int Lcd(int a, int b)
        {
            int max = a > b ? a : b;
            for (int i = max; ; i += max)
            {
                if (i % a == 0 && i % b == 0)
                    return i;
            }
        }


        public static Fraction operator +(Fraction l, Fraction r)
        {
            int lcd = Lcd(l.Denominator, r.Denominator);
            int a = l.Numerator * lcd / l.Denominator;
            int b = r.Numerator * lcd / r.Denominator;
            return new Fraction(a + b, lcd);
        }

        public static bool operator ==(Fraction l, Fraction r)
        {
            int lcd = Lcd(l.Denominator, r.Denominator);
            int a = l.Numerator * lcd / l.Denominator;
            int b = r.Numerator * lcd / r.Denominator;
            return a == b;
        }
        public static bool operator !=(Fraction l, Fraction r)
        {
            return !(l == r);
        }

        public static bool operator true(Fraction obj)
        {
            return obj.Numerator != 0;
        }
        public static bool operator false(Fraction obj)
        {
            return obj.Numerator == 0;
        }

        public static Fraction operator ++(Fraction obj)
        {
            return new Fraction(obj.Numerator + obj.Denominator, obj.Denominator);
        }

        public static explicit operator double(Fraction obj)
        {
            return obj.Numerator / (double)obj.Denominator;
        }
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        public static Fraction operator -(Fraction l, Fraction r)
        {
            int lcd = Lcd(l.Denominator, r.Denominator);
            int a = l.Numerator * lcd / l.Denominator;
            int b = r.Numerator * lcd / r.Denominator;
            return new Fraction(a - b, lcd);
        }

        public static Fraction operator /(Fraction l, Fraction r)
        {
            if (r.Numerator == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero fraction");
            }
            return new Fraction(l.Numerator * r.Denominator, l.Denominator * r.Numerator);
        }

        public static Fraction operator +(Fraction l, int r)
        {
            return new Fraction(l.Numerator + r * l.Denominator, l.Denominator);
        }

        public static Fraction operator +(int l, Fraction r)
        {
            return r + l;
        }

        public static Fraction operator -(Fraction l, int r)
        {
            return new Fraction(l.Numerator - r * l.Denominator, l.Denominator);
        }

        public static Fraction operator -(int l, Fraction r)
        {
            return new Fraction(l * r.Denominator - r.Numerator, r.Denominator);
        }

        public static Fraction operator /(Fraction l, int r)
        {
            if (r == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero");
            }
            return new Fraction(l.Numerator, l.Denominator * r);
        }

        public static Fraction operator /(int l, Fraction r)
        {
            if (r.Numerator == 0)
            {
                throw new DivideByZeroException("Cannot divide be zero fraction");
            }
            return new Fraction(l * r.Denominator, r.Numerator);
        }

        public static Fraction operator -(Fraction obj)
        {
            return new Fraction(-obj.Numerator, obj.Denominator);
        }

        public static Fraction operator --(Fraction obj)
        {
            return new Fraction(obj.Numerator - obj.Denominator, obj.Denominator);
        }
    }
}
