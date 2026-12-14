using System.Collections.Generic;
using KingdomLastStand.Core;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Pooling
{
    public class PoolManager : Singleton<PoolManager>
    {
        private readonly Dictionary<GameObject, object> pools = new();
        private readonly Dictionary<Component, object> instancePools = new();

        public void CreatePool<T>(T prefab, int size, Transform parent) where T : Component
        {
            if (prefab == null)
            {
                Debug.LogError("Cannot create a pool from a null prefab.");
                return;
            }

            if (pools.ContainsKey(prefab.gameObject))
            {
                return;
            }

            pools.Add(prefab.gameObject, new Pool<T>(prefab, size, parent));
        }

        public T Get<T>(T prefab) where T : Component
        {
            if (prefab == null)
            {
                Debug.LogError("Cannot get a poolable object from a null prefab.");
                return null;
            }

            if (!pools.TryGetValue(prefab.gameObject, out object pool))
            {
                Debug.LogError($"Pool not found for prefab {prefab.name}");
                return null;
            }

            if (pool is Pool<T> typedPool)
            {
                return typedPool.Get();
            }

            Debug.LogError($"Pool type mismatch for prefab {prefab.name}");
            return null;
        }

        public void Release<T>(T prefab, T instance) where T : Component
        {
            if (prefab == null || instance == null)
            {
                return;
            }

            if (!pools.TryGetValue(prefab.gameObject, out object pool))
            {
                Debug.LogError($"Pool not found for prefab {prefab.name}");
                return;
            }

            if (pool is Pool<T> typedPool)
            {
                typedPool.Release(instance);
            }
        }

        public void RegisterInstance<T>(T instance, Pool<T> pool) where T : Component
        {
            if (instance == null)
            {
                return;
            }

            instancePools[instance] = pool;
        }

        public void Release<T>(T instance) where T : Component
        {
            if (instance == null)
            {
                return;
            }

            if (!instancePools.TryGetValue(instance, out object pool))
            {
                Debug.LogError($"Pool not found for {instance.name}");
                return;
            }

            if (pool is Pool<T> typedPool)
            {
                typedPool.Release(instance);
            }
        }
    }
}