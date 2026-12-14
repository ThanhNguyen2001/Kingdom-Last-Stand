using KingdomLastStand.Core.Interfaces;
using KingdomLastStand.Gameplay.Pooling;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Projectiles
{
    public class ArrowProjectile : MonoBehaviour, IPoolable
    {
        [SerializeField] private float speed = 10f;
        private Transform target;
        private float damage;

        public void Initialize(Transform target, float damage)
        {
            this.target = target;
            this.damage = damage;
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            if (target == null)
            {
                PoolManager.Instance?.Release(this);
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position,
                target.position, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, target.position) < 0.1f)
            {
                HitTarget();
            }
        }

        private void HitTarget()
        {
            if (target != null)
            {
                IDamageable damageable = target.GetComponent<IDamageable>();
                damageable?.TakeDamage(damage);
            }

            PoolManager.Instance?.Release(this);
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