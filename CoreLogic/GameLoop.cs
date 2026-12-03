using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;
using System.Reflection.Emit;
using System.Security.AccessControl;
using static SFML.Window.Keyboard;

namespace CoreLogic
{
    public abstract class GameLoop
    {
        public static bool ContinueGame = false;
        public static bool IsUsedSave = false;

        public const int TARGET_FPS = 60;
        public const float TIME_UNTIL_UPDATE = 1f / TARGET_FPS;
        
        public RenderWindow? Window { get; protected set; }

        public GameTime GameTime { get; protected set; }
        public Level Level { get; protected set; }

        public Color WindowClearColor { get; protected set; } = Color.Black;

        public GameState GameState;

        public int CurrentNumberLevel;

        public GameState TempState;

        public IDrawStrategy DrawStrategy;
        public ApplicationType applicationType;
        public Draw DrawMenus { get; protected set; }

        public GameLoop(IApplicationType appType)
        {
            DrawStrategy = appType.GetDrawStrategyType();
            applicationType = appType.GetApplicationType();
            Window = appType.GetWindow();

            GameTime = new GameTime();
            DrawMenus = new Draw(DrawStrategy);

            if (Window != null)
            {
                Window.Closed += Window_Close;
                Window.KeyPressed += Key_Pressed_GUI;
                Window.Resized += Window_Resized;
            }
        }

        public void Run()
        {
            LoadContent();
            Initialize();

            float totalTimeBeforeUpdate = 0f;
            float previousTimeElapsed = 0f;
            float deltaTime = 0f;
            float totalTimeElapsed = 0f;

            GameState = GameState.MainMenu;

            Clock clock = new Clock();

            if (applicationType == ApplicationType.SFML)
            { 
                while (Window.IsOpen && GameState != GameState.CloseSession)
                {
                    Window.DispatchEvents();

                    totalTimeElapsed = clock.ElapsedTime.AsSeconds();
                    deltaTime = totalTimeElapsed - previousTimeElapsed;
                    previousTimeElapsed = totalTimeElapsed;

                    totalTimeBeforeUpdate += deltaTime;

                    if (totalTimeBeforeUpdate >= TIME_UNTIL_UPDATE)
                    {
                        GameTime.Update(totalTimeBeforeUpdate, totalTimeElapsed);
                        totalTimeBeforeUpdate = 0f;

                        Update(GameTime);

                        Window.Clear(WindowClearColor);
                        Draw(GameTime);
                        Window.Display();
                    }
                }
            }
            else if (applicationType == ApplicationType.Console)
            {
                while (GameState != GameState.CloseSession)
                {
                    Update(GameTime);

                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(true);

                        Key_Pressed_Console(key);
                    }

                    Draw(GameTime);
                    Thread.Sleep(30);
                }
            }
        }

        public abstract void LoadContent();
        public abstract void Initialize();
        public abstract void Update(GameTime gameTime);
        public abstract void Draw(GameTime gameTime);

