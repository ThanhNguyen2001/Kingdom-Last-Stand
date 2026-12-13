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
            Enemy enemy =
                FindTargetEnemy();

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

            IceProjectile projectile =
                PoolManager.Instance.Get(
                    projectilePrefab);

            projectile.transform.position =
                transform.position;

            projectile.Initialize(
                currentTarget,
                Damage,
                BuffDuration,
                BuffValue);
        }
    }
}