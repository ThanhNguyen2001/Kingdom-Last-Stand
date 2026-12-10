using KingdomLastStand.Castles;
using KingdomLastStand.Core;
using KingdomLastStand.Data;
using KingdomLastStand.Managers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KingdomLastStand.Enemies
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData enemyData;
        [SerializeField] private Health health;
        [SerializeField] private float castleDamage = 1f;
        private EnemyMovement movement;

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
        }

        //private void Update()
        //{
        //    if (Keyboard.current != null &&
        //        Keyboard.current.kKey.wasPressedThisFrame)
        //    {
        //        health.TakeDamage(999999);
        //    }
        //}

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
            Destroy(gameObject);
        }

        private void HandleReachCastle()
        {
            Castle castle = FindFirstObjectByType<Castle>();

            if (castle != null)
            {
                castle.TakeDamage(castleDamage);
            }

            Destroy(gameObject);
        }

    }
}