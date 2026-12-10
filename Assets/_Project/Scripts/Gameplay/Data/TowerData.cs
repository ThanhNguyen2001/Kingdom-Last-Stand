using KingdomLastStand.Gameplay.Towers;
using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [CreateAssetMenu(
        fileName = "TowerData",
        menuName = "Kingdom Last Stand/Tower Data")]
    public class TowerData : ScriptableObject
    {
        public int BuildCost;
        public TowerTargetType TargetType;

        public List<TowerLevelData> Levels;
    }
}