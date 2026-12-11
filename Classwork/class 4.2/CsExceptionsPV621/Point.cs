using System;
using System.Collections.Generic;
using System.Text;

namespace CsExceptionsPV621
{
    internal class Point
    {
        private int _x;
        private int _y;

        public Point()
        {}
        public Point(int x, int y)
        {
            _x = x; 
            _y = y;
        }

        public void Deconstruct(out  int x, out int y)
        {
            x = _x;
            y = _y;
        }
        public int X
        {
            get => _x;
            set
            {
                if (value >= 0)
                    _x = value;
            }
        }
        public int Y
        {
            get => _y;
            set
            {
                if (value >= 0)
                    _y = value;
            }
        }
    }
}
