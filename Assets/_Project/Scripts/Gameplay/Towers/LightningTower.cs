using System.Linq;
using KingdomLastStand.Gameplay.Buffs;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Managers;

namespace KingdomLastStand.Gameplay.Towers
{
    public class LightningTower : BaseTower
    {
        private const int ChainCount = 3;

        private const float DamageFalloff = 0.8f;

        protected override void FindTarget()
        {
            Enemy enemy = FindTargetEnemy();

            currentTarget =
                enemy != null
                ? enemy.transform
                : null;
        }

        protected override void Attack()
        {
            if (currentTarget == null)
            {
                return;
            }

            Enemy primaryEnemy =
                currentTarget.GetComponent<Enemy>();

            if (primaryEnemy == null)
            {
                return;
            }

            ExecuteChain(primaryEnemy);
        }

        private void ExecuteChain(
            Enemy primaryEnemy)
        {
            Enemy[] targets =
                EnemyManager.Instance.Enemies
                    .OrderBy(enemy =>
                        UnityEngine.Vector2.Distance(
                            primaryEnemy.transform.position,
                            enemy.transform.position))
                    .Take(ChainCount)
                    .ToArray();

            float currentDamage = Damage;

            foreach (Enemy enemy in targets)
            {
                enemy.Health.TakeDamage(
                    currentDamage);

                enemy.BuffController.AddBuff(
                    new ShockBuff(
                        enemy.Movement,
                        BuffDuration));

                currentDamage *=
                    DamageFalloff;
            }
        }
    }
}