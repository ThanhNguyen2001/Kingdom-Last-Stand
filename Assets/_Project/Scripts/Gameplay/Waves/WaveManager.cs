using KingdomLastStand.Core;
using KingdomLastStand.Core.Events;
using KingdomLastStand.Gameplay.Data;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Pooling;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Waves
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private WaveData[] waves;

        [SerializeField] private PathManager pathManager;

        [SerializeField] private Transform spawnPoint;

        [SerializeField] private int aliveEnemies;

        [SerializeField] private int currentWaveIndex;

        public int CurrentWave => currentWaveIndex + 1;
        public int TotalWaves => waves.Length;

        private void OnEnable()
        {
            GameEvents.OnEnemyRemoved += HandleEnemyRemoved;
        }

        private void OnDisable()
        {
            GameEvents.OnEnemyRemoved -= HandleEnemyRemoved;
        }

        private void Start()
        {
            CreateEnemyPools();

            StartCoroutine(RunLevel());
        }

        private IEnumerator RunWave(WaveData wave)
        {
            for (int i = 0; i < wave.enemyCount; i++)
            {
                SpawnEnemy(wave.enemyData);

                yield return new WaitForSeconds(
                    wave.spawnInterval);
            }
        }

        private IEnumerator RunLevel()
        {
            for (currentWaveIndex = 0;
                 currentWaveIndex < waves.Length;
                 currentWaveIndex++)
            {
                yield return StartCoroutine(
                    RunWave(waves[currentWaveIndex]));

                yield return new WaitUntil(
                    () => aliveEnemies == 0);

                Debug.Log(
                    $"Wave {currentWaveIndex + 1} Complete");
            }

            Debug.Log("Level Complete");

            GameEvents.OnLevelWin?.Invoke();    
        }

        private void HandleEnemyRemoved()
        {
            aliveEnemies--;
        }

        private void SpawnEnemy(EnemyData data)
        {
            Enemy enemy =  PoolManager.Instance.Get(data.Prefab);

            enemy.transform.position = spawnPoint.position;

            aliveEnemies++;

            enemy.GetComponent<EnemyMovement>()
                .Initialize(pathManager);
        }

        private void CreateEnemyPools()
        {
            HashSet<EnemyData> uniqueEnemies = new();

            foreach (WaveData wave in waves)
            {
                uniqueEnemies.Add(
                    wave.enemyData);
            }

            Transform runtimeRoot =
                GameObject
                    .Find("Runtime/Enemies")
                    .transform;

            foreach (EnemyData enemy in uniqueEnemies)
            {
                PoolManager.Instance.CreatePool(
                    enemy.Prefab,
                    enemy.PoolSize,
                    runtimeRoot);
            }
        }
    }
}