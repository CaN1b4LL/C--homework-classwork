using System;
using System.Collections.Generic;
using System.Text;

namespace CsInheritanceZooPV621
{
    internal class Snake : Animal
    {
        public Snake(string? name, int age) 
            : base(name, age)
        {
        }

        public override void Move()
        {
            Console.WriteLine($"Snake {Name} is crawling"); 
        }

        public void SnakeMethod()
        {
            Console.WriteLine("Some method in Snake class");
        }
    }
}
