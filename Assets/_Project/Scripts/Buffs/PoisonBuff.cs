using System.Collections;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Buffs
{
    public sealed class PoisonBuff : BuffDecorator
    {
        public PoisonBuff(EnemyBase enemy, BuffDataSO buffData) : base(enemy, buffData)
        {
        }

        public override void Apply()
        {
            StartCoroutine(PoisonCoroutine());
        }

        public override void Refresh()
        {
            StopCoroutine();
            Apply();
        }

        public override void Remove()
        {
            StopCoroutine();
        }

        private IEnumerator PoisonCoroutine()
        {
            float elapsed = 0f;
            float interval = buffData.tickInterval > 0f ? buffData.tickInterval : 1f;
            float percentDamage = buffData.value > 0f ? buffData.value : 0.03f;

            while (elapsed < buffData.duration && !enemy.IsDead)
            {
                yield return new WaitForSeconds(interval);
                elapsed += interval;

                if (!enemy.IsDead)
                {
                    enemy.TakeDamage(enemy.CurrentHP * percentDamage);
                }
            }

            enemy.RemoveBuff(buffData);
        }
    }
}
