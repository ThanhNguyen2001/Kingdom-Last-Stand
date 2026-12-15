using System.Collections;
using System.Collections.Generic;
using KingdomLastStand.Core;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Waves
{
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private LevelDataSO levelData;

        private LevelController levelController;
        private Coroutine activeWaveCoroutine;
        private int activeEnemyCount;
        private bool isRunning;

        public int CurrentWave { get; private set; }

        private void OnEnable()
        {
            EventBus.OnEnemyDead += HandleEnemyDead;
            EventBus.OnEnemyReachedCastle += HandleEnemyDead;
        }

        private void OnDisable()
        {
            EventBus.OnEnemyDead -= HandleEnemyDead;
            EventBus.OnEnemyReachedCastle -= HandleEnemyDead;
        }

        public void Initialize(LevelDataSO data, LevelController controller)
        {
            levelData = data;
            levelController = controller;
            CurrentWave = 0;
            activeEnemyCount = 0;
        }

        public void StartWaves()
        {
            if (isRunning || levelData == null || levelController == null)
            {
                return;
            }

            activeWaveCoroutine = StartCoroutine(RunWaves());
        }

        public void StopWaves()
        {
            if (activeWaveCoroutine != null)
            {
                StopCoroutine(activeWaveCoroutine);
                activeWaveCoroutine = null;
            }

            isRunning = false;
        }

        private IEnumerator RunWaves()
        {
            isRunning = true;

            if (levelData.waves == null)
            {
                isRunning = false;
                yield break;
            }

            for (int waveIndex = 0; waveIndex < levelData.waves.Count; waveIndex++)
            {
                WaveInfo wave = levelData.waves[waveIndex];
                CurrentWave = waveIndex + 1;
                EventBus.OnWaveChanged?.Invoke(CurrentWave);

                if (wave.delayBeforeWave > 0f)
                {
                    yield return new WaitForSeconds(wave.delayBeforeWave);
                }

                if (wave.groups != null)
                {
                    for (int groupIndex = 0; groupIndex < wave.groups.Count; groupIndex++)
                    {
                        EnemyGroup group = wave.groups[groupIndex];
                        for (int enemyIndex = 0; enemyIndex < Mathf.Max(0, group.count); enemyIndex++)
                        {
                            SpawnEnemy(group.enemyData);

                            float interval = Mathf.Max(0.01f, group.spawnInterval);
                            yield return new WaitForSeconds(interval);
                        }
                    }
                }

                while (activeEnemyCount > 0)
                {
                    yield return null;
                }

                EventBus.OnWaveComplete?.Invoke(waveIndex);
            }

            isRunning = false;
            EventBus.OnLevelWin?.Invoke();
        }

        private void SpawnEnemy(EnemyDataSO enemyData)
        {
            if (enemyData == null || levelController == null || levelController.SpawnPoint == null)
            {
                return;
            }

            GameObject enemyObject = ObjectPoolManager.Instance.SpawnFromPool(
                enemyData.poolTag,
                levelController.SpawnPoint.position,
                levelController.SpawnPoint.rotation);

            if (enemyObject == null)
            {
                return;
            }

            EnemyBase enemy = enemyObject.GetComponent<EnemyBase>();
            if (enemy == null)
            {
                ObjectPoolManager.Instance.ReturnToPool(enemyData.poolTag, enemyObject);
                return;
            }

            enemy.EnemyData = enemyData;

            EnemyFSM fsm = enemyObject.GetComponent<EnemyFSM>();
            if (fsm != null)
            {
                fsm.Initialize(new List<Transform>(levelController.Waypoints), levelController.CastlePoint);
            }

            activeEnemyCount++;
        }

        private void HandleEnemyDead(EnemyBase enemy)
        {
            if (enemy != null)
            {
                activeEnemyCount = Mathf.Max(0, activeEnemyCount - 1);
            }
        }

        public void LevelComplete()
        {
            StopWaves();
            EventBus.OnLevelWin?.Invoke();
        }
    }
}
