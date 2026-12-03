using CoreLogic;

namespace CLI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game(new ConsoleApplication());
            game.Run();
        }
    }
}
