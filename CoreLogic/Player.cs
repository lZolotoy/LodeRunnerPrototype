using static SFML.Window.Keyboard;

namespace CoreLogic
{
    public enum PlayerState { Left, Right, Climb, Fall }
    public enum Controls { Left, Right, Up, Down, Dig }

    public class Player
    {
        public readonly static ConsoleKey[] DefaultConsoleControls = {
            ConsoleKey.W, ConsoleKey.S, ConsoleKey.D, ConsoleKey.A, ConsoleKey.E,
        };

        public static Dictionary<Controls, ConsoleKey?> ConsoleControls = new() {
            { Controls.Up, ConsoleKey.W },
            { Controls.Down, ConsoleKey.S},
            { Controls.Right, ConsoleKey.D},
            { Controls.Left, ConsoleKey.A},
            { Controls.Dig, ConsoleKey.E},
        };

        public readonly static Key[] DefaultSFMLControls = {
            Key.W, Key.S, Key.D, Key.A, Key.E,
        };

        public static Dictionary<Controls, Key?> SFMLControls = new() {
            { Controls.Up, Key.W },
            { Controls.Down, Key.S},
            { Controls.Right, Key.D},
            { Controls.Left, Key.A},
            { Controls.Dig, Key.E},
        };

        public int X { get; set; }
        public int Y { get; set; }

        public PlayerState PlayerState { get; set; } = PlayerState.Left;

        public Player(int y, int x)
        {
            Y = y;
            X = x;
        }

        public void LeftMove(GameField field)
        {
            if (PlayerState != PlayerState.Left)
            {
                PlayerState = PlayerState.Left;
            }
            else if (field[Y, X - 1].Type != UnitType.Floor)
            {
                MovePlayer(-1, 0);
            }
        }

        public void RightMove(GameField field)
        {
            if (PlayerState != PlayerState.Right)
            {
                PlayerState = PlayerState.Right;
            }
            else if (field[Y, X + 1].Type != UnitType.Floor)
            {
                MovePlayer(1, 0);
            }
        }

        public void UpMove(GameField field)
        {
            if (field[Y - 1, X].Type != UnitType.Floor && field[Y - 1, X].Type != UnitType.Empty ||
                field[Y - 1, X].Type != UnitType.Floor && field[Y, X].Type == UnitType.Ladder)
            {
                if (PlayerState == PlayerState.Climb && field[Y - 1, X].Type != UnitType.Ladder)
                {
                    MovePlayer(0, -1);
                    PlayerState = PlayerState.Left;
                }
                else if (PlayerState != PlayerState.Climb && field[Y - 1, X].Type == UnitType.Ladder)
                {
                    PlayerState = PlayerState.Climb;
                }
                else MovePlayer(0, -1);
            }
        }

        public void DownMove(GameField field)
        {
            if (field[Y + 1, X].Type != UnitType.Floor)
            {
                if (PlayerState != PlayerState.Climb && field[Y, X].Type != UnitType.Ladder && field[Y + 1, X].Type == UnitType.Ladder)
                {
                    MovePlayer(0, 1);
                    PlayerState = PlayerState.Climb;
                }
                else if (PlayerState != PlayerState.Climb && field[Y, X].Type == UnitType.Ladder)
                {
                    PlayerState = PlayerState.Climb;
                }
                else MovePlayer(0, 1);
            }
        }

        public void DigAction(GameField field)
        {
            if (Y + 1 < field.SizeY)
            {
                if (field[Y, X - 1].Type != UnitType.Floor && PlayerState == PlayerState.Left && field[Y + 1, X - 1].Type == UnitType.Floor)
                {
                    field[Y + 1, X - 1].Type = UnitType.DigFloor;
                    field[Y + 1, X - 1].Timer = 0;
                }
                else if (field[Y, X + 1].Type != UnitType.Floor && PlayerState == PlayerState.Right && field[Y + 1, X + 1].Type == UnitType.Floor)
                {
                    field[Y + 1, X + 1].Type = UnitType.DigFloor;
                    field[Y + 1, X + 1].Timer = 0;
                }
            }
        }

        public void FallPlayer(GameField field, Enemy enemy)
        {
            if (enemy.Y != field.SizeY - 1 || (Y + 1 != enemy.Y && X != enemy.X))
            {
                if (Y < field.SizeY - 1 && field[Y + 1, X].Type != UnitType.Floor)
                {
                    PlayerState = PlayerState.Fall;
                    Y++;
                } else
                {
                    PlayerState = PlayerState.Left;
                }
            }
        }

        private void MovePlayer(int x, int y)
        {
            X += x;
            Y += y;
        }
    }
}
