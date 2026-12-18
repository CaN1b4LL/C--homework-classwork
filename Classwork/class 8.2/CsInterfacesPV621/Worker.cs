using System;
using System.Collections.Generic;
using System.Text;

namespace CsInterfacesPV621
{
    internal class Worker: Person, IWork
    {
        public virtual void Work()
        {
            Console.WriteLine($"Worler {Name} is working");
        }

        public override string ToString()
        {
            return $"Name: {Name}, Age: {Age}";
        }

        public int CompareTo(object? obj)
        {
            if(obj is Worker worker)
            {
                return Age.CompareTo(worker.Age);
            }
            return -1;
        }
    }
}
