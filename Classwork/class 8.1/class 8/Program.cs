namespace class_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Array numbers = new Array();
            numbers.Add(2);
            numbers.Add(4);
            numbers.Add(6);

            numbers.Show();
            Console.WriteLine("-------------------------");
            numbers.Show("Array elements with info message:");

            Console.WriteLine("-------------------------");

            Array preset = new Array(new int[] { 10, 20, 30 });
            preset.Show("Preset array:");
        }
    }
}
