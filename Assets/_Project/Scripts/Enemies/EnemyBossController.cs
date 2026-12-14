using System.Collections;
using UnityEngine;

namespace KingdomLastStand.Enemies
{
    public class EnemyBossController : MonoBehaviour
    {
        [SerializeField] private float roarInterval = 10f;
        [SerializeField] private float roarRadius = 5f;
        [SerializeField] private float speedBonus = 1.3f;
        [SerializeField] private float roarDuration = 3f;

        private EnemyBase enemyBase;

        private void Awake()
        {
            enemyBase = GetComponent<EnemyBase>();
        }

        private void OnEnable()
        {
            StopAllCoroutines();

            if (enemyBase != null && enemyBase.EnemyData != null && enemyBase.EnemyData.enemyID == "Enemy_Boss")
            {
                StartCoroutine(RoarRoutine());
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        private IEnumerator RoarRoutine()
        {
            while (enabled && enemyBase != null && !enemyBase.IsDead)
            {
                yield return new WaitForSeconds(roarInterval);

                if (!enabled || enemyBase == null || enemyBase.IsDead)
                {
                    yield break;
                }

                Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(transform.position, roarRadius);
                for (int i = 0; i < nearbyEnemies.Length; i++)
                {
                    EnemyBase ally = nearbyEnemies[i].GetComponentInParent<EnemyBase>();
                    if (ally != null && ally != enemyBase && !ally.IsDead)
                    {
                        ally.AddTemporaryMoveSpeedMultiplier(speedBonus, roarDuration);
                    }
                }
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, roarRadius);
        }
#endif
    }
}
