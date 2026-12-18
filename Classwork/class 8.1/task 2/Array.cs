using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace task_2
{
    internal class Array : IMath
    {
        private int[] _elements = new int[0];

        public int Length => _elements.Length;

        public int this[int pos]
        {
            get => _elements[pos];
            set => _elements[pos] = value;
        }

        public Array(int[] elements)
        {
            _elements = elements ?? new int[0];
        }

        public Array()
        {
        }

        public void Add(int value)
        {
            System.Array.Resize(ref _elements, _elements.Length + 1);
            _elements[^1] = value;
        }

        public int Max()
        {
            if (_elements.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return 0;
            }

            int max = _elements[0];
            for (int i = 1; i < _elements.Length; i++)
            {
                if (_elements[i] > max)
                {
                    max = _elements[i];
                }
            }
            return max;
        }

        public int Min()
        {
            if (_elements.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return 0;
            }

            int min = _elements[0];
            for (int i = 1; i < _elements.Length; i++)
            {
                if (_elements[i] < min)
                {
                    min = _elements[i];
                }
            }
            return min;
        }

        public float Avg()
        {
            if (_elements.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return 0f;
            }

            long sum = 0;
            foreach (var item in _elements)
            {
                sum += item;
            }
            return (float)sum / _elements.Length;
        }

        public bool Search(int valueToSearch)
        {
            foreach (var item in _elements)
            {
                if (item == valueToSearch)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
