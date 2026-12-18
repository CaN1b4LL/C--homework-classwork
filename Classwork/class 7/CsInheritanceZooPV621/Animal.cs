using System;
using System.Collections.Generic;
using System.Text;

namespace CsInheritanceZooPV621
{
    abstract class Animal
    {
        public int Age { get; set; }
        public string? Name { get; set; }

        public Animal(string? name, int age)
        {
            Age = age;
            Name = name;
            
        }

        public abstract void Move();


        public override string ToString()
        {
            return $"{Name,-10} {Age,-5}";
        }

    }
}
