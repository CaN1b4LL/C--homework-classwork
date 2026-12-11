using System;
using System.Collections.Generic;
using System.Text;

namespace class_5
{
    struct Birthday
    {
        private DateTime _birthdayDate;

        public Birthday(int day, int month, int year)
        {
            _birthdayDate = new DateTime(year, month, day);
        }

        public void SetDate(int day, int month, int year)
        {
            _birthdayDate = new DateTime(year, month, day);
        }

        public DayOfWeek GetBirthDayOfWeek()
        {
            return _birthdayDate.DayOfWeek;
        }

        public DayOfWeek GetDayOfWeekInYear(int year)
        {
            DateTime targetDate = new DateTime(year, _birthdayDate.Month, _birthdayDate.Day);
            return targetDate.DayOfWeek;
        }

        public int GetDaysUntilBirthday()
        {
            DateTime today = DateTime.Today;
            DateTime nextBirthday = new DateTime(today.Year, _birthdayDate.Month, _birthdayDate.Day);

            if (nextBirthday < today)
            {
                nextBirthday = nextBirthday.AddYears(1);
            }

            return (nextBirthday - today).Days;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Birth date: {_birthdayDate.ToString("dd.MM.yyyy")}");
        }
    }
}
