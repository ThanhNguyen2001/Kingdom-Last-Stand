using System.Collections.Generic;
using KingdomLastStand.Core;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using KingdomLastStand.Projectiles;
using UnityEngine;

namespace KingdomLastStand.Towers
{
    public class TowerController : MonoBehaviour
    {
        [SerializeField] private TowerDataSO towerData;
        [SerializeField] private Transform turretHead;
        [SerializeField] private Transform firePoint;

        private readonly List<EnemyBase> targetsInRange = new List<EnemyBase>(32);
        private readonly Collider2D[] colliderBuffer = new Collider2D[64];
        private ITargetStrategy targetStrategy;
        private EnemyBase currentTarget;
        private float cooldownRemaining;
        private int currentLevel = 1;

        public TowerDataSO TowerData { get { return towerData; } }
        public int CurrentLevel { get { return currentLevel; } }
        public float CurrentDamage { get { return towerData != null ? towerData.baseDamage * Mathf.Pow(1.4f, currentLevel - 1) : 0f; } }
        public float CurrentRange { get { return towerData != null ? towerData.baseRange * Mathf.Pow(1.1f, currentLevel - 1) : 0f; } }
        public float CurrentFireRate { get { return towerData != null ? towerData.baseFireRate * Mathf.Pow(1.15f, currentLevel - 1) : 0f; } }

        private void Awake()
        {
            if (targetStrategy == null)
            {
                targetStrategy = new NearestTargetStrategy();
            }
        }

        private void Update()
        {
            if (towerData == null)
            {
                return;
            }

            FindTargets();
            currentTarget = targetStrategy != null
                ? targetStrategy.SelectTarget(targetsInRange, this)
                : null;

            if (currentTarget == null)
            {
                return;
            }

            RotateTurret();
            cooldownRemaining -= Time.deltaTime;

            if (cooldownRemaining <= 0f)
            {
                Fire();
                float fireRate = Mathf.Max(0.01f, CurrentFireRate);
                cooldownRemaining = 1f / fireRate;
            }
        }

        private void FindTargets()
        {
            targetsInRange.Clear();

            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, CurrentRange, towerData.targetLayer);
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] == null)
                {
                    continue;
                }

                EnemyBase enemy = colliders[i].GetComponentInParent<EnemyBase>();
                if (enemy != null && !enemy.IsDead)
                {
                    targetsInRange.Add(enemy);
                }
            }
        }

        private void RotateTurret()
        {
            if (turretHead == null)
            {
                return;
            }

            Vector3 direction = currentTarget.transform.position - turretHead.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            turretHead.rotation = Quaternion.RotateTowards(
                turretHead.rotation,
                Quaternion.Euler(0f, 0f, angle),
                360f * Time.deltaTime);
        }

        private void Fire()
        {
            if (ObjectPoolManager.Instance == null)
            {
                return;
            }

            Vector3 position = firePoint != null ? firePoint.position : transform.position;
            Quaternion rotation = firePoint != null ? firePoint.rotation : transform.rotation;
            GameObject projectileObject = ObjectPoolManager.Instance.SpawnFromPool(towerData.projectilePoolTag, position, rotation);

            if (projectileObject == null)
            {
                return;
            }

            ProjectileBase projectile = projectileObject.GetComponent<ProjectileBase>();
            if (projectile == null)
            {
                ObjectPoolManager.Instance.ReturnToPool(towerData.projectilePoolTag, projectileObject);
                return;
            }

            bool isLightning = towerData.towerID == "Tower_Lightning";
            bool isAoE = towerData.towerID == "Tower_Cannon";
            float aoeRadius = isAoE ? 1.8f : 0f;

            projectile.Initialize(
                currentTarget,
                CurrentDamage,
                towerData.applyBuff,
                isAoE,
                aoeRadius,
                isLightning,
                towerData.projectilePoolTag);
        }

        public void SetTargetStrategy(ITargetStrategy strategy)
        {
            targetStrategy = strategy ?? new NearestTargetStrategy();
        }

        public bool Upgrade()
        {
            if (towerData == null || currentLevel >= 3)
            {
                return false;
            }

            currentLevel++;
            return true;
        }

        public int GetUpgradeCost()
        {
            if (towerData == null || currentLevel >= 3)
            {
                return 0;
            }

            return Mathf.RoundToInt(towerData.buildCost * 0.8f * currentLevel);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (towerData == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, towerData.baseRange * Mathf.Pow(1.1f, currentLevel - 1));
        }
#endif
    }
}

