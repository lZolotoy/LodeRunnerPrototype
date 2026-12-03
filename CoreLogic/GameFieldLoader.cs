
using System.Drawing;
using System.IO;

namespace CoreLogic
{
    public class GameFieldLoader
    {
        public GameFieldLoader(string filePath) 
        {
            this.filePath = filePath;
        }

        public GameField GetGameField(bool isContinue = false)
        {
            string[] fileMap = File.ReadAllLines(filePath);
            int sizeY = fileMap.Length;
            int sizeX = fileMap[0].Length;
            char[,] pattern = new char[sizeY, sizeX];
            for (int i = 0; i < sizeY; i++)
                for (int j = 0; j < sizeX; j++)
                    pattern[i, j] = fileMap[i][j];
            
            Unit[,] units = FillMap(sizeX, sizeY, pattern, isContinue);

            return new GameField(units, sizeX, sizeY, allCoins);
        }

        private readonly string filePath;
        
        private int allCoins;

        private Unit[,] FillMap(int sizeX, int sizeY, char[,] pattern, bool isContinue = false)
        {
            allCoins = 0;
            Unit[,] units = new Unit[sizeY, sizeX];
            for (int i = 0; i < sizeY; i++)
            {
                for (int j = 0; j < sizeX; j++)
                {
                    switch (pattern[i, j])
                    {
                        case ' ':
                            units[i, j] = new Unit(i, j, UnitType.Empty);
                            break;
                        case '@':
                            units[i, j] = new Unit(i, j, UnitType.Gold);
                            if (!isContinue)
                            {
                                allCoins++;
                            }
                            break;
                        case '|':
                            units[i, j] = new Unit(i, j, UnitType.Ladder);
                            break;
                        case '#':
                            units[i, j] = new Unit(i, j, UnitType.Floor);
                            break;
                        case 'O':
                            units[i, j] = new Unit(i, j, UnitType.Teleport);
                            break;
                        default:
                            break;
                    }
                }
            }

            return units;
        }
    }
}
