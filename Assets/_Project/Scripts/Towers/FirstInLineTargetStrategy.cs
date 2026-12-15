using System.Collections.Generic;
using KingdomLastStand.Enemies;
using UnityEngine;

namespace KingdomLastStand.Towers
{
    public sealed class FirstInLineTargetStrategy : ITargetStrategy
    {
        public EnemyBase SelectTarget(IReadOnlyList<EnemyBase> targets, TowerController tower)
        {
            EnemyBase first = null;
            float closestToCastle = float.PositiveInfinity;

            for (int i = 0; i < targets.Count; i++)
            {
                EnemyBase enemy = targets[i];
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }

                float distance;
                EnemyFSM fsm = enemy.GetComponent<EnemyFSM>();
                if (fsm != null && fsm.CastlePoint != null)
                {
                    distance = (enemy.transform.position - fsm.CastlePoint.position).sqrMagnitude;
                }
                else
                {
                    distance = float.PositiveInfinity;
                }

                if (distance < closestToCastle)
                {
                    closestToCastle = distance;
                    first = enemy;
                }
            }

            return first;
        }
    }
}
