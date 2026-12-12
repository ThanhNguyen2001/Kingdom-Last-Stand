using KingdomLastStand.Gameplay.Enemies;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [CreateAssetMenu(
        fileName = "EnemyData",
        menuName = "Kingdom Last Stand/Enemy Data")]
    public class EnemyData : ScriptableObject
    {

        [Header("Prefab")]
        public Enemy Prefab;

        [Header("Stats")]
        public float MaxHealth = 100f;
        public float MoveSpeed = 2f;

        [Header("Reward")]
        public int GoldReward = 10;

        [Header("Pooling")]
        public int PoolSize = 30;
    }
}