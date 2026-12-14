using UnityEngine;

namespace KingdomLastStand.Gameplay.Data
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "KingdomLastStand/WaveData")]
    public class WaveData : ScriptableObject
    {
        public EnemyData enemyData;

        public int enemyCount = 5;

        public float spawnInterval = 1f;

        private void OnValidate()
        {
            enemyCount = Mathf.Max(0, enemyCount);
            spawnInterval = Mathf.Max(0f, spawnInterval);
        }
    }
}