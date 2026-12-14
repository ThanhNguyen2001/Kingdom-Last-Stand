using System.Collections;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Buffs
{
    public sealed class FreezeBuff : BuffDecorator
    {
        private float previousMultiplier = 1f;

        public FreezeBuff(EnemyBase enemy, BuffDataSO buffData) : base(enemy, buffData)
        {
        }

        public override void Apply()
        {
            previousMultiplier = enemy.MoveSpeed / Mathf.Max(enemy.MoveSpeed, 0.0001f);
            float slowPercent = Mathf.Clamp01(buffData.value > 0f ? buffData.value : 0.4f);
            enemy.SetMovementSpeedMultiplier(1f - slowPercent);
            StartCoroutine(FreezeCoroutine());
        }

        public override void Refresh()
        {
            StopCoroutine();
            Apply();
        }

        public override void Remove()
        {
            StopCoroutine();
            enemy.RestoreCurrentMoveSpeed();
        }

        private IEnumerator FreezeCoroutine()
        {
            yield return new WaitForSeconds(buffData.duration);
            enemy.RestoreCurrentMoveSpeed();
            enemy.RemoveBuff(buffData);
        }
    }
}
