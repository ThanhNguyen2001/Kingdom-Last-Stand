#if UNITY_ADDRESSABLES
using System;
using KingdomLastStand.Gameplay.Data;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Waves;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace KingdomLastStand.Gameplay.Pooling
{
    public class AddressableEnemySpawner : MonoBehaviour
    {
        [SerializeField] private AssetReference enemyAddress;
        [SerializeField] private EnemyData enemyData;
        [SerializeField] private PathManager pathManager;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private bool spawnOnStart = true;

        private AsyncOperationHandle<GameObject> loadHandle;
        private bool hasLoadHandle;

        private void Start()
        {
            if (spawnOnStart)
            {
                SpawnAddressableEnemy();
            }
        }

        private void OnDestroy()
        {
            if (hasLoadHandle && loadHandle.IsValid())
            {
                Addressables.Release(loadHandle);
                hasLoadHandle = false;
            }
        }

        public void SpawnAddressableEnemy()
        {
            if (enemyAddress == null || !enemyAddress.RuntimeKeyIsValid())
            {
                Debug.LogError("AddressableEnemySpawner has no valid enemy address.", this);
                return;
            }

            loadHandle = enemyAddress.LoadAssetAsync<GameObject>();
            hasLoadHandle = true;
            loadHandle.Completed += HandleEnemyLoaded;
        }

        private void HandleEnemyLoaded(AsyncOperationHandle<GameObject> handle)
        {
            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                Debug.LogError("Addressable enemy failed to load.", this);
                return;
            }

            Enemy prefab = handle.Result.GetComponent<Enemy>();

            if (prefab == null)
            {
                Debug.LogError("Addressable asset does not contain an Enemy component.", this);
                return;
            }

            if (PoolManager.Instance == null)
            {
                GameObject poolObject = new GameObject("PoolManager");
                poolObject.AddComponent<PoolManager>();
            }

            Transform root = GetOrCreateRuntimeRoot();
            PoolManager.Instance.CreatePool(prefab, enemyData != null ? Mathf.Max(1, enemyData.PoolSize) : 10, root);

            Enemy enemy = PoolManager.Instance.Get(prefab);

            if (enemy == null)
            {
                return;
            }

            if (enemyData != null)
            {
                enemy.Configure(enemyData);
            }

            enemy.transform.position = spawnPoint != null ? spawnPoint.position : transform.position;

            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

            if (movement != null && pathManager != null)
            {
                movement.Initialize(pathManager);
            }
        }

        private Transform GetOrCreateRuntimeRoot()
        {
            GameObject runtime = GameObject.Find("Runtime") ?? new GameObject("Runtime");
            Transform root = runtime.transform.Find("Addressables");

            if (root == null)
            {
                root = new GameObject("Addressables").transform;
                root.SetParent(runtime.transform);
            }

            return root;
        }
    }
}
#endif
