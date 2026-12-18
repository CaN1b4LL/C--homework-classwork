using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace task_1
{
    internal class Car : Device
    {
        public int MaxSpeed { get; set; }

        public Car(string name, string description, int maxSpeed)
            : base(name, description)
        {
            MaxSpeed = maxSpeed;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: vroom-vroom!");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Max speed: {MaxSpeed} km/h");
        }
    }
}
