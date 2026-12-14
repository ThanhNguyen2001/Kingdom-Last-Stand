using UnityEngine;
using KingdomLastStand.Gameplay.Waves;
using System;

namespace KingdomLastStand.Gameplay.Enemies
{
    public class EnemyMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2f;
        private float speedMultiplier = 1f;
        public event Action ReachedDestination;
        private bool hasReachedDestination;
        private PathManager pathManager;
        private int currentWaypointIndex;
        public int CurrentWaypointIndex => currentWaypointIndex;

        public void Initialize(PathManager path)
        {
            pathManager = path;

            if (pathManager == null || pathManager.WaypointCount == 0)
            {
                Debug.LogError($"EnemyMovement '{name}' has no valid path.", this);
                enabled = false;
                return;
            }

            Transform firstWaypoint = pathManager.GetWaypoint(0);

            if (firstWaypoint == null)
            {
                Debug.LogError($"EnemyMovement '{name}' cannot find waypoint 0.", this);
                enabled = false;
                return;
            }

            ResetMovement();
            enabled = true;
            transform.position = firstWaypoint.position;
        }

        private void Update()
        {
            if (pathManager == null)
            {
                return;
            }

            Move();
        }

        private void Move()
        {
            if (currentWaypointIndex >= pathManager.WaypointCount)
            {
                if (!hasReachedDestination)
                {
                    hasReachedDestination = true;
                    ReachedDestination?.Invoke();
                }

                return;
            }

            Transform targetWaypoint = pathManager.GetWaypoint(currentWaypointIndex);

            if (targetWaypoint == null)
            {
                Debug.LogError($"EnemyMovement '{name}' found a missing waypoint at index {currentWaypointIndex}.", this);
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position,
                targetWaypoint.position, moveSpeed * speedMultiplier * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.05f)
            {
                currentWaypointIndex++;
            }
        }

        public void ResetMovement()
        {
            currentWaypointIndex = 0;
            hasReachedDestination = false;
            speedMultiplier = 1f;
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Clamp01(multiplier);
        }

        public void SetMoveSpeed(float speed)
        {
            moveSpeed = Mathf.Max(0f, speed);
        }
    }
}