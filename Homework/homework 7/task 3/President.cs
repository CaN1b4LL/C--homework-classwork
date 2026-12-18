using System;
using System.Collections.Generic;
using System.Text;

namespace task_3
{
    internal class President : Worker
    {
        public string CompanyName { get; set; }

        public President(string fullName, string position, string companyName)
            : base(fullName, position)
        {
            CompanyName = companyName;
        }

        public override void Print()
        {
            Console.WriteLine($"Worker: {FullName} | Position: {Position} | Company: {CompanyName}");
        }
    }
}
