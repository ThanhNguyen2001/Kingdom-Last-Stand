using KingdomLastStand.Gameplay.Projectiles;
using KingdomLastStand.Gameplay.Pooling;
using KingdomLastStand.Gameplay.Enemies;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    public class IceTower : BaseTower
    {
        [SerializeField]
        private IceProjectile projectilePrefab;
        private bool poolCreated;
        private void Start()
        {
            if (poolCreated)
            {
                return;
            }

            if (projectilePrefab == null)
            {
                Debug.LogError($"Ice projectile prefab is missing on {name}", this);
                return;
            }

            GameObject runtime = GameObject.Find("Runtime") ?? new GameObject("Runtime");
            Transform root = runtime.transform.Find("Projectiles");

            if (root == null)
            {
                root = new GameObject("Projectiles").transform;
                root.SetParent(runtime.transform);
            }

            PoolManager.Instance?.CreatePool(projectilePrefab, 30, root);
            poolCreated = true;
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

            IceProjectile projectile = PoolManager.Instance != null
                ? PoolManager.Instance.Get(projectilePrefab)
                : null;

            if (projectile == null)
            {
                return;
            }

            projectile.transform.position = transform.position;
            projectile.Initialize(currentTarget, Damage, BuffDuration, BuffValue);
        }
    }
}