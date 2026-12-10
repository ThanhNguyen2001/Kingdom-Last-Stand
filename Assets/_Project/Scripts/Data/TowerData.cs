using KingdomLastStand.Towers;
using UnityEngine;

namespace KingdomLastStand.Data
{
    [CreateAssetMenu(
        fileName = "TowerData",
        menuName = "Kingdom Last Stand/Tower Data")]
    public class TowerData : ScriptableObject
    {
        [Header("Stats")]
        public float Damage = 25f;

        public float Range = 3f;

        public float AttackRate = 1f;

        [Header("Economy")]
        public int BuildCost = 50;

        public TowerTargetType TargetType;
    }
}