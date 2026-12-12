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
            if (!poolCreated)
            {
                Transform runtimeProjectiles =
                    GameObject.Find("Runtime/Projectiles")
                        .transform;

                PoolManager.Instance.CreatePool(
                    arrowPrefab,
                    50,
                    runtimeProjectiles);

                poolCreated = true;
            }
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

            ArrowProjectile arrow = PoolManager.Instance.Get(arrowPrefab);
            arrow.transform.position = transform.position;

            arrow.Initialize(
                currentTarget,
                Damage);
        }

    }
}