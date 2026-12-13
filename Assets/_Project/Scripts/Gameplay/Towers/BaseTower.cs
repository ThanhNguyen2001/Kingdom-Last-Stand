using KingdomLastStand.Gameplay.Data;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Managers;
using KingdomLastStand.Towers.Strategies;
using System.Linq;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    public abstract class BaseTower : MonoBehaviour
    {
        [SerializeField]
        protected TowerData towerData;
        private float attackTimer;
        protected Transform currentTarget;
        protected EnemyManager enemyManager;
        [SerializeField]
        protected int currentLevel;

        public Transform CurrentTarget => currentTarget;
        public TowerData TowerData => towerData;
        public float Range => CurrentLevelData.Range;
        protected float Damage => CurrentLevelData.Damage;

        protected float BuffDuration =>
    CurrentLevelData.BuffDuration;

        protected float BuffValue =>
            CurrentLevelData.BuffValue;
        protected float AttackRate => CurrentLevelData.AttackRate;

        protected TowerLevelData CurrentLevelData => towerData.Levels[currentLevel];

        private ITargetStrategy targetStrategy;

        private void Awake()
        {
            targetStrategy = CreateStrategy();
            enemyManager = FindFirstObjectByType<EnemyManager>();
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
            return targetStrategy.SelectTarget(
                enemyManager.Enemies.ToArray(),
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

        public bool CanUpgrade()
        {
            return currentLevel < towerData.Levels.Count - 1;
        }

        public int GetUpgradeCost()
        {
            if (!CanUpgrade())
            {
                return 0;
            }

            return CurrentLevelData.UpgradeCost;
        }

        public bool Upgrade()
        {
            if (!CanUpgrade())
            {
                return false;
            }

            currentLevel++;

            return true;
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