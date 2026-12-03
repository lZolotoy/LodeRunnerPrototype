using CoreLogic;

namespace GUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game(new GUIApplication());
            game.Run();
        }
    }
}
