using System;
using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [Serializable]
    public class LevelDefinition
    {
        public string LevelId;
        public string SceneName;
        public string DisplayName;
    }

    [CreateAssetMenu(fileName = "LevelCatalog", menuName = "KingdomLastStand/LevelCatalog")]
    public class LevelCatalog : ScriptableObject
    {
        [SerializeField]
        private List<LevelDefinition> levels = new();

        public IReadOnlyList<LevelDefinition> Levels => levels;

        public int GetLevelIndex(string levelId)
        {
            if (levels == null || string.IsNullOrWhiteSpace(levelId))
            {
                return -1;
            }

            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i] != null && levels[i].LevelId == levelId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
