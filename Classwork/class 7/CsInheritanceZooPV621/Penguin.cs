using System;
using System.Collections.Generic;
using System.Text;

namespace CsInheritanceZooPV621
{
    internal class Penguin: Bird
    {
        public Penguin(string? name, int age) 
            : base(name, age, "Black&White")
        {
        }

        public override void Move()
        {
            Console.WriteLine($"Penguin {Name} is sliding");
        }
    }
}
