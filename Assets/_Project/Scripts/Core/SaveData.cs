using System;
using System.Collections.Generic;

namespace KingdomLastStand.Core
{
    [Serializable]
    public class SaveData
    {
        public int unlockedLevel = 1;
        public int totalGems = 0;
        public List<string> unlockedTowerIDs = new List<string> { "Tower_Archer", "Tower_Cannon" };

        public SaveData()
        {
        }

        public SaveData(int unlockedLevel, int totalGems, List<string> unlockedTowerIDs)
        {
            this.unlockedLevel = unlockedLevel;
            this.totalGems = totalGems;
            this.unlockedTowerIDs = unlockedTowerIDs ?? new List<string>();
        }
    }
}
