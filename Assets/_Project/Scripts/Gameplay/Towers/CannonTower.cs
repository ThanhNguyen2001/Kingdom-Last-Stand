using KingdomLastStand.Gameplay.Pooling;
using KingdomLastStand.Gameplay.Projectiles;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    public class CannonTower : BaseTower
    {
        [SerializeField]
        private CannonProjectile projectilePrefab;
        private bool poolCreated;

        private void Start()
        {
            if (poolCreated)
            {
                return;
            }

            if (projectilePrefab == null)
            {
                Debug.LogError($"Cannon projectile prefab is missing on {name}", this);
                return;
            }

            Transform runtimeProjectiles = FindOrCreateProjectileRoot();

            if (runtimeProjectiles != null)
            {
                PoolManager.Instance?.CreatePool(projectilePrefab, 30, runtimeProjectiles);
                poolCreated = true;
            }
        }

        private Transform FindOrCreateProjectileRoot()
        {
            GameObject runtime = GameObject.Find("Runtime") ?? new GameObject("Runtime");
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
            var enemy = FindTargetEnemy();
            currentTarget = enemy != null ? enemy.transform : null;
        }

        protected override void Attack()
        {
            if (currentTarget == null)
            {
                return;
            }

            CannonProjectile projectile = PoolManager.Instance != null
                ? PoolManager.Instance.Get(projectilePrefab)
                : null;

            if (projectile == null)
            {
                return;
            }

            projectile.transform.position = transform.position;
            projectile.Initialize(currentTarget, Damage);
        }
    }
}