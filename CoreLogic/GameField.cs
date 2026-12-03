
namespace CoreLogic
{
    public class GameField
    {
        public Unit[,] Units { get; private set; }

        public int SizeX { get; private set; }
        public int SizeY { get; private set; }

        public int AllCoins { get; set; }

        public GameField(Unit[,] units, int sizeX, int sizeY, int coins)
        {
            Units = units;
            SizeX = sizeX;
            SizeY = sizeY;
            AllCoins = coins;
        }

        public Unit this[int x, int y]
        {
            set { Units[x, y] = value; }
            get { return Units[x, y]; }
        }

        public void UpdateDig(GameTime gameTime)
        {
            for(int i = 0; i < Units.GetLength(0); i++)
            {
                for (int j = 0; j < Units.GetLength(1); j++)
                {
                    if (Units[i, j].Type == UnitType.DigFloor)
                    {
                        Units[i, j].Timer += gameTime.DeltaTime;
                        if (Units[i, j].Timer >= 1.4)
                        {
                            Units[i, j].Type = UnitType.Floor;
                        }
                    }
                }
            }
        }
    }
}
