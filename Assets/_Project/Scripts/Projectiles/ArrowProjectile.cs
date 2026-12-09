using KingdomLastStand.Core;
using KingdomLastStand.Core.Interfaces;
using UnityEngine;

namespace KingdomLastStand.Projectiles
{
    public class ArrowProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 10f;

        private Transform target;

        private float damage;

        public void Initialize(
            Transform target,
            float damage)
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
                Destroy(gameObject);
                return;
            }

            transform.position =
                Vector3.MoveTowards(
                    transform.position,
                    target.position,
                    speed * Time.deltaTime);

            float distance =
                Vector3.Distance(
                    transform.position,
                    target.position);

            if (distance < 0.1f)
            {
                HitTarget();
            }
        }

        private void HitTarget()
        {
            IDamageable damageable = target.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}