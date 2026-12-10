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

        public List<TowerLevelData> Levels;

        public TowerTargetType TargetType;
    }
}