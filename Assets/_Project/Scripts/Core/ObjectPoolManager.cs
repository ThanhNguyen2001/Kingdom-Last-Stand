using System;
using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Core
{
    [Serializable]
    public struct PoolItem
    {
        public string poolTag;
        public GameObject prefab;
        public int initialSize;
    }

    public class ObjectPoolManager : Singleton<ObjectPoolManager>
    {
        [SerializeField] private List<PoolItem> poolItems;

        private readonly Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();
        private readonly Dictionary<string, GameObject> prefabDictionary = new Dictionary<string, GameObject>();

        protected override void Awake()
        {
            base.Awake();

            if (this != Instance)
            {
                return;
            }

            poolDictionary.Clear();
            prefabDictionary.Clear();

            if (poolItems == null)
            {
                return;
            }

            foreach (PoolItem item in poolItems)
            {
                if (item.prefab == null || string.IsNullOrEmpty(item.poolTag))
                {
                    continue;
                }

                if (!poolDictionary.TryGetValue(item.poolTag, out Queue<GameObject> pool))
                {
                    pool = new Queue<GameObject>();
                    poolDictionary.Add(item.poolTag, pool);
                    prefabDictionary.Add(item.poolTag, item.prefab);
                }

                int size = Mathf.Max(0, item.initialSize);
                for (int i = 0; i < size; i++)
                {
                    GameObject instance = Instantiate(item.prefab, transform);
                    instance.name = item.prefab.name;
                    instance.SetActive(false);
                    pool.Enqueue(instance);
                }
            }
        }

        public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
        {
            if (!poolDictionary.TryGetValue(tag, out Queue<GameObject> pool))
            {
                Debug.LogWarning("Object pool tag not found: " + tag);
                return null;
            }

            GameObject objectToSpawn;
            if (pool.Count > 0)
            {
                objectToSpawn = pool.Dequeue();
            }
            else if (prefabDictionary.TryGetValue(tag, out GameObject prefab) && prefab != null)
            {
                objectToSpawn = Instantiate(prefab, transform);
                objectToSpawn.name = prefab.name;
            }
            else
            {
                return null;
            }

            objectToSpawn.transform.SetPositionAndRotation(position, rotation);
            objectToSpawn.SetActive(true);
            return objectToSpawn;
        }

        public void ReturnToPool(string tag, GameObject obj)
        {
            if (obj == null)
            {
                return;
            }

            obj.SetActive(false);
            obj.transform.SetParent(transform);

            if (!poolDictionary.TryGetValue(tag, out Queue<GameObject> pool))
            {
                pool = new Queue<GameObject>();
                poolDictionary[tag] = pool;
            }

            pool.Enqueue(obj);
        }
    }
}
