using System;
using KingdomLastStand.Gameplay.Castles;
using UnityEngine;

namespace KingdomLastStand.Gameplay.FSM
{
    public class AttackState : IEnemyState
    {
        private readonly Castle castle;
        private readonly float damage;
        private readonly float interval;
        private readonly Action onComplete;
        private readonly bool repeat;
        private float timer;

        public AttackState(Castle castle, float damage, float interval = 1f, bool repeat = false, Action onComplete = null)
        {
            this.castle = castle;
            this.damage = Mathf.Max(0f, damage);
            this.interval = Mathf.Max(0.05f, interval);
            this.repeat = repeat;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            timer = interval;
        }

        public void Update()
        {
            if (castle == null)
            {
                onComplete?.Invoke();
                return;
            }

            timer -= Time.deltaTime;

            if (timer > 0f)
            {
                return;
            }

            castle.TakeDamage(damage);

            if (repeat)
            {
                timer = interval;
            }
            else
            {
                onComplete?.Invoke();
            }
        }

        public void Exit()
        {
        }
    }
}