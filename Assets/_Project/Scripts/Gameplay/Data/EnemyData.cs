using KingdomLastStand.Gameplay.Enemies;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "KingdomLastStand/EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [Header("Prefab")]
        public Enemy Prefab;

        [Header("Identity")]
        public EnemyType EnemyType = EnemyType.Goblin;
        public bool IsFlying;
        public bool IsBoss;

        [Header("Stats")]
        public float MaxHealth = 100f;
        public float MoveSpeed = 2f;
        public float CastleDamage = 1f;

        [Header("Boss or Special Attack")]
        public float CastleAttackInterval = 1f;

        [Header("Reward")]
        public int GoldReward = 10;

        [Header("Pooling")]
        public int PoolSize = 30;

        private void OnValidate()
        {
            MaxHealth = Mathf.Max(1f, MaxHealth);
            MoveSpeed = Mathf.Max(0f, MoveSpeed);
            CastleDamage = Mathf.Max(0f, CastleDamage);
            CastleAttackInterval = Mathf.Max(0.05f, CastleAttackInterval);
            GoldReward = Mathf.Max(0, GoldReward);
            PoolSize = Mathf.Max(1, PoolSize);
        }
    }
}