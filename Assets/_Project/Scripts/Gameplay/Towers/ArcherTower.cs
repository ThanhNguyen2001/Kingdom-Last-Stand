using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Pooling;
using KingdomLastStand.Gameplay.Projectiles;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    public class ArcherTower : BaseTower
    {
        private Transform lastTarget;
        private bool poolCreated;
        [SerializeField]
        private ArrowProjectile arrowPrefab;

        private void Start()
        {
            if (poolCreated)
            {
                return;
            }

            if (arrowPrefab == null)
            {
                Debug.LogError($"Arrow prefab is missing on {name}", this);
                return;
            }

            Transform runtimeProjectiles = FindOrCreateProjectileRoot();

            if (runtimeProjectiles == null)
            {
                return;
            }

            PoolManager.Instance?.CreatePool(arrowPrefab, 50, runtimeProjectiles);
            poolCreated = true;
        }

        private Transform FindOrCreateProjectileRoot()
        {
            GameObject runtime = GameObject.Find("Runtime");

            if (runtime == null)
            {
                runtime = new GameObject("Runtime");
            }

            Transform root = runtime.transform.Find("Projectiles");

            if (root == null)
            {
                root = new GameObject("Projectiles").transform;
                root.SetParent(runtime.transform);
            }

            return root;
        }

        protected override void FindTarget()
        {
            Enemy enemy = FindTargetEnemy();
            currentTarget = enemy != null ? enemy.transform : null;
        }

        protected override void Attack()
        {
            if (currentTarget == null)
            {
                return;
            }

            ArrowProjectile arrow = PoolManager.Instance != null
                ? PoolManager.Instance.Get(arrowPrefab)
                : null;

            if (arrow == null)
            {
                return;
            }

            arrow.transform.position = transform.position;
            arrow.Initialize(currentTarget, Damage);
        }

    }
}