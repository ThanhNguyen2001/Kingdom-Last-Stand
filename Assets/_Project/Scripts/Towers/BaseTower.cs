using UnityEngine;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Towers
{
    public abstract class BaseTower : MonoBehaviour
    {
        [SerializeField]
        protected float range = 3f;

        [SerializeField]
        protected float attackRate = 1f;
        private float attackTimer;

        protected Transform currentTarget;

        public Transform CurrentTarget => currentTarget;

        protected virtual void Update()
        {
            FindTarget();
            HandleAttack();
        }

        protected virtual void FindTarget()
        {

        }

        protected Enemy FindNearestEnemy()
        {
            Enemy[] enemies =
                FindObjectsByType<Enemy>(
                    FindObjectsSortMode.None);

            Enemy nearestEnemy = null;

            float closestDistance = Mathf.Infinity;

            foreach (Enemy enemy in enemies)
            {
                float distance =
                    Vector2.Distance(
                        transform.position,
                        enemy.transform.position);

                if (distance > range)
                {
                    continue;
                }

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    nearestEnemy = enemy;
                }
            }

            return nearestEnemy;
        }

        private void HandleAttack()
        {
            if (currentTarget == null)
            {
                return;
            }

            attackTimer += Time.deltaTime;

            if (attackTimer >= attackRate)
            {
                attackTimer = 0f;

                Attack();
            }
        }

        protected abstract void Attack();

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                transform.position,
                range);
        }
    }
}