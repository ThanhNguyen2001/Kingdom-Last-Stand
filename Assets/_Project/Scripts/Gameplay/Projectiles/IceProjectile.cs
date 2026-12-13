using KingdomLastStand.Core.Interfaces;
using KingdomLastStand.Gameplay.Buffs;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Pooling;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Projectiles
{
    public class IceProjectile :
        MonoBehaviour,
        IPoolable
    {
        [SerializeField]
        private float speed = 8f;

        private Transform target;

        private float damage;

        private float freezeDuration;

        private float slowMultiplier;

        public void Initialize(
            Transform target,
            float damage,
            float freezeDuration,
            float slowMultiplier)
        {
            this.target = target;
            this.damage = damage;
            this.freezeDuration = freezeDuration;
            this.slowMultiplier = slowMultiplier;
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            if (target == null)
            {
                PoolManager.Instance.Release(this);
                return;
            }

            transform.position =
                Vector3.MoveTowards(
                    transform.position,
                    target.position,
                    speed * Time.deltaTime);

            if (Vector3.Distance(
                    transform.position,
                    target.position) < 0.1f)
            {
                HitTarget();
            }
        }

        private void HitTarget()
        {
            IDamageable damageable =
                target.GetComponent<IDamageable>();

            damageable?.TakeDamage(damage);

            Enemy enemy =
                target.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.BuffController.AddBuff(
                    new FreezeBuff(
                        enemy.Movement,
                        freezeDuration,
                        slowMultiplier));
            }

            PoolManager.Instance.Release(this);
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
            target = null;
        }
    }
}