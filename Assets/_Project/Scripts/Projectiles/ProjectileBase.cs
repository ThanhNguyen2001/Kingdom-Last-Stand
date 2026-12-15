using System.Collections.Generic;
using KingdomLastStand.Buffs;
using KingdomLastStand.Core;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Projectiles
{
    public class ProjectileBase : MonoBehaviour
    {
        [SerializeField] private float speed = 15f;
        [SerializeField] private bool isAoE = false;
        [SerializeField] private float aoeRadius = 0f;
        [SerializeField] private string hitVFXTag;

        private EnemyBase target;
        private float damage;
        private BuffDataSO applyBuff;
        private bool isLightningChain;
        private string poolTag;
        private bool initialized;
        private readonly Collider2D[] enemyBuffer = new Collider2D[32];

        public float Speed { get { return speed; } }

        private void OnEnable()
        {
            initialized = false;
        }

        private void Update()
        {
            if (!initialized)
            {
                return;
            }

            if (target == null || target.IsDead)
            {
                ReturnToPool();
                return;
            }

            Vector3 targetPosition = target.transform.position;
            Vector3 direction = targetPosition - transform.position;

            if (direction.sqrMagnitude <= 0.04f)
            {
                Hit(target);
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void Initialize(EnemyBase target, float damage, BuffDataSO applyBuff, bool isAoE, float aoeRadius, bool isLightningChain, string poolTag)
        {
            this.target = target;
            this.damage = damage;
            this.applyBuff = applyBuff;
            this.isAoE = isAoE;
            this.aoeRadius = aoeRadius;
            this.isLightningChain = isLightningChain;
            this.poolTag = poolTag;
            initialized = true;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            EnemyBase enemy = collision.GetComponentInParent<EnemyBase>();
            if (enemy != null)
            {
                Hit(enemy);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            EnemyBase enemy = other.GetComponentInParent<EnemyBase>();
            if (enemy != null)
            {
                Hit(enemy);
            }
        }

        private void Hit(EnemyBase hitEnemy)
        {
            if (hitEnemy == null)
            {
                ReturnToPool();
                return;
            }

            if (isLightningChain)
            {
                ApplyLightningChain(hitEnemy);
            }
            else if (isAoE)
            {
                ApplyAoeDamage(hitEnemy.transform.position);
            }
            else
            {
                hitEnemy.TakeDamage(damage);
                if (applyBuff != null)
                {
                    hitEnemy.ApplyBuff(applyBuff);
                }
            }

            SpawnHitVFX(transform.position);
            ReturnToPool();
        }

        private void ApplyAoeDamage(Vector3 position)
        {
            float radius = Mathf.Max(0f, aoeRadius);
            Collider2D[] colliders = Physics2D.OverlapCircleAll(position, radius);

            for (int i = 0; i < colliders.Length; i++)
            {
                EnemyBase enemy = colliders[i] != null
                    ? colliders[i].GetComponentInParent<EnemyBase>()
                    : null;

                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }

                enemy.TakeDamage(damage);
                if (applyBuff != null)
                {
                    enemy.ApplyBuff(applyBuff);
                }
            }
        }

        private void ApplyLightningChain(EnemyBase primaryTarget)
        {
            HashSet<EnemyBase> hitEnemies = new HashSet<EnemyBase>();
            EnemyBase current = primaryTarget;
            float chainDamage = damage;

            for (int chainIndex = 0; chainIndex < 3 && current != null && !current.IsDead; chainIndex++)
            {
                if (!hitEnemies.Add(current))
                {
                    break;
                }

                current.TakeDamage(chainDamage);
                if (applyBuff != null)
                {
                    current.ApplyBuff(applyBuff);
                }

                chainDamage *= 0.8f;

                current = FindNearestEnemy(current, hitEnemies);
            }
        }

        private EnemyBase FindNearestEnemy(EnemyBase source, HashSet<EnemyBase> excluded)
        {
            EnemyBase nearest = null;
            float nearestDistance = float.PositiveInfinity;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(source.transform.position, 4f);

            for (int i = 0; i < colliders.Length; i++)
            {
                EnemyBase enemy = colliders[i] != null
                    ? colliders[i].GetComponentInParent<EnemyBase>()
                    : null;

                if (enemy == null || enemy.IsDead || excluded.Contains(enemy))
                {
                    continue;
                }

                float distance = (enemy.transform.position - source.transform.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        private void SpawnHitVFX(Vector3 position)
        {
            if (string.IsNullOrEmpty(hitVFXTag) || ObjectPoolManager.Instance == null)
            {
                return;
            }

            ObjectPoolManager.Instance.SpawnFromPool(hitVFXTag, position, Quaternion.identity);
        }

        private void ReturnToPool()
        {
            initialized = false;
            target = null;

            if (!string.IsNullOrEmpty(poolTag))
            {
                ObjectPoolManager.Instance.ReturnToPool(poolTag, gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}


