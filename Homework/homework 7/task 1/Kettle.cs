using System;
using System.Collections.Generic;
using System.Text;

namespace task_1
{
    internal class Kettle : Device
    {
        public double Volume { get; set; }

        public Kettle(string name, string description, double volume)
            : base(name, description)
        {
            Volume = volume;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: Whistling.. fssssssssssssssssshh!");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Volume: {Volume} L");
        }
    }
}
