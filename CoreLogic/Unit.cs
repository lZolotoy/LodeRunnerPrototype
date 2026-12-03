

namespace CoreLogic
{
    public enum UnitType { Empty, Floor, Gold, Ladder, Teleport, DigFloor }

    public class Unit
    {
        public static Dictionary<(int Y, int X), bool> TeleportsPair = new();

        public int X { get; set; }
        public int Y { get; set; }
        public UnitType Type { get; set; }

        public float Timer { get; set; } = 0;

        public Unit(int y, int x, UnitType type)
        {
            Y = y;
            X = x;
            Type = type;

            if (type == UnitType.Teleport)
            {
                TeleportsPair.TryAdd((Y, X), false);
                CheckActivating();
            }
        }

        public static void ActivatePlayer(Player player)
        {
            if (!TeleportsPair[(player.Y, player.X)])
            {
                for (int i = 0; i < TeleportsPair.Count; i++)
                {
                    if (TeleportsPair.ElementAt(i).Key.Y != player.Y && TeleportsPair.ElementAt(i).Key.X != player.X)
                    {
                        player.Y = TeleportsPair.ElementAt(i).Key.Y;
                        player.X = TeleportsPair.ElementAt(i).Key.X;
                        TeleportsPair[(player.Y, player.X)] = true;
                        return;
                    }
                }
            }
        }

        public static (int y, int x)? ActivateEnemy(Enemy enemy)
        {
            if (!TeleportsPair[(enemy.Y, enemy.X)])
            {
                for (int i = 0; i < TeleportsPair.Count; i++)
                {
                    if (TeleportsPair.ElementAt(i).Key.Y != enemy.Y && TeleportsPair.ElementAt(i).Key.X != enemy.X)
                    {
                        enemy.Y = TeleportsPair.ElementAt(i).Key.Y;
                        enemy.X = TeleportsPair.ElementAt(i).Key.X;
                        TeleportsPair[(enemy.Y, enemy.X)] = true;
                        return (enemy.Y, enemy.X);
                    }
                }
            }
            return (enemy.Y, enemy.X);
        }

        public static void CheckActivating()
        {
            for (int i = 0; i < TeleportsPair.Count; i++)
            {
                TeleportsPair[TeleportsPair.ElementAt(i).Key] = false;
            }
        }

        public void FallGold(GameField field)
        {
            field[Y, X].Type = UnitType.Empty;

            while (Y < field.SizeY - 1 && (field[Y + 1, X].Type == UnitType.Empty || field[Y + 1, X].Type == UnitType.DigFloor))
            {
                Y++;
            }

            if (field[Y, X].Type == UnitType.DigFloor)
            {
                Y--;
                field[Y, X].Type = UnitType.Gold;
            }
            else
            {
                field[Y, X].Type = UnitType.Gold;
            }
        }
    }
}
