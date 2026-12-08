using UnityEngine;
using KingdomLastStand.Waves;

namespace KingdomLastStand.Enemies
{
    public class EnemyMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2f;

        private PathManager pathManager;

        private int currentWaypointIndex;

        private void Start()
        {
            pathManager = FindFirstObjectByType<PathManager>();

            transform.position =
                pathManager.GetWaypoint(0).position;
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            if (currentWaypointIndex >= pathManager.WaypointCount)
                return;

            Transform targetWaypoint =
                pathManager.GetWaypoint(currentWaypointIndex);

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetWaypoint.position,
                moveSpeed * Time.deltaTime);

            float distance =
                Vector3.Distance(
                    transform.position,
                    targetWaypoint.position);

            if (distance < 0.05f)
            {
                currentWaypointIndex++;
            }
        }
    }
}