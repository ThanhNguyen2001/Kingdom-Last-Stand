using System.Collections.Generic;
using UnityEngine;

namespace KingdomLastStand.Waves
{
    public class LevelController : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform castlePoint;
        [SerializeField] private List<Transform> waypoints = new List<Transform>();
        [SerializeField] private List<Transform> towerSpots = new List<Transform>();

        public Transform SpawnPoint { get { return spawnPoint; } }
        public Transform CastlePoint { get { return castlePoint; } }
        public IReadOnlyList<Transform> Waypoints { get { return waypoints; } }
        public IReadOnlyList<Transform> TowerSpots { get { return towerSpots; } }

        public void SetSpawnPoint(Transform value)
        {
            spawnPoint = value;
        }

        public void SetCastlePoint(Transform value)
        {
            castlePoint = value;
        }

        public void SetWaypoints(List<Transform> values)
        {
            waypoints = values != null ? new List<Transform>(values) : new List<Transform>();
        }
    }
}
