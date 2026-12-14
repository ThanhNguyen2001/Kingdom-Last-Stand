using KingdomLastStand.Gameplay.Towers;
using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [CreateAssetMenu(fileName = "TowerData", menuName = "KingdomLastStand/TowerData")]
    public class TowerData : ScriptableObject
    {
        [Header("Progression")]
        public string TowerId;
        public bool UnlockedByDefault;

        [Header("Gameplay")]
        public int BuildCost;
        public TowerTargetType TargetType;
        public List<TowerLevelData> Levels;
    }
}