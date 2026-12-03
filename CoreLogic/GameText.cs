
namespace CoreLogic
{
    public enum TypeText { Selected, NotSelected, NotSelectable }

    public class GameText
    {
        public string Text { get; set; }
        public TypeText TypeText { get; set; }
        public GameState Function { get; set; }
        public Controls Controls { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public GameText(string text, int x, int y, TypeText typeText = TypeText.NotSelectable, GameState function = GameState.Nothing, Controls controls = default)
        {
            Text = text;
            TypeText = typeText;
            Function = function;
            X = x;
            Y = y;
            Controls = controls;
        }
    }
}
