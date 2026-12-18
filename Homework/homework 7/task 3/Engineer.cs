using System;
using System.Collections.Generic;
using System.Text;

namespace task_3
{
    internal class Engineer : Worker
    {
        public string Specialization { get; set; }

        public Engineer(string fullName, string position, string specialization)
            : base(fullName, position)
        {
            Specialization = specialization;
        }

        public override void Print()
        {
            Console.WriteLine($"Worker: {FullName} | Position: {Position} | Specialization: {Specialization}");
        }
    }
}
