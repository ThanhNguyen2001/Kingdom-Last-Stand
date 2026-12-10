using UnityEngine;
using KingdomLastStand.Core;
using KingdomLastStand.Core.Events;

namespace KingdomLastStand.Gameplay.Castles
{
    [RequireComponent(typeof(Health))]
    public class Castle : MonoBehaviour
    {
        private Health health;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            health.OnDeath += HandleDeath;
        }

        private void OnDisable()
        {
            health.OnDeath -= HandleDeath;
        }

        public void TakeDamage(float damage)
        {
            health.TakeDamage(damage);
        }

        private void HandleDeath()
        {
            Debug.Log("Castle Destroyed");

            GameEvents.OnGameOver?.Invoke();
        }
    }
}