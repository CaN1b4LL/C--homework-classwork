namespace class_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Birthday bday = new Birthday(1, 4, 2005);
            bday.PrintInfo();

            Console.WriteLine($"Day of week at birth: {bday.GetBirthDayOfWeek()}");
            Console.WriteLine($"Day of week in 2025: {bday.GetDayOfWeekInYear(2025)}");
            Console.WriteLine($"Days until birthday: {bday.GetDaysUntilBirthday()}");

            bday.SetDate(25, 12, 2006);
            bday.PrintInfo();
            Console.WriteLine($"Day of week at birth: {bday.GetBirthDayOfWeek()}");
            Console.WriteLine($"Days until birthday: {bday.GetDaysUntilBirthday()}");
        }
    }
}
