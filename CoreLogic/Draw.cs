
namespace CoreLogic
{
    public class Draw
    {
        public IDrawStrategy DrawStrategy { get; set; }

        public Draw(IDrawStrategy drawStrategy)
        {
            DrawStrategy = drawStrategy;
        }

        public void DrawLevel(Level level)
        {
            DrawStrategy.DrawLevel(level);
        }

        public void DrawUserInterface(Level level)
        {
            DrawStrategy.DrawUserInterface(level);
        }

        public void DrawMenu(GameState gameState)
        {
            DrawStrategy.DrawMenu(gameState);
        }

        public void DrawSettings(GameState gameState)
        {
            DrawStrategy.DrawSettings(gameState);
        }
    }
}
