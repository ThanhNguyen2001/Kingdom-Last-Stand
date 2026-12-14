using System;
using System.Collections.Generic;

namespace KingdomLastStand.Core.SaveSystem
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int highestUnlockedLevelIndex;
        public List<string> unlockedTowerIds = new();

        public SaveData()
        {
        }

        public SaveData Clone()
        {
            return new SaveData
            {
                version = version,
                highestUnlockedLevelIndex = highestUnlockedLevelIndex,
                unlockedTowerIds = unlockedTowerIds != null
                    ? new List<string>(unlockedTowerIds)
                    : new List<string>()
            };
        }
    }
}
