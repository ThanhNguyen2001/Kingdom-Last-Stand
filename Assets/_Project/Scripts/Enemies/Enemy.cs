using KingdomLastStand.Core;
using KingdomLastStand.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KingdomLastStand.Enemies
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData enemyData;
        [SerializeField] private Health health;

        public EnemyData Data => enemyData;

        private void Awake()
        {
            if (health == null)
            {
                health = GetComponent<Health>();
            }

            health.OnDeath += HandleDeath;
        }

        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.kKey.wasPressedThisFrame)
            {
                health.TakeDamage(999999);
            }
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.OnDeath -= HandleDeath;
            }
        }

        private void Start()
        {
            health.SetMaxHealth(enemyData.MaxHealth);
        }

        private void HandleDeath()
        {
            Destroy(gameObject);
        }
    }
}