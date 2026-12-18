namespace task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MusicalInstrument[] instruments = new MusicalInstrument[]
            {
                new Violin("Concert Violin", "Classic wooden string instrument", "Emetgence of modern form in 16th-century Italy", 4),
                new Trombone("Tenor Trombone", "Brass wind instrument with a telescoping slide", "Develiped in the mid-15th century from the sackbut", "Brass"),
                new Ukulele("Soprano Ukulele", "Compact four-stringet Hawaiian lute", "Created in the late 19th century in Hawaii", "Soprano"),
                new Cello("Orchestral Cello", "Large bowed string instrument played seated", "Evolved in the 16th century alongside the violin family", true)
            };

            foreach (MusicalInstrument instrument in instruments)
            {
                instrument.Show();
                instrument.Desc();
                instrument.History();
                instrument.Sound();
                Console.WriteLine("------------------------------------------------");
            }
        }
    }
}