        private void Key_Pressed_Console(ConsoleKeyInfo keyInfo)
        {
            var key = keyInfo.Key;
            if (GameState == GameState.Playing)
            {
                if (key == ConsoleKey.Escape)
                {
                    GameState = GameState.Pause;
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (key == Player.ConsoleControls[Controls.Up])
                {
                    Level.Player.UpMove(Level.Field);
                }
                else if (key == Player.ConsoleControls[Controls.Down])
                {
                    Level.Player.DownMove(Level.Field);
                }
                else if (key == Player.ConsoleControls[Controls.Left])
                {
                    Level.Player.LeftMove(Level.Field);
                }
                else if (key == Player.ConsoleControls[Controls.Right])
                {
                    Level.Player.RightMove(Level.Field);
                }
                else if (key == Player.ConsoleControls[Controls.Dig])
                {
                    Level.Player.DigAction(Level.Field);
                }
            }
            else if (GameState == GameState.ChooseKey)
            {
                switch (key)
                {
                    case ConsoleKey.Escape:
                    case ConsoleKey.Enter:
                        Exit();
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    default:
                        ChangeKey(key);
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                }
            }
            else if (GameState == GameState.Pause)
            {
                switch (key)
                {
                    case ConsoleKey.Escape:
                        IsUsedSave = false;
                        GameState = GameState.Playing;
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    case ConsoleKey.UpArrow:
                        InteractUp();
                        break;
                    case ConsoleKey.DownArrow:
                        InteractDown();
                        break;
                    case ConsoleKey.Enter:
                        CheckSelected();
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        EvalSelected();
                        break;
                }
            }
            else if (GameState == GameState.Win)
            {
                switch (key)
                {
                    case ConsoleKey.Escape:
                    case ConsoleKey.Enter:
                        Exit();
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                }
            }
            else
            {
                switch (key)
                {
                    case ConsoleKey.Escape:
                        Exit();
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    case ConsoleKey.UpArrow:
                        InteractUp();
                        break;
                    case ConsoleKey.DownArrow:
                        InteractDown();
                        break;
                    case ConsoleKey.Enter:
                        CheckSelected();
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        EvalSelected();
                        break;
                }
            }
        }

        private void Key_Pressed_GUI(object? sender, KeyEventArgs args)
        {
            var key = args.Code;
            //if (key == Key.F11)
            //{
            //    Window.Close();

            //    isFullScreen = !isFullScreen;
            //    var app = isFullScreen ? new GUIApplication(true) : new GUIApplication();

            //    applicationType = app.GetApplicationType();
            //    drawStrategy = app.GetDrawStrategyType();
            //    DrawMenus = new Draw(drawStrategy);
            //    Window = app.GetWindow();

            //    Window.Closed += Window_Close;
            //    Window.KeyPressed += Key_Pressed_GUI;
            //    Window.Resized += Window_Resized;

            //    Window.SetFramerateLimit(120);
            //}

            if (GameState == GameState.Playing)
            {
                if (key == Key.Escape)
                {
                    GameState = GameState.Pause;
                }
                else if (key == Player.SFMLControls[Controls.Up])
                {
                    Level.Player.UpMove(Level.Field);
                }
                else if (key == Player.SFMLControls[Controls.Down])
                {
                    Level.Player.DownMove(Level.Field);
                }
                else if (key == Player.SFMLControls[Controls.Left])
                {
                    Level.Player.LeftMove(Level.Field);
                }
                else if (key == Player.SFMLControls[Controls.Right])
                {
                    Level.Player.RightMove(Level.Field);
                }
                else if (key == Player.SFMLControls[Controls.Dig])
                {
                    Level.Player.DigAction(Level.Field);
                }
            }
            else if (GameState == GameState.ChooseKey)
            {
                switch (key)
                {
                    case Key.Escape:
                    case Key.Enter:
                        Exit(sender, args);
                        break;
                    default:
                        ChangeKey(key);
                        break;
                }
            }
            else if (GameState == GameState.Pause)
            {
                switch (key)
                {
                    case Key.Escape:
                        IsUsedSave = false;
                        GameState = GameState.Playing;
                        break;
                    case Key.Up:
                        InteractUp();
                        break;
                    case Key.Down:
                        InteractDown();
                        break;
                    case Key.Enter:
                        CheckSelected();
                        EvalSelected(sender, args);
                        break;
                }
            }
            else if (GameState == GameState.Win)
            {
                switch (key)
                {
                    case Key.Escape:
                    case Key.Enter:
                        Exit(sender, args);
                        break;
                }
            }
            else
            {
                switch (key)
                {
                    case Key.Escape:
                        Exit(sender, args);
                        break;
                    case Key.Up:
                        InteractUp();
                        break;
                    case Key.Down:
                        InteractDown();
                        break;
                    case Key.Enter:
                        CheckSelected();
                        EvalSelected(sender, args);
                        break;
                }
            }
        }

        private void Window_Close(object? sender, EventArgs args)
        {
            ((RenderWindow?)sender)?.Close();
        }

        private void Window_Resized(object? sender, SizeEventArgs args)
        {
            ((RenderWindow?)sender)?.SetView(new View(new FloatRect(0.0f, 0.0f, args.Width, args.Height)));
        }

        private float fallPlayerTime = 0;
        private float enemySpawnTime = 0;
        private float enemyMoveTime = 0;
        private float fallEnemyTime = 0;

        public void Action_Check(GameTime gameTime)
        {
            GameField field = Level.Field;
            Player player = Level.Player;
            Enemy enemy = Level.SoloEnemy;

            field.UpdateDig(gameTime);

            GameState = Level.Decrease();

            if (GameState == GameState.Playing)
            {
                GameState = Level.Enemy_Touched();
            }

            TempState = GameState;

            if (field[player.Y, player.X].Type == UnitType.Floor)
            {
                player.Y--;
            }

            if (field[enemy.Y, enemy.X].Type == UnitType.Floor)
            {
                enemy.Y--;
            }

            if (player.Y < field.SizeY - 1 &&
                (player.PlayerState == PlayerState.Fall ||
                field[player.Y + 1, player.X].Type == UnitType.Empty ||
                field[player.Y + 1, player.X].Type == UnitType.DigFloor ||
                field[player.Y + 1, player.X].Type == UnitType.Gold ||
                field[player.Y + 1, player.X].Type == UnitType.Teleport))
            {
                if (fallPlayerTime > gameTime.DeltaTime * 2)
                {
                    player.FallPlayer(field, enemy);
                    fallPlayerTime = 0;
                }
            }

            if (enemy.Y < field.SizeY - 1 &&
                (enemy.EnemyState == EnemyState.Fall ||
                field[enemy.Y + 1, enemy.X].Type == UnitType.Empty ||
                field[enemy.Y + 1, enemy.X].Type == UnitType.DigFloor ||
                field[enemy.Y + 1, enemy.X].Type == UnitType.Gold ||
                field[enemy.Y + 1, enemy.X].Type == UnitType.Teleport))
            {
                if (fallEnemyTime > gameTime.DeltaTime * 2)
                {
                    enemy.FallEnemy(field);
                    fallEnemyTime = 0;
                }
            }

            for (int y = 0; y < field.SizeY; y++)
            {
                for (int x = 0; x < field.SizeX; x++)
                {
                    if (field[y, x].Type == UnitType.Gold)
                    {
                        if (y < field.SizeY - 1 && (field[y + 1, x].Type == UnitType.Empty || field[y + 1, x].Type == UnitType.DigFloor))
                        {
                            field[y, x].FallGold(field);
                        }
                    }
                }
            }

            if (!enemy.IsSpawned && (enemy.X != player.X || enemy.Y != player.Y))
            {
                if (enemySpawnTime > 2)
                {
                    enemy.IsSpawned = true;
                    enemySpawnTime = 0;
                }
            }

            if (field[player.Y, player.X].Type == UnitType.Teleport)
            {
                Unit.ActivatePlayer(player);
            }

            if (enemy.IsSpawned)
            {
                if (enemyMoveTime > 0.35)
                {
                    enemy.MoveToPlayer(Level);
                    enemyMoveTime = 0;
                }

                if (field[enemy.Y, enemy.X].Type == UnitType.Teleport)
                {
                    Unit.ActivateEnemy(enemy);
                }

                if (field[player.Y, player.X].Type != UnitType.Teleport && field[enemy.Y, enemy.X].Type != UnitType.Teleport)
                {
                    Unit.CheckActivating();
                }
            }
            else if (field[player.Y, player.X].Type != UnitType.Teleport)
            {
                Unit.CheckActivating();
            }
        }

        public float SpreadTime(GameTime gameTime)
        {
            float time = gameTime.DeltaTime;
            fallPlayerTime += time;
            fallEnemyTime += time;
            if (!Level.SoloEnemy.IsSpawned && (Level.Player.X != Level.SoloEnemy.X || Level.Player.Y != Level.SoloEnemy.Y))
            {
                enemySpawnTime += time;
            }
            if (Level.SoloEnemy.IsSpawned)
            {
                enemyMoveTime += time;
            }

            return time;
        }

        private void InteractDown()
        {
            int lengthArray = DrawStrategy.Menus[GameState].Length;

            if (DrawStrategy.Menus.ContainsKey(GameState))
            {
                for (int i = 0; i < lengthArray; i++)
                {
                    var item = DrawStrategy.Menus[GameState][i];
                    if (item.TypeText == TypeText.Selected)
                    {
                        if (i + 1 < lengthArray && DrawStrategy.Menus[GameState][i + 1].TypeText != TypeText.NotSelectable)
                        {
                            item.TypeText = TypeText.NotSelected;
                            DrawStrategy.Menus[GameState][i + 1].TypeText = TypeText.Selected;
                        }
                        break;
                    }
                }
            }
        }

        private void InteractUp()
        {
            int lengthArray = DrawStrategy.Menus[GameState].Length;

            if (DrawStrategy.Menus.ContainsKey(GameState))
            {
                for (int i = lengthArray - 1; i >= 0; i--)
                {
                    var item = DrawStrategy.Menus[GameState][i];
                    if (item.TypeText == TypeText.Selected)
                    {
                        if (i > 0 && DrawStrategy.Menus[GameState][i - 1].TypeText != TypeText.NotSelectable)
                        {
                            item.TypeText = TypeText.NotSelected;
                            DrawStrategy.Menus[GameState][i - 1].TypeText = TypeText.Selected;
                        }
                        break;
                    }
                }
            }
        }

        private void Exit(object? sender = null, EventArgs args = null)
        {
            if (GameState == GameState.MainMenu)
            {
                if (applicationType == ApplicationType.SFML)
                {
                    Window_Close(sender, args);
                }
                else if (applicationType == ApplicationType.Console)
                {
                    GameState = GameState.CloseSession;
                }
            }
            else if (GameState == GameState.ChooseKey)
            {
                GameState = GameState.Settings;
            }
            else
            {
                GameText needText = new GameText("", 0, 0, TypeText.NotSelected);

                if (DrawStrategy.Menus.ContainsKey(GameState))
                {
                    int lengthArray = DrawStrategy.Menus[GameState].Length;

                    for (int i = 0; i < lengthArray; i++)
                    {
                        var item = DrawStrategy.Menus[GameState][i];
                        if (item.TypeText == TypeText.Selected)
                        {
                            needText = item;
                        }
                    }
                }

                needText.TypeText = TypeText.NotSelected;
                if (DrawStrategy.Menus.ContainsKey(GameState))
                {
                    int lengthArray = DrawStrategy.Menus[GameState].Length;

                    for (int i = 0; i < lengthArray; i++)
                    {
                        var item = DrawStrategy.Menus[GameState][i];
                        if (item.TypeText == TypeText.NotSelected || item.TypeText == TypeText.Selected)
                        {
                            item.TypeText = TypeText.Selected;
                            break;
                        }
                    }
                }

                GameState = GameState.MainMenu;
            }
        }

        private void CheckSelected()
        {
            GameText needText = new GameText("", 0, 0, TypeText.NotSelected);

            if (DrawStrategy.Menus.ContainsKey(GameState))
            {
                int lengthArray = DrawStrategy.Menus[GameState].Length;

                for (int i = 0; i < lengthArray; i++)
                {
                    var item = DrawStrategy.Menus[GameState][i];
                    if (item.TypeText == TypeText.Selected)
                    {
                        needText = item;
                    }
                }
            }

            if (needText.Function == GameState.BackMain)
            {
                needText.TypeText = TypeText.NotSelected;
                if (DrawStrategy.Menus.ContainsKey(GameState))
                {
                    int lengthArray = DrawStrategy.Menus[GameState].Length;

                    for (int i = 0; i < lengthArray; i++)
                    {
                        var item = DrawStrategy.Menus[GameState][i];
                        if (item.TypeText == TypeText.NotSelected)
                        {
                            item.TypeText = TypeText.Selected;
                            break;
                        }
                    }
                }
            }

            GameState = needText.Function;
        }

        private void EvalSelected(object? sender = null, EventArgs args = null)
        {
            if (GameState != GameState.Pause)
            {
                IsUsedSave = false;
            }

            if (GameState == GameState.CloseSession)
            {
                if (applicationType == ApplicationType.SFML)
                {
                    Window_Close(sender, args);
                }
            }
            else if (GameState == GameState.Save)
            {
                Level.SaveLevel();
                ContinueGame = true;
                IsUsedSave = true;
                GameState = GameState.Pause;
            }
            else if (GameState == GameState.Retry)
            {
                Level = new Level(CurrentNumberLevel);
                GameState = GameState.Playing;
            }
            else if (GameState == GameState.ContinueGame)
            {
                GameState = GameState.Playing;
            }
            else if (GameState == GameState.BackMain)
            {
                GameState = GameState.MainMenu;
            }
            else if (GameState == GameState.Reset)
            {
                ResetKeys();
                GameState = GameState.Settings;
            }
            else
            {
                fallPlayerTime = 0;
                enemySpawnTime = 0;
                enemyMoveTime = 0;
                fallEnemyTime = 0;

                if (GameState == GameState.Level1)
                {
                    CurrentNumberLevel = 1;
                    Level = new Level(CurrentNumberLevel);
                    GameState = GameState.Playing;
                }
                else if (GameState == GameState.Level2)
                {
                    CurrentNumberLevel = 2;
                    Level = new Level(CurrentNumberLevel);
                    GameState = GameState.Playing;
                }
                else if (GameState == GameState.Level3)
                {
                    CurrentNumberLevel = 3;
                    Level = new Level(CurrentNumberLevel);
                    GameState = GameState.Playing;
                }
                else if (GameState == GameState.ContinueSavedGame)
                {
                    if (ContinueGame)
                    {
                        try
                        {
                            Level = new Level(0, ContinueGame);
                            CurrentNumberLevel = Level.LevelNumber;
                            GameState = GameState.Playing;
                        }
                        catch (Exception)
                        {
                            ContinueGame = false;
                            GameState = GameState.MainMenu;
                        }
                    }
                    else
                    {
                        GameState = GameState.MainMenu;
                    }
                }
            }
        }

        private void ResetKeys()
        {
            if (applicationType == ApplicationType.Console)
            {
                for (int i = 0; i < Player.ConsoleControls.Count; i++)
                {
                    Player.ConsoleControls[Player.ConsoleControls.ElementAt(i).Key] = Player.DefaultConsoleControls[i];
                }
            }
            else if (applicationType == ApplicationType.SFML)
            {
                for (int i = 0; i < Player.SFMLControls.Count; i++)
                {
                    Player.SFMLControls[Player.SFMLControls.ElementAt(i).Key] = Player.DefaultSFMLControls[i];
                }
            }
        }

        private void ChangeKey(ConsoleKey key)
        {
            int index = 0;
            if (DrawStrategy.Menus.ContainsKey(GameState.Settings))
            {
                foreach (var item in DrawStrategy.Menus[GameState.Settings])
                {
                    if (item.Y != 0 && item.Y != 8 && item.Y != 10)
                    {
                        var element = Player.ConsoleControls.ElementAt(index);

                        if (element.Value == key)
                        {
                            Player.ConsoleControls[element.Key] = null;
                        }
                        else if (item.TypeText == TypeText.Selected)
                        {
                            Player.ConsoleControls[item.Controls] = key;
                        }
                        index++;
                    }
                }
            }

            GameState = GameState.Settings;
        }

        private void ChangeKey(Key key)
        {
            int index = 0;
            if (DrawStrategy.Menus.ContainsKey(GameState.Settings))
            {
                foreach (var item in DrawStrategy.Menus[GameState.Settings])
                {
                    if (item.Y != 1 && item.Y != 12 && item.Y != 14)
                    {
                        var element = Player.SFMLControls.ElementAt(index);

                        if (element.Value == key)
                        {
                            Player.SFMLControls[element.Key] = null;
                        }
                        else if (item.TypeText == TypeText.Selected)
                        {
                            Player.SFMLControls[item.Controls] = key;
                        }
                        index++;
                    }
                }
            }

            GameState = GameState.Settings;
        }
    }
}
