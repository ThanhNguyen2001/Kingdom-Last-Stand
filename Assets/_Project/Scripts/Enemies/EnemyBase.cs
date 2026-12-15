using System.Collections.Generic;
using KingdomLastStand.Buffs;
using KingdomLastStand.Core;
using KingdomLastStand.Data;
using UnityEngine;
using UnityEngine.UI;

namespace KingdomLastStand.Enemies
{
    public class EnemyBase : MonoBehaviour, IBuffable
    {
        [SerializeField] private EnemyDataSO enemyData;
        [SerializeField] private Slider hpSlider;

        private float currentHP;
        private float movementSpeedMultiplier = 1f;
        private float incomingDamageMultiplier = 1f;
        private float armorModifier;
        private readonly Dictionary<BuffDataSO.BuffType, BuffDecorator> activeBuffs = new Dictionary<BuffDataSO.BuffType, BuffDecorator>();
        private bool isDead;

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
        public float MaxHP { get { return enemyData != null ? enemyData.maxHP : 0f; } }
        public float MoveSpeed { get { return enemyData != null ? enemyData.moveSpeed * movementSpeedMultiplier : 0f; } }
        public float Armor { get { return enemyData != null ? enemyData.armor + armorModifier : armorModifier; } }
        public bool IsDead { get { return isDead; } }

        protected virtual void OnEnable()
        {
            Initialize();
        }

        protected virtual void OnDisable()
        {
            StopAllCoroutines();
            activeBuffs.Clear();
            movementSpeedMultiplier = 1f;
            incomingDamageMultiplier = 1f;
            armorModifier = 0f;
        }

        public void Initialize()
        {
            isDead = false;
            movementSpeedMultiplier = 1f;
            incomingDamageMultiplier = 1f;
            armorModifier = 0f;
            activeBuffs.Clear();
            currentHP = enemyData != null ? enemyData.maxHP : 0f;
            UpdateHealthUI();
        }

        public virtual void TakeDamage(float damage)
        {
            TakeDamageInternal(damage);
        }

        public float TakeDamageValue(float damage)
        {
            return TakeDamageInternal(damage);
        }

        private float TakeDamageInternal(float damage)
        {
            if (enemyData == null || damage <= 0f || isDead)
            {
                return 0f;
            }

            float finalDamage = Mathf.Max(0f, damage - Armor) * incomingDamageMultiplier;
            currentHP -= finalDamage;
            UpdateHealthUI();

            if (currentHP <= 0f)
            {
                Die();
            }

            return finalDamage;
        }

        public void ApplyBuff(BuffDataSO buffData)
        {
            if (buffData == null || isDead)
            {
                return;
            }

            if (activeBuffs.TryGetValue(buffData.buffType, out BuffDecorator existingBuff))
            {
                existingBuff.Refresh();
                return;
            }

            BuffDecorator decorator;
            switch (buffData.buffType)
            {
                case BuffDataSO.BuffType.Burn:
                    decorator = new BurnBuff(this, buffData);
                    break;
                case BuffDataSO.BuffType.Freeze:
                    decorator = new FreezeBuff(this, buffData);
                    break;
                case BuffDataSO.BuffType.Poison:
                    decorator = new PoisonBuff(this, buffData);
                    break;
                case BuffDataSO.BuffType.Shock:
                    decorator = new ShockBuff(this, buffData);
                    break;
                default:
                    return;
            }

            activeBuffs[buffData.buffType] = decorator;
            decorator.Apply();
        }

        public void RemoveBuff(BuffDataSO buffData)
        {
            if (buffData == null)
            {
                return;
            }

            if (activeBuffs.TryGetValue(buffData.buffType, out BuffDecorator decorator))
            {
                decorator.Remove();
                activeBuffs.Remove(buffData.buffType);
            }
        }

        public void SetMovementSpeedMultiplier(float multiplier)
        {
            movementSpeedMultiplier = Mathf.Max(0f, multiplier);
        }

        public void SetIncomingDamageMultiplier(float multiplier)
        {
            incomingDamageMultiplier = Mathf.Max(0f, multiplier);
        }

        public void SetArmorModifier(float modifier)
        {
            armorModifier = modifier;
        }

        public Coroutine StartBuffCoroutine(System.Collections.IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        public void StopBuffCoroutine(Coroutine coroutine)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
        }

        public void AddTemporaryMoveSpeedMultiplier(float multiplier, float duration)
        {
            StartCoroutine(TemporaryMoveSpeedCoroutine(multiplier, duration));
        }

        private System.Collections.IEnumerator TemporaryMoveSpeedCoroutine(float multiplier, float duration)
        {
            float originalMultiplier = movementSpeedMultiplier;
            movementSpeedMultiplier = Mathf.Max(0f, movementSpeedMultiplier * multiplier);
            yield return new WaitForSeconds(duration);

            if (!isDead)
            {
                movementSpeedMultiplier = originalMultiplier;
            }
        }

        public void RestoreCurrentMoveSpeed()
        {
            movementSpeedMultiplier = 1f;
        }

        public void AttackCastle()
        {
            if (enemyData == null || isDead)
            {
                return;
            }

            isDead = true;
            activeBuffs.Clear();
            EventBus.OnEnemyReachedCastle?.Invoke(this);
            ReturnToPool();
        }

        public virtual void Die()
        {
            if (isDead)
            {
                return;
            }

            isDead = true;
            activeBuffs.Clear();

            if (enemyData != null)
            {
                EventBus.OnEnemyDead?.Invoke(this);
            }

            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if (enemyData != null)
            {
                ObjectPoolManager.Instance.ReturnToPool(enemyData.poolTag, gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void UpdateHealthUI()
        {
            if (hpSlider == null)
            {
                return;
            }

            hpSlider.maxValue = MaxHP;
            hpSlider.value = currentHP;
        }
    }
}
