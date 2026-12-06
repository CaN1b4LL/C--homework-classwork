using System;
using System.Collections.Generic;
using System.Text;

namespace CsClassesPv621
{
    partial class Person
    {
        /*
         public
         private
         protected
         internal
         protected internal
         private protected
         */
        public const string Planet = "Earth";
        private static int _number;
        private string _name = "Noname";
        private DateTime _birthdate;
        private readonly bool _male;
        public int Height { get; set; }
        public static int Number => _number;
        static Person()
        {
            Console.WriteLine(Planet);
            _number = 0;
        }

        public Person()//:this("Noname", DateTime.Now)
        {
            _number++;
        }
        public Person(string name, DateTime birthdate)
        {
            this._name = name;
            _birthdate = birthdate;
            _number++;
        }
        public Person(string name, DateTime birthdate,
            bool male, int height)
        {
            _male = male;
            Height = height;
            Name = name;
            Birthdate = birthdate;
            _number++;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public DateTime Birthdate
        {
            get => _birthdate;
            set => _birthdate = value;
        }

        public bool Male
        {
            get => _male;
            init => _male = value;
        }

        //public string GetName()
        //{
        //    return _name;
        //}

        //public void SetName(string name)
        //{
        //    _name=name;
        //}
       

    }
}
