using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    internal class Cello : MusicalInstrument
    {
        public bool HasEndpin { get; set; }

        public Cello(string name, string description, string creationHistory, bool hasEndpin)
            : base(name, description, creationHistory)
        {
            HasEndpin = hasEndpin;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: Vmmmmm-vmmmmm! Deep resonant cello sound...");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Has endpin: {HasEndpin}");
        }
    }
}
