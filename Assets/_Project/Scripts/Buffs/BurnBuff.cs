using System.Collections;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Buffs
{
    public sealed class BurnBuff : BuffDecorator
    {
        public BurnBuff(EnemyBase enemy, BuffDataSO buffData) : base(enemy, buffData)
        {
        }

        public override void Apply()
        {
            StartCoroutine(BurnCoroutine());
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

        private IEnumerator BurnCoroutine()
        {
            float elapsed = 0f;
            float interval = buffData.tickInterval > 0f ? buffData.tickInterval : 0.5f;
            float damagePerTick = buffData.value > 0f ? buffData.value : 5f;

            while (elapsed < buffData.duration && !enemy.IsDead)
            {
                yield return new WaitForSeconds(interval);
                elapsed += interval;

                if (!enemy.IsDead)
                {
                    enemy.TakeDamage(damagePerTick);
                }
            }

            enemy.RemoveBuff(buffData);
        }
    }
}
