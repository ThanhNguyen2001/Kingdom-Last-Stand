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
        [SerializeField]
        protected int currentLevel;
        private float attackTimer;
        protected Transform currentTarget;
        protected EnemyManager enemyManager;
        private ITargetStrategy targetStrategy;
        public Transform CurrentTarget => currentTarget;
        public TowerData TowerData => towerData;
        public float Range => CurrentLevelData.Range;
        protected float Damage => CurrentLevelData.Damage;
        protected float BuffDuration => CurrentLevelData.BuffDuration;
        protected float BuffValue => CurrentLevelData.BuffValue;
        protected float AttackRate => CurrentLevelData.AttackRate;
        protected TowerLevelData CurrentLevelData => towerData.Levels[currentLevel];

        private void Awake()
        {
            if (towerData == null || towerData.Levels == null || towerData.Levels.Count == 0)
            {
                Debug.LogError($"TowerData or levels are missing on {name}", this);
                enabled = false;
                return;
            }

            targetStrategy = CreateStrategy();
            enemyManager = FindFirstObjectByType<EnemyManager>();
        }

        protected virtual void Update()
        {
            if (enemyManager == null)
            {
                enemyManager = EnemyManager.Instance;
            }

            if (enemyManager == null)
            {
                return;
            }

            if (towerData == null || towerData.Levels == null || towerData.Levels.Count == 0)
            {
                return;
            }

            FindTarget();
            HandleAttack();
        }

        protected virtual void FindTarget()
        {

        }


        protected Enemy FindTargetEnemy()
        {
            return targetStrategy.SelectTarget(enemyManager.Enemies.ToArray(), this);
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
            return Vector2.Distance(transform.position, enemy.transform.position) <= Range;
        }

        private ITargetStrategy CreateStrategy()
        {
            return towerData.TargetType switch
            {
                TowerTargetType.Nearest => new NearestTargetStrategy(),
                TowerTargetType.LowestHp => new LowestHpTargetStrategy(),
                TowerTargetType.HighestHp => new HighestHpTargetStrategy(),
                TowerTargetType.First => new FirstTargetStrategy(),
                _ => new NearestTargetStrategy()
            };
        }

        public bool CanUpgrade()
        {
            return towerData != null
                && towerData.Levels != null
                && towerData.Levels.Count > 0
                && currentLevel >= 0
                && currentLevel < towerData.Levels.Count - 1;
        }

        public int GetUpgradeCost()
        {
            if (!CanUpgrade())
            {
                return 0;
            }

            return towerData.Levels[currentLevel + 1].UpgradeCost;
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
            Gizmos.DrawWireSphere(transform.position, Range);
        }
    }
}