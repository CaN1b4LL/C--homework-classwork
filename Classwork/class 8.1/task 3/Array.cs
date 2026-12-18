using System;
using System.Collections.Generic;
using System.Text;

namespace task_3
{
    internal class Array : ISort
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

        public void SortAsc()
        {
            if (_elements.Length <= 1)
            {
                return;
            }

            for (int i = 0; i < _elements.Length - 1; i++)
            {
                for (int j = 0; j < _elements.Length - 1 - i; j++)
                {
                    if (_elements[j] > _elements[j + 1])
                    {
                        int temp = _elements[j];
                        _elements[j] = _elements[j + 1];
                        _elements[j + 1] = temp;
                    }
                }
            }
        }

        public void SortDesc()
        {
            if (_elements.Length <= 1)
            {
                return;
            }

            for (int i = 0; i < _elements.Length - 1; i++)
            {
                for (int j = 0; j < _elements.Length - 1 - i; j++)
                {
                    if (_elements[j] < _elements[j + 1])
                    {
                        int temp = _elements[j];
                        _elements[j] = _elements[j + 1];
                        _elements[j + 1] = temp;
                    }
                }
            }
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
            {
                SortAsc();
            }
            else
            {
                SortDesc();
            }
        }
    }
}
