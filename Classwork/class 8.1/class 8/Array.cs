using System;
using System.Collections.Generic;
using System.Text;

namespace class_8
{
    internal class Array : IOutput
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

        public void Show()
        {
            if (_elements.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return;
            }

            foreach (int item in _elements)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        public void Show(string info)
        {
            Console.WriteLine(info);
            Show();
        }
    }
}
