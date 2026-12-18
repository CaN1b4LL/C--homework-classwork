using System;
using System.Collections.Generic;
using System.Text;

namespace task_1
{
    abstract class Device
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Device(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public abstract void Sound();

        public virtual void Show()
        {
            Console.WriteLine($"Device: {Name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"Description: {Description}");
        }
    }
}
