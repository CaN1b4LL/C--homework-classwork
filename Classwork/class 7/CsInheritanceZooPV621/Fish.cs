using System;
using System.Collections.Generic;
using System.Text;

namespace CsInheritanceZooPV621
{
    internal class Fish:Animal
    {
        public Fish(string name, int age)
            :base(name, age)
        {

        }
         public override void Move()
        {
            Console.WriteLine($"Fish {Name} is swimming");
        }
        public override bool Equals(object? obj)
        {
            if(obj is Fish fish)
            {
                return fish.Name == this.Name && fish.Age == Age;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (Name?.GetHashCode() ?? 0) ^ Age.GetHashCode();
        }
    }
}
