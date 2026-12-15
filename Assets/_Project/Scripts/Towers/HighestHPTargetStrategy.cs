using System.Collections.Generic;
using KingdomLastStand.Enemies;

namespace KingdomLastStand.Towers
{
    public sealed class HighestHPTargetStrategy : ITargetStrategy
    {
        public EnemyBase SelectTarget(IReadOnlyList<EnemyBase> targets, TowerController tower)
        {
            EnemyBase highest = null;

            for (int i = 0; i < targets.Count; i++)
            {
                EnemyBase enemy = targets[i];
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }

                if (highest == null || enemy.CurrentHP > highest.CurrentHP)
                {
                    highest = enemy;
                }
            }

            return highest;
        }
    }
}
