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

        private float Damage => towerData.Damage;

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

            ArrowProjectile arrow =
                Instantiate(
                    arrowPrefab,
                    transform.position,
                    Quaternion.identity);

            arrow.Initialize(
                currentTarget,
                Damage);
        }

    }
}