using UnityEngine;

namespace CRunners
{
    [System.Serializable]
    public class CRPlayerData
    {
        public string PlayerID;
        public string PlayerName;

        public int Level = 1;
        public int XP = 0;

        public CRPlayerData(string id, string playerName)
        {
            PlayerID = id;
            PlayerName = playerName;
        }

        public void AddXP(int amount)
        {
            if (amount <= 0)
                return;

            XP += amount;

            while (XP >= Level * 100)
            {
                XP -= Level * 100;
                Level++;
            }
        }
    }
}
