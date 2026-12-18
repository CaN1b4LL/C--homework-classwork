using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    internal class Trombone : MusicalInstrument
    {
        public string Material { get; set; }

        public Trombone(string name, string description, string creationHistory, string material)
            : base(name, description, creationHistory)
        {
            Material = material;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: Bwaaa-bwaaa! Deep brass trombone sound...");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Material: {Material}");
        }
    }
}
