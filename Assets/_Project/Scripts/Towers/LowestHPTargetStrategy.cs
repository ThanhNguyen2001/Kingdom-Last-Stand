using System.Collections.Generic;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Towers
{
    public sealed class LowestHPTargetStrategy : ITargetStrategy
    {
        public EnemyBase SelectTarget(IReadOnlyList<EnemyBase> targets, TowerController tower)
        {
            EnemyBase lowest = null;

            for (int i = 0; i < targets.Count; i++)
            {
                EnemyBase enemy = targets[i];
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }

                if (lowest == null || enemy.CurrentHP < lowest.CurrentHP)
                {
                    lowest = enemy;
                }
            }

            return lowest;
        }
    }
}
