using KingdomLastStand.Managers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KingdomLastStand.Towers
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class TowerSlot : MonoBehaviour
    {
        [SerializeField]
        private BaseTower currentTower;

        [SerializeField]
        private BaseTower towerPrefab;

        public bool IsOccupied => currentTower != null;
        private BoxCollider2D slotCollider;

        private void Awake()
        {
            slotCollider = GetComponent<BoxCollider2D>();
        }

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

        public void OnClicked()
        {
            if (IsOccupied)
            {
                return;
            }

            EconomyManager economy = FindFirstObjectByType<EconomyManager>();

            if (economy == null)
            {
                return;
            }

            int cost = towerPrefab.TowerData.BuildCost;
            if (!economy.SpendGold(cost))
            {
                Debug.Log("Not Enough Gold");

                return;
            }

            PlaceTower(towerPrefab);
        }
    }
}