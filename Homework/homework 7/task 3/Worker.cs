using System;
using System.Collections.Generic;
using System.Text;

namespace task_3
{
    abstract class Worker
    {
        public string FullName { get; set; }
        public string Position { get; set; }

        public Worker(string fullName, string position)
        {
            FullName = fullName;
            Position = position;
        }

        public abstract void Print();
    }
}
