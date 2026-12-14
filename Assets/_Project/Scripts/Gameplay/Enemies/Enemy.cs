using KingdomLastStand.Core;
using KingdomLastStand.Core.Events;
using KingdomLastStand.Gameplay.Buffs;
using KingdomLastStand.Gameplay.Castles;
using KingdomLastStand.Gameplay.Data;
using KingdomLastStand.Gameplay.FSM;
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
        private BuffController buffController;
        private EnemyStateMachine stateMachine;
        private bool isDead;
        private bool isReleased;

        public EnemyData Data => enemyData;
        public int CurrentWaypointIndex => movement != null ? movement.CurrentWaypointIndex : 0;
        public Health Health => health;
        public BuffController BuffController => buffController;
        public EnemyMovement Movement => movement;

        private void Awake()
        {
            if (health == null)
            {
                health = GetComponent<Health>();
            }

            movement = GetComponent<EnemyMovement>();
            buffController = GetComponent<BuffController>();
            enemyManager = EnemyManager.Instance;

            if (health != null)
            {
                health.OnDeath += HandleDeath;
            }

            if (movement != null)
            {
                movement.ReachedDestination += HandleReachCastle;
            }

            stateMachine = new EnemyStateMachine();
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
            InitializeFromData();
        }

        private void Update()
        {
            stateMachine?.Update();
        }

        private void InitializeFromData()
        {
            if (enemyData == null)
            {
                Debug.LogError($"EnemyData is missing on {name}", this);
                return;
            }

            if (health != null)
            {
                health.SetMaxHealth(enemyData.MaxHealth);
            }

            if (movement != null)
            {
                movement.SetMoveSpeed(enemyData.MoveSpeed);
            }
        }

        public void Configure(EnemyData data)
        {
            if (data == null)
            {
                Debug.LogError($"Cannot configure {name} with null EnemyData.", this);
                return;
            }

            enemyData = data;
            InitializeFromData();

            if (health != null)
            {
                health.ResetHealth();
            }

            if (movement != null)
            {
                movement.ResetMovement();
                movement.SetMoveSpeed(enemyData.MoveSpeed);
            }
        }

        private void HandleDeath()
        {
            if (isDead || enemyData == null)
            {
                return;
            }

            isDead = true;

            EconomyManager economy = FindFirstObjectByType<EconomyManager>();

            if (economy != null)
            {
                economy.AddGold(enemyData.GoldReward);
            }

            stateMachine?.ChangeState(new DieState(RemoveEnemy));
        }

        private void HandleReachCastle()
        {
            if (isReleased || isDead)
            {
                return;
            }

            Castle castle = FindFirstObjectByType<Castle>();

            if (castle == null)
            {
                RemoveEnemy();
                return;
            }

            float damage = enemyData != null ? enemyData.CastleDamage : castleDamage;
            float interval = enemyData != null ? enemyData.CastleAttackInterval : 1f;

            stateMachine?.ChangeState(new AttackState(
                castle,
                damage,
                interval,
                false,
                RemoveEnemy));
        }

        private void RemoveEnemy()
        {
            if (isReleased)
            {
                return;
            }

            isReleased = true;
            GameEvents.OnEnemyRemoved?.Invoke();
            PoolManager.Instance?.Release(this);
        }

        public void OnSpawn()
        {
            enemyManager ??= EnemyManager.Instance;
            enemyManager?.Register(this);

            isDead = false;
            isReleased = false;

            InitializeFromData();

            if (health != null)
            {
                health.ResetHealth();
            }

            if (movement != null)
            {
                movement.ResetMovement();
            }

            if (stateMachine != null && movement != null)
            {
                stateMachine.ChangeState(new MoveState(movement));
            }
        }

        public void OnDespawn()
        {
            buffController?.ClearBuffs();
            enemyManager?.Unregister(this);
        }
    }
}