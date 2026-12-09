using UnityEngine;

namespace KingdomLastStand.Towers
{
    public class TowerSlot : MonoBehaviour
    {
        [SerializeField]
        private BaseTower currentTower;

        public bool IsOccupied => currentTower != null;

        public void PlaceTower(BaseTower towerPrefab)
        {
            if (IsOccupied)
            {
                return;
            }

            currentTower = Instantiate(
                towerPrefab,
                transform.position,
                Quaternion.identity,
                transform);
        }
    }
}