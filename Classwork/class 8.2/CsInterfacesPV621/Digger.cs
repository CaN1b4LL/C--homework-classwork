using System;
using System.Collections.Generic;
using System.Text;

namespace CsInterfacesPV621
{
    internal class Digger:Worker, IWork
    {
        void IWork.Work()
        {
            Console.WriteLine($"IWork: Digger {Name} is digging");
        }
        public override void Work()
        {
            Console.WriteLine($"Worker: Digger {Name} is digging");
        }
    }
}
