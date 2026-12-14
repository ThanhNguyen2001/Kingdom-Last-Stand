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
        private bool isDead;
        public Action OnDeath;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;


        private void Awake()
        {
            currentHealth = maxHealth;
            isDead = false;
        }

        public void TakeDamage(float damage)
        {
            if (isDead || damage <= 0f)
            {
                return;
            }

            currentHealth -= damage;

            if (currentHealth <= 0f)
            {
                currentHealth = 0f;
                isDead = true;
                OnDeath?.Invoke();
            }
        }

        public void SetMaxHealth(float value)
        {
            maxHealth = Mathf.Max(0f, value);
            currentHealth = maxHealth;
            isDead = false;
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            isDead = false;
        }
    }
}