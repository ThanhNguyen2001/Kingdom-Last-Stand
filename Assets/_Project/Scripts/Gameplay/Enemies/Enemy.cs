using KingdomLastStand.Core;
using KingdomLastStand.Core.Events;
using KingdomLastStand.Gameplay.Castles;
using KingdomLastStand.Gameplay.Data;
using KingdomLastStand.Gameplay.Managers;
using KingdomLastStand.Gameplay.Pooling;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Enemies
{
    public class Enemy : MonoBehaviour, IPoolable
    {
        [SerializeField] private EnemyData enemyData;
        [SerializeField] private Health health;
        [SerializeField] private float castleDamage = 1f;
        private EnemyMovement movement;
        private EnemyManager enemyManager;
        private bool initialized;

        public EnemyData Data => enemyData;
        public int CurrentWaypointIndex => movement.CurrentWaypointIndex;
        public Health Health => health;

        private void Awake()
        {
            if (health == null)
            {
                health = GetComponent<Health>();
            }

            health.OnDeath += HandleDeath;

            movement = GetComponent<EnemyMovement>();

            movement.ReachedDestination += HandleReachCastle;

            enemyManager = FindFirstObjectByType<EnemyManager>();
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.OnDeath -= HandleDeath;
            }

            if (movement != null)
            {
                movement.ReachedDestination -= HandleReachCastle;
            }
        }

        private void Start()
        {
            health.SetMaxHealth(enemyData.MaxHealth);
        }

        private void HandleDeath()
        {
            EconomyManager economy = FindFirstObjectByType<EconomyManager>();

            if (economy != null)
            {
                economy.AddGold(
                    enemyData.GoldReward);
            }

            RemoveEnemy();
        }

        private void HandleReachCastle()
        {
            Castle castle = FindFirstObjectByType<Castle>();

            if (castle != null)
            {
                castle.TakeDamage(castleDamage);
            }

            RemoveEnemy();
        }

        private void RemoveEnemy()
        {
            GameEvents.OnEnemyRemoved?.Invoke();

            enemyManager?.Unregister(this);

            PoolManager.Instance.Release(enemyData.Prefab, this);
        }

        public void OnSpawn()
        {
            enemyManager ??= EnemyManager.Instance;

            enemyManager.Register(this);

            health.ResetHealth();

            movement.ResetMovement();
        }

        public void OnDespawn()
        {
            enemyManager?.Unregister(this);
        }
    }
}