using KingdomLastStand.Data;
using UnityEngine;
using UnityEngine.UI;

namespace KingdomLastStand.Enemies
{
    public class EnemyBase : MonoBehaviour
    {
        [SerializeField] private EnemyDataSO enemyData;
        [SerializeField] private Slider hpSlider;

        private float currentHP;

        public EnemyDataSO EnemyData
        {
            get { return enemyData; }
            set
            {
                enemyData = value;
                Initialize();
            }
        }

        public float CurrentHP { get { return currentHP; } }

        protected virtual void OnEnable()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (enemyData == null)
            {
                currentHP = 0f;
            }
            else
            {
                currentHP = enemyData.maxHP;
            }

            UpdateHealthUI();
        }

        public virtual void TakeDamage(float damage)
        {
            if (enemyData == null || damage <= 0f)
            {
                return;
            }

            float finalDamage = Mathf.Max(0f, damage - enemyData.armor);
            currentHP -= finalDamage;
            UpdateHealthUI();

            if (currentHP <= 0f)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            if (enemyData != null)
            {
                KingdomLastStand.Core.EventBus.OnEnemyDead?.Invoke(this);
            }
            gameObject.SetActive(false);
        }

        private void UpdateHealthUI()
        {
            if (hpSlider == null)
            {
                return;
            }

            float maxHP = enemyData != null ? enemyData.maxHP : 0f;
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
    }
}
