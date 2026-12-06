using System;
using System.Collections.Generic;
using System.Text;

namespace homework_3
{
    class Store
    {
        private string _name = "Unknown Store";
        private string _address = "No address";
        private string _profileDescription = "General store";
        private string _phone = "No phone";
        private string _email = "no-email@example.com";

        public Store()
        {
        }

        public Store(string name, string address, string profileDescription, string phone, string email)
        {
            SetName(name);
            SetAddress(address);
            SetProfileDescription(profileDescription);
            SetPhone(phone);
            SetEmail(email);
        }

        public Store(Store other)
        {
            if (other != null)
            {
                SetName(other.GetName());
                SetAddress(other.GetAddress());
                SetProfileDescription(other.GetProfileDescription());
                SetPhone(other.GetPhone());
                SetEmail(other.GetEmail());
            }
        }

        public string GetName() => _name;

        public void SetName(string name)
        {
            _name = name;
        }

        public string GetAddress() => _address;

        public void SetAddress(string address)
        {
            _address = address;
        }

        public string GetProfileDescription() => _profileDescription;

        public void SetProfileDescription(string profileDescription)
        {
            _profileDescription = profileDescription;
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
            Console.Write("Enter store name: ");
            SetName(Console.ReadLine() ?? "");

            Console.Write("Enter store address: ");
            SetAddress(Console.ReadLine() ?? "");

            Console.Write("Enter store profile description: ");
            SetProfileDescription(Console.ReadLine() ?? "");

            Console.Write("Enter store phone: ");
            SetPhone(Console.ReadLine() ?? "");

            Console.Write("Enter store email: ");
            SetEmail(Console.ReadLine() ?? "");
        }

        public void PrintData()
        {
            Console.WriteLine("\n~~~ Store Info ~~~");
            Console.WriteLine($"Name: {_name}");
            Console.WriteLine($"Address: {_address}");
            Console.WriteLine($"Profile Description: {_profileDescription}");
            Console.WriteLine($"Contact phone: {_phone}");
            Console.WriteLine($"Contact Email: {_email}");
        }
    }
}
