using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Pooling
{
    public class Pool<T> where T : Component
    {
        private readonly Queue<T> objects = new();
        private readonly HashSet<T> activeObjects = new();
        private readonly T prefab;
        private readonly Transform parent;

        public Pool(T prefab, int size, Transform parent)
        {
            this.prefab = prefab;
            this.parent = parent;

            for (int i = 0; i < Mathf.Max(0, size); i++)
            {
                Create();
            }
        }

        private T Create()
        {
            T instance = Object.Instantiate(prefab, parent);
            PoolManager.Instance.RegisterInstance(instance, this);
            instance.gameObject.SetActive(false);
            objects.Enqueue(instance);
            return instance;
        }

        public T Get()
        {
            if (objects.Count == 0)
            {
                Create();
            }

            T instance = objects.Dequeue();

            if (activeObjects.Contains(instance))
            {
                Debug.LogWarning($"Attempted to spawn an already active pooled object: {instance.name}");
                return Get();
            }

            activeObjects.Add(instance);
            instance.gameObject.SetActive(true);

            if (instance is IPoolable poolable)
            {
                poolable.OnSpawn();
            }

            return instance;
        }

        public void Release(T instance)
        {
            if (!activeObjects.Contains(instance))
            {
                Debug.LogWarning($"Attempted to release an inactive pooled object: {instance.name}");
                return;
            }

            activeObjects.Remove(instance);

            if (instance is IPoolable poolable)
            {
                poolable.OnDespawn();
            }

            instance.gameObject.SetActive(false);

            if (!objects.Contains(instance))
            {
                objects.Enqueue(instance);
            }
        }
    }
}