using KingdomLastStand.Core.Interfaces;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Managers;
using KingdomLastStand.Gameplay.Pooling;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Projectiles
{
    public class CannonProjectile : MonoBehaviour, IPoolable
    {
        [SerializeField]
        private float speed = 8f;

        [SerializeField]
        private float explosionRadius = 1.5f;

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
                Explode();
            }
        }

        private void Explode()
        {
            Enemy[] enemies = EnemyManager.Instance.Enemies.ToArray();

            foreach (Enemy enemy in enemies)
            {
                float distance =
                    Vector2.Distance(
                        transform.position,
                        enemy.transform.position);

                if (distance > explosionRadius)
                {
                    continue;
                }

                IDamageable damageable =
                    enemy.GetComponent<IDamageable>();

                damageable?.TakeDamage(damage);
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