using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using KingdomLastStand.Towers.Strategies;
using UnityEngine;

namespace KingdomLastStand.Towers
{
    public abstract class BaseTower : MonoBehaviour
    {
        [SerializeField]
        protected TowerData towerData;
        private float attackTimer;
        protected Transform currentTarget;

        public Transform CurrentTarget => currentTarget;
        public TowerData TowerData => towerData;
        public float Range => towerData.Range;
        protected float AttackRate => towerData.AttackRate;

        private ITargetStrategy targetStrategy;

        private void Awake()
        {
            targetStrategy = CreateStrategy();
        }

        protected virtual void Update()
        {
            FindTarget();
            HandleAttack();
        }

        protected virtual void FindTarget()
        {

        }

        protected Enemy FindTargetEnemy()
        {
            Enemy[] enemies =
                FindObjectsByType<Enemy>(
                    FindObjectsSortMode.None);

            return targetStrategy
                .SelectTarget(
                    enemies,
                    this);
        }

        private void HandleAttack()
        {
            if (currentTarget == null)
            {
                return;
            }

            attackTimer += Time.deltaTime;

            if (attackTimer >= AttackRate)
            {
                attackTimer = 0f;

                Attack();
            }
        }

        protected abstract void Attack();

        public bool IsInRange(Enemy enemy)
        {
            return Vector2.Distance(
                transform.position,
                enemy.transform.position)
                <= Range;
        }

        private ITargetStrategy CreateStrategy()
        {
            return towerData.TargetType switch
            {
                TowerTargetType.Nearest =>
                    new NearestTargetStrategy(),

                TowerTargetType.LowestHp =>
                    new LowestHpTargetStrategy(),

                TowerTargetType.HighestHp =>
                    new HighestHpTargetStrategy(),

                TowerTargetType.First =>
                    new FirstTargetStrategy(),

                _ =>
                    new NearestTargetStrategy()
            };
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                transform.position,
                Range);
        }
    }
}