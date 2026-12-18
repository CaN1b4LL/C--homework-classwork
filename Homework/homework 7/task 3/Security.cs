using System;
using System.Collections.Generic;
using System.Text;

namespace task_3
{
    internal class Security : Worker
    {
        public string ShiftZone { get; set; }

        public Security(string fullName, string position, string shiftZone)
            : base(fullName, position)
        {
            ShiftZone = shiftZone;
        }

        public override void Print()
        {
            Console.WriteLine($"Worker: {FullName} | Position: {Position} | Shift zone: {ShiftZone}");
        }
    }
}
