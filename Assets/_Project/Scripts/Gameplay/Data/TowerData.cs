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

        private void OnValidate()
        {
            BuildCost = Mathf.Max(0, BuildCost);

            if (Levels == null)
            {
                return;
            }

            foreach (TowerLevelData level in Levels)
            {
                if (level == null)
                {
                    continue;
                }

                level.Damage = Mathf.Max(0f, level.Damage);
                level.Range = Mathf.Max(0f, level.Range);
                level.AttackRate = Mathf.Max(0.01f, level.AttackRate);
                level.UpgradeCost = Mathf.Max(0, level.UpgradeCost);
                level.BuffDuration = Mathf.Max(0f, level.BuffDuration);
                level.BuffValue = Mathf.Clamp01(level.BuffValue);
            }
        }
    }
}