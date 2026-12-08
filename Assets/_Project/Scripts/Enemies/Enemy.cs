using UnityEngine;
using KingdomLastStand.Data;
using KingdomLastStand.Core;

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
                health = GetComponent<Health>();
        }

        private void Start()
        {
            if (health != null)
            {
                health.SetMaxHealth(enemyData.MaxHealth);
            }
        }
    }
}