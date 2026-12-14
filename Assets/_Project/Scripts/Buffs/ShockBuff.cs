using System.Collections;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Buffs
{
    public sealed class ShockBuff : BuffDecorator
    {
        public ShockBuff(EnemyBase enemy, BuffDataSO buffData) : base(enemy, buffData)
        {
        }

        public override void Apply()
        {
            enemy.SetMovementSpeedMultiplier(0f);
            enemy.SetIncomingDamageMultiplier(1.15f);
            StartCoroutine(ShockCoroutine());
        }

        public override void Refresh()
        {
            StopCoroutine();
            enemy.SetIncomingDamageMultiplier(1f);
            Apply();
        }

        public override void Remove()
        {
            StopCoroutine();
            enemy.SetMovementSpeedMultiplier(1f);
            enemy.SetIncomingDamageMultiplier(1f);
        }

        private IEnumerator ShockCoroutine()
        {
            yield return new WaitForSeconds(0.5f);
            enemy.SetMovementSpeedMultiplier(1f);

            float remaining = Mathf.Max(0f, buffData.duration - 0.5f);
            if (remaining > 0f)
            {
                yield return new WaitForSeconds(remaining);
            }

            enemy.SetIncomingDamageMultiplier(1f);
            enemy.RemoveBuff(buffData);
        }
    }
}
