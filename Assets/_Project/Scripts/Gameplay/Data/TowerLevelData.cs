using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [System.Serializable]
    public class TowerLevelData
    {
        public float Damage;

        public float Range;

        public float AttackRate;

        public int UpgradeCost;

        [Header("Buff")]
        public float BuffDuration;

        [Range(0f, 1f)]
        public float BuffValue;
    }
}