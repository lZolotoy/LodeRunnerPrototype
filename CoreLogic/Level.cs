
using System.IO;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;

namespace CoreLogic
{
    public class Level
    {
        public GameField Field {  get; private set; }
        public Player Player { get; private set; }
        public Enemy SoloEnemy { get; private set; }

        public int CollectedCoins { get; set; } = 0;

        public int LevelNumber { get; private set; }

        public Level(int number = 0, bool isContinue = false)
        {
            LevelNumber = number;

            var gameFieldLoader = new GameFieldLoader(isContinue ? $"SavedField.txt" : $"levels/level{LevelNumber}.txt");
            var playerEnemyLoader = new PlayerEnemyLoader($"levels/player{LevelNumber}.txt");

            Field = gameFieldLoader.GetGameField(isContinue);

            string? playerInfo = null;
            string? enemyInfo = null;
            string? isSpawnedEnemy = null;

            if (isContinue)
            {
                using (var reader = new StreamReader("SavedInfo.txt"))
                {
                    LevelNumber = Convert.ToInt32(reader.ReadLine());

                    CollectedCoins = Convert.ToInt32(reader.ReadLine());
                    Field.AllCoins = Convert.ToInt32(reader.ReadLine());

                    playerInfo = reader.ReadLine();
                    enemyInfo = reader.ReadLine();

                    isSpawnedEnemy = reader.ReadLine();
                }
            } 

            Player = playerEnemyLoader.GetPlayer(isContinue, playerInfo);
            SoloEnemy = playerEnemyLoader.GetEnemy(isContinue, enemyInfo);

            if (isSpawnedEnemy == "Spawned")
            {
                SoloEnemy.IsSpawned = true;
            }
        }

        public GameState Decrease()
        {
            if (Field[Player.Y, Player.X].Type == UnitType.Gold)
            {
                Field[Player.Y, Player.X].Type = UnitType.Empty;
                CollectedCoins++;

                if (CollectedCoins >= Field.AllCoins)
                {
                    return GameState.Win;
                }
            }

            return GameState.Playing;
        }

        public GameState Enemy_Touched()
        {
            if (SoloEnemy.IsSpawned && Player.Y == SoloEnemy.Y && Player.X == SoloEnemy.X)
            {
                return GameState.Lose;
            }

            return GameState.Playing;
        }

        public void SaveLevel()
        {
            using (var fieldWriter = new StreamWriter("SavedField.txt"))
            {
                for (int y = 0; y < Field.SizeY; y++)
                {
                    string str = "";
                    for (int x = 0; x < Field.SizeX; x++)
                    {
                        char current = ConvertToSymbol(Field[y, x]);
                        str += current;
                    }
                    fieldWriter.WriteLine(str);
                }
            }

            using (var stateWriter = new StreamWriter("SavedInfo.txt"))
            {
                stateWriter.WriteLine(LevelNumber);
                stateWriter.WriteLine(CollectedCoins);
                stateWriter.WriteLine(Field.AllCoins);
                stateWriter.WriteLine("Player:" + Player.X + "," + Player.Y);
                stateWriter.WriteLine("Enemy:" + SoloEnemy.X + "," + SoloEnemy.Y);
                string isSpawnedEnemy = SoloEnemy.IsSpawned ? "Spawned" : "NotSpawned";
                stateWriter.WriteLine(isSpawnedEnemy);
            }
        }

        private char ConvertToSymbol(Unit element)
        {
            if (element.Type == UnitType.Gold)
            {
                return '@';
            }
            else if (element.Type == UnitType.Floor || element.Type == UnitType.DigFloor)
            {
                return '#';
            }
            else if (element.Type == UnitType.Ladder)
            {
                return '|';
            }
            else if (element.Type == UnitType.Teleport)
            {
                return 'O';
            }

            return ' ';
        }
    }
}
