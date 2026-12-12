using System;
using UnityEngine;
using KingdomLastStand.Core.Interfaces;

namespace KingdomLastStand.Core
{
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private float maxHealth = 100f;

        [SerializeField]
        private float currentHealth;

        public Action OnDeath;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float damage)
        {
            currentHealth -= damage;

            if (currentHealth <= 0f)
            {
                currentHealth = 0f;
                OnDeath?.Invoke();
            }
        }

        public void SetMaxHealth(float value)
        {
            maxHealth = value;
            currentHealth = value;
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
        }
    }
}