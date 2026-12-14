using System.Collections;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Buffs
{
    public abstract class BuffDecorator : IBuffable
    {
        protected readonly EnemyBase enemy;
        protected readonly BuffDataSO buffData;
        protected CoroutineRoutine coroutine;

        protected BuffDecorator(EnemyBase enemy, BuffDataSO buffData)
        {
            this.enemy = enemy;
            this.buffData = buffData;
        }

        public float MoveSpeed { get { return enemy.MoveSpeed; } }
        public float Armor { get { return enemy.Armor; } }
        public float CurrentHP { get { return enemy.CurrentHP; } }

        public virtual float TakeDamageValue(float damage)
        {
            return enemy.TakeDamageValue(damage);
        }

        public virtual void ApplyBuff(BuffDataSO data)
        {
            enemy.ApplyBuff(data);
        }

        public virtual void RemoveBuff(BuffDataSO data)
        {
            enemy.RemoveBuff(data);
        }

        public abstract void Apply();
        public abstract void Remove();
        public abstract void Refresh();

        protected void StartCoroutine(IEnumerator routine)
        {
            coroutine = new CoroutineRoutine(enemy.StartBuffCoroutine(routine));
        }

        protected void StopCoroutine()
        {
            if (coroutine != null && coroutine.Value != null)
            {
                enemy.StopBuffCoroutine(coroutine.Value);
                coroutine = null;
            }
        }

        protected sealed class CoroutineRoutine
        {
            public UnityEngine.Coroutine Value { get; private set; }

            public CoroutineRoutine(UnityEngine.Coroutine value)
            {
                Value = value;
            }
        }
    }
}
