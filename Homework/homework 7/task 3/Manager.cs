using System;
using System.Collections.Generic;
using System.Text;

namespace task_3
{
    internal class Manager : Worker
    {
        public string Department { get; set; }

        public Manager(string fullName, string position, string department)
            : base(fullName, position)
        {
            Department = department;
        }

        public override void Print()
        {
            Console.WriteLine($"Worker: {FullName} | Position: {Position} | Departament: {Department}");
        }
    }
}
