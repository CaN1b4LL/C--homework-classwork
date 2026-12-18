namespace CsInheritanceZooPV621
{


    //[Serializable]
    //public class TestException : SystemException
    //{
    //    public TestException() { }
    //    public TestException(string message) : base(message) { }
    //    public TestException(string message, Exception inner) : base(message, inner) { }
    //    protected TestException(
    //      System.Runtime.Serialization.SerializationInfo info,
    //      System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    //}
    internal class Program
    {
        static void Main(string[] args)
        {

            //Fish c = new Fish("Hello", 12), d = new Fish("Hello", 12);
            //Console.WriteLine(c.Equals(d));

            //Animal a = new Animal("Vasya", 12);
            //a.Move();
            //Bird b = new Bird("Kesha", 3, "Green");
            //b.Move();


            Animal[] zoo = new Animal[10];
            var rand = new Random();
            for (int i = 0; i < zoo.Length; i++)
            {

                zoo[i] = rand.Next(0, 4) switch
                {
                    0 => new Snake("Nagini", rand.Next(0, 100)),
                    1 => new Bird("Kesha", rand.Next(0, 5), "Red"),
                    2 => new Fish("Nemo", rand.Next(0, 3)),
                    3 => new Penguin("Lolo", rand.Next(0, 6)),
                    _ => throw new Exception("Wrong choice")
                };
            }

            foreach (var item in zoo)
            {

                if(item.GetType() == typeof(Snake))
                {
                    ((Snake)item).SnakeMethod();
                }


                //if (item is Snake snake)
                //{
                //    snake.SnakeMethod();
                //}

                //(item as Snake)?.SnakeMethod();

                //try
                //{
                //    ((Snake)item).SnakeMethod();
                //}
                //catch (Exception ex)
                //{

                //    //Console.WriteLine(ex.Message);
                //}
                //item.Move();
                //Console.WriteLine(item);
            }

            //Console.ReadKey();
        }
    }
}