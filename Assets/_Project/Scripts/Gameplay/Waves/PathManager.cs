using UnityEngine;

namespace KingdomLastStand.Gameplay.Waves
{
    public class PathManager : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        public Transform[] Waypoints => waypoints;

        public Transform GetWaypoint(int index)
        {
            if (waypoints == null || index < 0 || index >= waypoints.Length)
            {
                return null;
            }

            return waypoints[index];
        }

        public int WaypointCount => waypoints != null ? waypoints.Length : 0;
    }
}