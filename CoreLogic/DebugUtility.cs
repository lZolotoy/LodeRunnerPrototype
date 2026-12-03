using System;
using SFML.Graphics;
using SFML.System;

namespace CoreLogic
{
    public static class DebugUtility
    {
        public const string CONSOLE_FONT_PATH = "./fonts/Roboto-Light.ttf";

        public static Font consoleFont;

        public static void LoadFont()
        {
            consoleFont = new Font(CONSOLE_FONT_PATH);
        }

        public static void DrawPerformanceData(GameLoop gameLoop, Color fontColor)
        {
            if (consoleFont == null)
                return;

            string totalTimeElapsedStr = gameLoop.GameTime.TotalTimeElapsed.ToString("0.000");
            string deltaTimeStr = gameLoop.GameTime.DeltaTime.ToString("0.00000");
            float fps = 1f/gameLoop.GameTime.DeltaTimeUnscaled;
            string fpsStr = fps.ToString("0.00");

            Text text = new Text(totalTimeElapsedStr, consoleFont, characterSize);
            text.Position = new Vector2f(4f, characterSize * Y); //8f
            text.FillColor = fontColor;

            Text textB = new Text(deltaTimeStr, consoleFont, characterSize);
            textB.Position = new Vector2f(4f, characterSize * (Y + 1)); //38f
            textB.FillColor = fontColor;

            Text textC = new Text(fpsStr, consoleFont, characterSize); //68f
            textC.Position = new Vector2f(4f, characterSize * (Y + 2));
            textC.FillColor = fontColor;

            gameLoop.Window.Draw(text);
            gameLoop.Window.Draw(textB);
            gameLoop.Window.Draw(textC);
        }

        private const uint characterSize = 40; //30

        private const float Y = 8f / characterSize;
    }
}
