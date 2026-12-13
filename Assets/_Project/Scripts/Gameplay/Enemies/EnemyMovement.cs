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

            ResetMovement();

            transform.position =
                pathManager.GetWaypoint(0).position;
        }

        private void Update()
        {
            if (pathManager == null)
                return;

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

            Transform targetWaypoint =
                pathManager.GetWaypoint(currentWaypointIndex);

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetWaypoint.position,
                moveSpeed * speedMultiplier * Time.deltaTime);

            if (Vector3.Distance(
                    transform.position,
                    targetWaypoint.position) < 0.05f)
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

        public void SetSpeedMultiplier(
    float multiplier)
        {
            speedMultiplier = multiplier;
        }
    }
}