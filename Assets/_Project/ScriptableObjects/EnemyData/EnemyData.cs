using UnityEngine;

namespace KingdomLastStand.Data
{
    [CreateAssetMenu(
        fileName = "EnemyData",
        menuName = "Kingdom Last Stand/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Stats")]
        public float MaxHealth = 100f;
        public float MoveSpeed = 2f;

        [Header("Reward")]
        public int GoldReward = 10;
    }
}