using System;
using System.Collections.Generic;
using System.Text;

namespace CsInheritanceZooPV621
{
   internal class Bird: Animal
    {
        public string Color { get; set; }
        public Bird(string? name, int age, string color)
            :base(name, age)
        {
            this.Color = color;
        }
        public override void Move()
        {
            Console.WriteLine($"Bird {Name} is flying");
        }

        public override string ToString()
        {
            return $"{base.ToString()}{Color}";
        }
    }
}
