using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nooooooooooo
{
    public class PlayerProfile
    {
        private string playerName;
        private int maxLevel;
        private int score;

        public string PlayerName { get { return playerName; } }
        public int MaxLevel { get { return maxLevel; } set { maxLevel = value; } }
        public int Score { get { return score; } set { score = value; } }

        public PlayerProfile(string playerName, int maxLevel, int score)
        {
            this.playerName = playerName;
            this.maxLevel = maxLevel;
            this.score = score;
        }

        public override string ToString()
        {
            return $"PlayerName: {PlayerName}, MaxLevel: {MaxLevel}, Score: {Score}";
        }
    }
}
