using UnityEngine;

namespace KingdomLastStand.Waves
{
    public class PathManager : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;

        public Transform[] Waypoints => waypoints;

        public Transform GetWaypoint(int index)
        {
            if (index < 0 || index >= waypoints.Length)
                return null;

            return waypoints[index];
        }

        public int WaypointCount => waypoints.Length;
    }
}