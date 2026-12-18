using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    abstract class MusicalInstrument
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string CreationHistory { get; set; }

        public MusicalInstrument(string name, string description, string creationHistory)
        {
            Name = name;
            Description = description;
            CreationHistory = creationHistory;
        }

        public abstract void Sound();

        public virtual void Show()
        {
            Console.WriteLine($"Instrument: {Name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"Description: {Description}");
        }

        public virtual void History()
        {
            Console.WriteLine($"History: {CreationHistory}");
        }
    }
}
