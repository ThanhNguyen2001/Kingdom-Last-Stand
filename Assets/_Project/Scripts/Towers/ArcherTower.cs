using UnityEngine;
using KingdomLastStand.Enemies;
using KingdomLastStand.Projectiles;

namespace KingdomLastStand.Towers
{
    public class ArcherTower : BaseTower
    {
        private Transform lastTarget;
        [SerializeField]
        private ArrowProjectile arrowPrefab;

        [SerializeField]
        private float damage = 25f;

        protected override void FindTarget()
        {
            Enemy enemy = FindNearestEnemy();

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

            ArrowProjectile arrow =
                Instantiate(
                    arrowPrefab,
                    transform.position,
                    Quaternion.identity);

            arrow.Initialize(
                currentTarget,
                damage);
        }

    }
}