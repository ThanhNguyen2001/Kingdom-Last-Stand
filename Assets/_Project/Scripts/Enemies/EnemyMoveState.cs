using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Enemies
{
    public sealed class EnemyMoveState : IEnemyState
    {
        private int waypointIndex;

        public void Enter(EnemyFSM enemyFSM)
        {
            waypointIndex = 0;
        }

        public void Update(EnemyFSM enemyFSM)
        {
            EnemyBase enemy = enemyFSM.EnemyBase;
            if (enemy == null || enemy.IsDead)
            {
                return;
            }

            Transform target;
            if (enemy.EnemyData != null && enemy.EnemyData.isFlying)
            {
                target = enemyFSM.CastlePoint;
            }
            else
            {
                IReadOnlyList<Transform> waypoints = enemyFSM.Waypoints;
                if (waypoints != null && waypointIndex < waypoints.Count)
                {
                    target = waypoints[waypointIndex];
                }
                else
                {
                    target = enemyFSM.CastlePoint;
                }
            }

            if (target == null)
            {
                return;
            }

            Vector3 position = enemyFSM.transform.position;
            Vector3 nextPosition = Vector3.MoveTowards(position, target.position, enemy.MoveSpeed * Time.deltaTime);
            enemyFSM.transform.position = nextPosition;

            if (Vector3.SqrMagnitude(target.position - nextPosition) <= 0.01f)
            {
                if (target == enemyFSM.CastlePoint)
                {
                    enemyFSM.ChangeState(new EnemyAttackState());
                }
                else
                {
                    waypointIndex++;
                }
            }
        }

        public void Exit(EnemyFSM enemyFSM)
        {
        }
    }
}
