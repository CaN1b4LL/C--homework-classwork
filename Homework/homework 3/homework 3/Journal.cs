using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace homework_3
{
    class Journal
    {
        private string _title = "Unknown";
        private int _foundationYear = 2000;
        private string _description = "No description";
        private string _phone = "No phone";
        private string _email = "no-email@example.com";

        public Journal()
        {
        }

        public Journal(string title, int foundationYear, string description, string phone, string email)
        {
            SetTitle(title);
            SetFoundationYear(foundationYear);
            SetDescription(description);
            SetPhone(phone);
            SetEmail(email);
        }

        public string GetTitle() => _title;

        public void SetTitle(string title)
        {
            _title = title;
        }

        public int GetFoundationYear() => _foundationYear;

        public void SetFoundationYear(int year)
        {
            _foundationYear = year;
        }

        public string GetDescription() => _description;

        public void SetDescription(string description)
        {
            _description = description;
        }

        public string GetPhone() => _phone;

        public void SetPhone(string phone)
        {
            _phone = phone;
        }

        public string GetEmail() => _email;

        public void SetEmail(string email)
        {
            _email = email;
        }

        public void InputData()
        {
            Console.Write("Enter journal title: ");
            SetTitle(Console.ReadLine() ?? "");

            Console.Write("Enter Foundation year: ");
            if (int.TryParse(Console.ReadLine(), out int year))
            {
                SetFoundationYear(year);
            }
            else
            {
                Console.WriteLine("Invalid year format, keeping default value.");
            }

            Console.Write("Enter description: ");
            SetDescription(Console.ReadLine() ?? "");

            Console.Write("Enter contact phone: ");
            SetPhone(Console.ReadLine() ?? "");

            Console.Write("Enter contact email: ");
            SetEmail(Console.ReadLine() ?? "");
        }

        public void PrintData()
        {
            Console.WriteLine("\n~~~ Journal Info ~~~");
            Console.WriteLine($"Title: {_title}");
            Console.WriteLine($"Foundation Year: {_foundationYear}");
            Console.WriteLine($"Description: {_description}");
            Console.WriteLine($"Contact Phone: {_phone}");
            Console.WriteLine($"Contact Email: {_email}");
        }
    }
}
