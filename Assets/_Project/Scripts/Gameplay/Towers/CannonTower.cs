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

            Transform runtimeProjectiles =
                GameObject.Find("Runtime/Projectiles")
                    .transform;

            PoolManager.Instance.CreatePool(
                projectilePrefab,
                30,
                runtimeProjectiles);

            poolCreated = true;
        }

        protected override void FindTarget()
        {
            var enemy = FindTargetEnemy();

            currentTarget =
                enemy != null
                ? enemy.transform
                : null;
        }

        protected override void Attack()
        {
            if (currentTarget == null)
            {
                return;
            }

            CannonProjectile projectile = PoolManager.Instance.Get(projectilePrefab);

            projectile.transform.position =
                transform.position;

            projectile.Initialize(
                currentTarget,
                Damage);
        }
    }
}