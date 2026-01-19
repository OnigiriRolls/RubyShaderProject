namespace Hello_Triangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            using (Game game = new Game(800, 600, "My first triangle"))
            {
                game.Run();
            }
        }
    }
}
