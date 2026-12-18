namespace task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Device[] devices = new Device[]
            {
                new Kettle("Bosch Kettle", "Electric stainless steel kettle", 1.7),
                new Microwave("Samsung Microwave", "Kitchen microwave with grill", 800),
                new Car("Toyota", "Executive sedan", 250),
                new Steamboat("Titanic II", "Large passenger steamship", 2400)
            };

            foreach (var device in devices)
            {
                device.Show();
                device.Desc();
                device.Sound();
                Console.WriteLine(new string('-', 35));
            }
        }
    }
}
