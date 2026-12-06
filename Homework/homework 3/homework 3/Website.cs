using System;
using System.Collections.Generic;
using System.Text;

namespace homework_3
{
    class Website
    {
        private string _name = "Unknown";
        private string _url = "https://example.com";
        private string _description = "No description";
        private string _ipAddress = "0.0.0.0";

        public Website()
        {
        }

        public Website(string name, string url, string description, string ipAddres)
        {
            _name = name;
            _url = url;
            _description = description;
            _ipAddress = ipAddres;
        }

        public string GetName()
        {
            return _name;
        }

        public void SetName(string name)
        {
            _name = name;
        }

        public string GetUrl()
        {
            return _url;
        }

        public void SetUrl(string url)
        {
            _url = url;
        }

        public string GetDescription()
        {
            return _description;
        }

        public void SetDescription(string description)
        {
            _description = description;
        }

        public string GetIpAddress()
        {
            return _ipAddress;
        }

        public void SetIpAddress(string ipAddress)
        {
            _ipAddress = ipAddress;
        }

        public void InputData()
        {
            Console.Write("Enter website name: ");
            SetName(Console.ReadLine() ?? "");

            Console.Write("Enter website URL: ");
            SetUrl(Console.ReadLine() ?? "");

            Console.Write("Enter website description: ");
            SetDescription(Console.ReadLine() ?? "");

            Console.Write("Enter website IP address: ");
            SetIpAddress(Console.ReadLine() ?? "");
        }

        public void PrintData()
        {
            Console.WriteLine("\n~~~ Website Info ~~~");
            Console.WriteLine($"Name: {_name}");
            Console.WriteLine($"URL: {_url}");
            Console.WriteLine($"Description: {_description}");
            Console.WriteLine($"IP Address: {_ipAddress}");
        }
    }
}
