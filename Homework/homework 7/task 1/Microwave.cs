using System;
using System.Collections.Generic;
using System.Text;

namespace task_1
{
    internal class Microwave : Device
    {
        public int Power { get; set; }

        public Microwave(string name, string description, int power)
            : base(name, description)
        {
            Power = power;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: beeep-beeep-beepp!");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Power: {Power} W");
        }
    }
}
