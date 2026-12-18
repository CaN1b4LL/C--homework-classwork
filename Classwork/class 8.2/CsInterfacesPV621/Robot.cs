using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace CsInterfacesPV621
{
    internal class Robot:IWork
    {
        public string SerialNumber { get; set; } = string.Empty;

        public void Work()
        {
            Console.WriteLine($"Robot {SerialNumber} is working");
        }
        public override string ToString()
        {
            return $"Robot: {SerialNumber}";
        }

        public int CompareTo(object? obj)
        {
            return -1;
        }
    }
}
