
using System.Text.RegularExpressions;

namespace CoreLogic
{
    public class PlayerEnemyLoader
    {
        public PlayerEnemyLoader(string filePath)
        { 
            this.filePath = filePath;
        }

        public Player GetPlayer(bool isContinue = false, string? tempString = null)
        {
            int x = -1;
            int y = -1;

            if (!isContinue) {
                StreamReader streamReader = new StreamReader(filePath);
                tempString = streamReader.ReadLine();
            }

            Match match = Regex.Match(tempString, @"Player:\s*(\d+),\s*(\d+)\s*");

            if(match.Success && match.Groups.Count > 0)
            {
                x = Convert.ToInt32(match.Groups[1].Value);
                y = Convert.ToInt32(match.Groups[2].Value);
            }

            return new Player(y, x);
        }

        public Enemy GetEnemy(bool isContinue = false, string? tempString = null)
        {
            int x = -1;
            int y = -1;

            Match match;
            if (!isContinue)
            {
                StreamReader streamReader = new StreamReader(filePath);
                tempString = streamReader.ReadLine();
                match = Regex.Match(tempString, @"Player:\s*(\d+),\s*(\d+)\s*");
            }
            else
            {
                match = Regex.Match(tempString, @"Enemy:\s*(\d+),\s*(\d+)\s*");
            }

            if (match.Success && match.Groups.Count > 0)
            {
                x = Convert.ToInt32(match.Groups[1].Value);
                y = Convert.ToInt32(match.Groups[2].Value);
            }

            return new Enemy(y, x);
        }

        private readonly string filePath;
    }
}
