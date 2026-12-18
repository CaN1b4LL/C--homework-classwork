using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    internal class Ukulele : MusicalInstrument
    {
        public string Size { get; set; }

        public Ukulele(string name, string description, string creationHistory, string size)
            : base(name, description, creationHistory)
        {
            Size = size;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: Plink-plank-plunk! Cheerful ukulele strumming...");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Size: {Size}");
        }
    }
}
