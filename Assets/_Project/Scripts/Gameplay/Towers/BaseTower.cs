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
        [SerializeField] protected TowerData towerData;
        [SerializeField] protected int currentLevel;
        private float attackTimer;
        protected Transform currentTarget;
        protected EnemyManager enemyManager;
        private ITargetStrategy targetStrategy;

        public Transform CurrentTarget => currentTarget;
        public TowerData TowerData => towerData;
        public int CurrentLevel => Mathf.Clamp(currentLevel, 0, MaxLevelIndex);
        public float Range => CurrentLevelData != null ? CurrentLevelData.Range : 0f;
        protected float Damage => CurrentLevelData != null ? CurrentLevelData.Damage : 0f;
        protected float BuffDuration => CurrentLevelData != null ? CurrentLevelData.BuffDuration : 0f;
        protected float BuffValue => CurrentLevelData != null ? CurrentLevelData.BuffValue : 0f;
        protected float AttackRate => CurrentLevelData != null ? Mathf.Max(0.01f, CurrentLevelData.AttackRate) : 0.01f;
        protected TowerLevelData CurrentLevelData
        {
            get
            {
                if (towerData == null || towerData.Levels == null || towerData.Levels.Count == 0)
                {
                    return null;
                }

                currentLevel = Mathf.Clamp(currentLevel, 0, towerData.Levels.Count - 1);
                return towerData.Levels[currentLevel];
            }
        }

        private int MaxLevelIndex
        {
            get
            {
                if (towerData == null || towerData.Levels == null)
                {
                    return 0;
                }

                return Mathf.Max(0, towerData.Levels.Count - 1);
            }
        }

        private void Awake()
        {
            if (towerData == null || towerData.Levels == null || towerData.Levels.Count == 0)
            {
                Debug.LogError($"TowerData or levels are missing on {name}", this);
                enabled = false;
                return;
            }

            currentLevel = Mathf.Clamp(currentLevel, 0, towerData.Levels.Count - 1);
            targetStrategy = CreateStrategy();
            enemyManager = FindFirstObjectByType<EnemyManager>();
        }

        protected virtual void Update()
        {
            if (enemyManager == null)
            {
                enemyManager = EnemyManager.Instance;
            }

            if (enemyManager == null || CurrentLevelData == null)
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
            if (targetStrategy == null || enemyManager == null)
            {
                return null;
            }

            return targetStrategy.SelectTarget(enemyManager.Enemies
                .Where(enemy => enemy != null && enemy.Health != null && enemy.gameObject.activeInHierarchy)
                .ToArray(), this);
        }

        private void HandleAttack()
        {
            if (currentTarget == null)
            {
                attackTimer = 0f;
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
            return enemy != null && Vector2.Distance(transform.position, enemy.transform.position) <= Range;
        }

        private ITargetStrategy CreateStrategy()
        {
            if (towerData == null)
            {
                return new NearestTargetStrategy();
            }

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

            return Mathf.Max(0, towerData.Levels[currentLevel + 1].UpgradeCost);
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