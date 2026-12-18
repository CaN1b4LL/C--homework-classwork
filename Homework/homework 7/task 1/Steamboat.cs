using System;
using System.Collections.Generic;
using System.Text;

namespace task_1
{
    internal class Steamboat : Device
    {
        public int Passengers { get; set; }

        public Steamboat(string name, string description, int passengers)
            : base(name, description)
        {
            Passengers = passengers;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: Tu-tuuuuu!");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Passenger capacity: {Passengers}");
        }
    }
}
