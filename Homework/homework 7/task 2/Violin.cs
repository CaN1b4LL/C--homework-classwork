using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    internal class Violin : MusicalInstrument
    {
        public int StringsCount { get; set; }

        public Violin(string name, string description, string creationHistory, int stringsCount)
            : base(name, description, creationHistory)
        {
            StringsCount = stringsCount;
        }

        public override void Sound()
        {
            Console.WriteLine($"{Name}: Screech-Screech! Melodic violin sound...");
        }

        public override void Desc()
        {
            base.Desc();
            Console.WriteLine($"Strings count: {StringsCount}");
        }
    }
}
