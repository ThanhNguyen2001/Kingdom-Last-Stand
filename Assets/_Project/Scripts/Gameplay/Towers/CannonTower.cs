using UnityEngine;
using KingdomLastStand.Gameplay.Projectiles;

namespace KingdomLastStand.Gameplay.Towers
{
    public class CannonTower : BaseTower
    {
        [SerializeField]
        private CannonProjectile projectilePrefab;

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

            CannonProjectile projectile =
                Instantiate(
                    projectilePrefab,
                    transform.position,
                    Quaternion.identity);

            projectile.Initialize(
                currentTarget,
                Damage);
        }
    }
}