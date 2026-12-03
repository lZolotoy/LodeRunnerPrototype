
using SFML.Graphics;

namespace CoreLogic
{
    public enum GameState { 
        Playing, Pause, Win, Lose, //State of Game
        Retry, Save, ContinueGame, BackMain, CloseSession, //Different Functions
        MainMenu, ContinueSavedGame, MenuLevels, Instruction, Settings, //Menus
        Level1, Level2, Level3,  //Levels
        ChooseKey, Reset, //Settings Functions 
        Nothing //Other
    }

    public enum ApplicationType { Console, SFML }

    public class Game : GameLoop
    {
        public Game(IApplicationType appType) : base(appType)
        {
        }

        public override void LoadContent()
        {
            try
            {
                using (var stateWriter = new StreamReader("SavedInfo.txt"))
                {
                    ContinueGame = true;
                }
                using (var stateWriter = new StreamReader("SavedField.txt"))
                {
                    ContinueGame = true;
                }
            }
            catch (Exception)
            {
                ContinueGame = false;
            }
            DebugUtility.LoadFont();
        }

        public override void Initialize()
        {
            CurrentNumberLevel = 1;
            Level = new Level(CurrentNumberLevel);
        }

        public override void Update(GameTime gameTime)
        {
            SpreadTime(gameTime);
            if (GameState == GameState.Playing)
            {
                Action_Check(gameTime);
            }
        }

        public override void Draw(GameTime gameTime)
        {
            DebugUtility.DrawPerformanceData(this, Color.White);

            if (GameState == GameState.Playing)
            {
                DrawMenus.DrawLevel(Level);
                DrawMenus.DrawUserInterface(Level);
            }
            else
            {
                if (GameState == GameState.Settings || GameState == GameState.ChooseKey)
                {
                    DrawMenus.DrawSettings(GameState);
                }
                else
                {
                    if (applicationType == ApplicationType.Console && (TempState == GameState.Lose || TempState == GameState.Win))
                    {
                        Console.Clear();
                        TempState = GameState.MainMenu;
                    }
                    DrawMenus.DrawMenu(GameState);
                }
            }
        }


        //private bool isFullScreen = false;
    }
}
