using KingdomLastStand.Core;
using KingdomLastStand.Gameplay.Data;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Core.Events;
using System.Collections;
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
            Enemy enemy = Instantiate(
                data.Prefab,
                spawnPoint.position,
                Quaternion.identity);

            aliveEnemies++;

            enemy.GetComponent<EnemyMovement>()
                .Initialize(pathManager);
        }
    }
}