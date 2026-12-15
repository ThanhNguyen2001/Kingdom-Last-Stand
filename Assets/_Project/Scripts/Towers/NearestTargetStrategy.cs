using System.Collections.Generic;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Towers
{
    public sealed class NearestTargetStrategy : ITargetStrategy
    {
        public EnemyBase SelectTarget(IReadOnlyList<EnemyBase> targets, TowerController tower)
        {
            EnemyBase nearest = null;
            float nearestDistance = float.PositiveInfinity;

            for (int i = 0; i < targets.Count; i++)
            {
                EnemyBase enemy = targets[i];
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }

                float distance = (enemy.transform.position - tower.transform.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy;
                }
            }

            return nearest;
        }
    }
}
