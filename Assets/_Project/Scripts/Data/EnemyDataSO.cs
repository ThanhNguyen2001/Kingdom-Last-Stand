using UnityEngine;

namespace KingdomLastStand.Data
{
    [CreateAssetMenu(menuName = "KLS/Enemy Data")]
    public class EnemyDataSO : ScriptableObject
    {
        public string enemyID;
        public string poolTag;
        public float maxHP;
        public float moveSpeed;
        public float armor;
        public int goldReward;
        public int castleDamage;
        public bool isFlying;
    }
}
