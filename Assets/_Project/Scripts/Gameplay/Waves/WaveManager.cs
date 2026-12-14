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
        [SerializeField] 
        private WaveData[] waves;
        [SerializeField] 
        private PathManager pathManager;
        [SerializeField] 
        private Transform spawnPoint;
        [SerializeField] 
        private int aliveEnemies;
        [SerializeField] 
        private int currentWaveIndex;
        public int CurrentWave => currentWaveIndex + 1;
        public int TotalWaves => waves.Length;

        [SerializeField]
        private bool startOnAwake;

        private bool levelStarted;

        private void OnEnable()
        {
            GameEvents.OnEnemyRemoved += HandleEnemyRemoved;
            GameEvents.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnEnemyRemoved -= HandleEnemyRemoved;
            GameEvents.OnGameOver -= HandleGameOver;
        }

        private void Start()
        {
            if (startOnAwake)
            {
                StartLevel();
            }
        }

        public void StartLevel()
        {
            if (levelStarted)
            {
                return;
            }

            if (!CreateEnemyPools())
            {
                Debug.LogError("WaveManager could not create enemy pools.", this);
                return;
            }

            if (waves == null || waves.Length == 0)
            {
                Debug.LogError("WaveManager has no waves configured.", this);
                return;
            }

            levelStarted = true;
            GameEvents.OnWaveStart?.Invoke();
            StartCoroutine(RunLevel());
        }

        private IEnumerator RunWave(WaveData wave)
        {
            if (wave == null)
            {
                yield break;
            }

            for (int i = 0; i < Mathf.Max(0, wave.enemyCount); i++)
            {
                if (SpawnEnemy(wave.enemyData))
                {
                    yield return new WaitForSeconds(Mathf.Max(0f, wave.spawnInterval));
                }
            }
        }

        private IEnumerator RunLevel()
        {
            for (currentWaveIndex = 0; currentWaveIndex < waves.Length; currentWaveIndex++)
            {
                if (waves[currentWaveIndex] == null)
                {
                    Debug.LogError($"Wave {currentWaveIndex + 1} is null.", this);
                    continue;
                }

                yield return StartCoroutine(RunWave(waves[currentWaveIndex]));
                yield return new WaitUntil(() => aliveEnemies == 0);

                Debug.Log($"Wave {currentWaveIndex + 1} Complete");
                GameEvents.OnWaveComplete?.Invoke();
            }

            Debug.Log("Level Complete");
            GameEvents.OnLevelWin?.Invoke();
        }

        private void HandleEnemyRemoved()
        {
            aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        }

        private void HandleGameOver()
        {
            StopAllCoroutines();
        }

        private bool SpawnEnemy(EnemyData data)
        {
            if (data == null || data.Prefab == null)
            {
                Debug.LogError("Cannot spawn enemy: EnemyData or prefab is missing.", this);
                return false;
            }

            if (PoolManager.Instance == null)
            {
                Debug.LogError("PoolManager instance is missing.", this);
                return false;
            }

            Enemy enemy = PoolManager.Instance.Get(data.Prefab);

            if (enemy == null)
            {
                return false;
            }

            enemy.Configure(data);
            enemy.transform.position = spawnPoint != null ? spawnPoint.position : transform.position;

            if (pathManager == null)
            {
                Debug.LogError("WaveManager PathManager is missing.", this);
                PoolManager.Instance.Release(enemy);
                return false;
            }

            aliveEnemies++;
            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

            if (movement != null)
            {
                movement.Initialize(pathManager);
            }

            return true;
        }

        private bool CreateEnemyPools()
        {
            if (waves == null)
            {
                Debug.LogError("WaveManager waves array is null.", this);
                return false;
            }

            if (waves.Length == 0)
            {
                Debug.LogError("WaveManager waves array is empty.", this);
                return false;
            }

            HashSet<EnemyData> uniqueEnemies = new();

            foreach (WaveData wave in waves)
            {
                if (wave == null)
                {
                    Debug.LogWarning("WaveManager contains a null WaveData reference.", this);
                    continue;
                }

                if (wave.enemyData == null)
                {
                    Debug.LogError($"Wave {wave.name} has no EnemyData reference.", this);
                    continue;
                }

                uniqueEnemies.Add(wave.enemyData);
            }

            if (uniqueEnemies.Count == 0)
            {
                Debug.LogError("WaveManager has no valid EnemyData references.", this);
                return false;
            }

            GameObject runtimeRootObject = GameObject.Find("Runtime/Enemies");

            if (runtimeRootObject == null)
            {
                GameObject runtime = GameObject.Find("Runtime");

                if (runtime == null)
                {
                    runtime = new GameObject("Runtime");
                }

                runtimeRootObject = new GameObject("Enemies");
                runtimeRootObject.transform.SetParent(runtime.transform);
            }

            if (PoolManager.Instance == null)
            {
                Debug.LogWarning("PoolManager instance is missing. WaveManager is creating one at runtime.", this);

                GameObject runtime = GameObject.Find("Runtime");

                if (runtime == null)
                {
                    runtime = new GameObject("Runtime");
                }

                GameObject poolManagerObject = new GameObject("PoolManager");
                poolManagerObject.transform.SetParent(runtime.transform);
                poolManagerObject.AddComponent<PoolManager>();
            }

            if (PoolManager.Instance == null)
            {
                Debug.LogError("PoolManager instance could not be initialized.", this);
                return false;
            }

            int poolsCreated = 0;

            foreach (EnemyData enemy in uniqueEnemies)
            {
                if (enemy.Prefab == null)
                {
                    Debug.LogError($"EnemyData '{enemy.name}' has no prefab reference.", this);
                    continue;
                }

                PoolManager.Instance.CreatePool(enemy.Prefab, Mathf.Max(1, enemy.PoolSize), runtimeRootObject.transform);
                poolsCreated++;
            }

            if (poolsCreated == 0)
            {
                Debug.LogError("WaveManager could not create any enemy pools because every EnemyData prefab is missing.", this);
                return false;
            }

            return true;
        }
    }
}