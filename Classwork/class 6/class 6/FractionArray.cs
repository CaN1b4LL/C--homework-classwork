using System;
using System.Collections.Generic;
using System.Text;

namespace CsOverloadOperatorsPV621
{
    internal class FractionArray
    {
        private Fraction[] _arr;

        public FractionArray(int size)
        {
            _arr = new Fraction[size];
        }
        public int Length => _arr.Length;

        public Fraction this[int index] 
        {
            get=> _arr[index];
            set => _arr[index] = value;
        }

    }
}
