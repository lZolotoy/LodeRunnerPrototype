
namespace CoreLogic
{
    public interface IDrawStrategy
    {
        public void DrawUnit(Unit unit);
        public void DrawEnemy(Enemy enemy, GameField field);
        public void DrawPlayer(Player player, GameField field);
        public void DrawField(GameField field);
        public void DrawLevel(Level level);

        public void DrawUserInterface(Level level);

        public void DrawText(GameText gameText, int length, GameState? gameState);

        public void DrawMenu(GameState gameState);

        public void DrawArrows(GameText item, GameState gameState);

        public void DrawSettings(GameState gameState);

        public Dictionary<GameState, GameText[]> Menus { get; set; }
    } 
}
