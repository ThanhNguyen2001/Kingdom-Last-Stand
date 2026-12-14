using System;
using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Data
{
    [Serializable]
    public struct EnemyGroup
    {
        public EnemyDataSO enemyData;
        public int count;
        public float spawnInterval;
    }

    [Serializable]
    public struct WaveInfo
    {
        public float delayBeforeWave;
        public List<EnemyGroup> groups;
    }

    [CreateAssetMenu(menuName = "KLS/Level Data")]
    public class LevelDataSO : ScriptableObject
    {
        public int levelNumber;
        public string levelAddressableKey;
        public int startingGold;
        public List<WaveInfo> waves;
    }
}
