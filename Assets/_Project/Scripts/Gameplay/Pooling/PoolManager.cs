using System.Collections.Generic;
using KingdomLastStand.Core;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Pooling
{
    public class PoolManager : Singleton<PoolManager>
    {
        private readonly Dictionary<
            GameObject,
            object> pools = new();

        public void CreatePool<T>(
            T prefab,
            int size,
            Transform parent)
            where T : Component
        {
            if (pools.ContainsKey(prefab.gameObject))
                return;

            pools.Add(
                prefab.gameObject,
                new Pool<T>(
                    prefab,
                    size,
                    parent));
        }

        public T Get<T>(T prefab)
            where T : Component
        {
            return ((Pool<T>)
                pools[prefab.gameObject])
                .Get();
        }

        public void Release<T>(
            T prefab,
            T instance)
            where T : Component
        {
            ((Pool<T>)
                pools[prefab.gameObject])
                .Release(instance);
        }
    }
}