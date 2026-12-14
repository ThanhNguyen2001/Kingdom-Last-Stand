using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "KingdomLastStand/WaveData")]
    public class WaveData : ScriptableObject
    {
        public EnemyData enemyData;

        public int enemyCount = 5;

        public float spawnInterval = 1f;
    }
}