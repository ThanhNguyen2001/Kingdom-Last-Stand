using KingdomLastStand.Gameplay.Managers;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class TowerSlot : MonoBehaviour
    {
        [SerializeField]
        private BaseTower currentTower;
        [SerializeField]
        private BaseTower towerPrefab;
        public bool IsOccupied => currentTower != null;

        public void PlaceTower(BaseTower towerPrefab)
        {
            if (IsOccupied)
            {
                return;
            }

            currentTower = Instantiate(towerPrefab, transform.position, Quaternion.identity, transform);
        }

        public void OnClicked()
        {
            if (IsOccupied)
            {
                UpgradeTower();
                return;
            }

            if (towerPrefab == null || towerPrefab.TowerData == null)
            {
                Debug.LogError($"Tower prefab or TowerData is missing on {name}", this);
                return;
            }

            EconomyManager economy = FindFirstObjectByType<EconomyManager>();

            if (economy == null)
            {
                return;
            }

            int cost = towerPrefab.TowerData.BuildCost;

            if (cost > 0 && !economy.SpendGold(cost))
            {
                Debug.Log("Not Enough Gold");
                return;
            }

            if (cost <= 0 && !economy.SpendGold(0))
            {
                return;
            }

            PlaceTower(towerPrefab);
        }

        private void UpgradeTower()
        {
            if (currentTower == null || !currentTower.CanUpgrade())
            {
                return;
            }

            EconomyManager economy = FindFirstObjectByType<EconomyManager>();

            if (economy == null)
            {
                return;
            }

            int cost = currentTower.GetUpgradeCost();

            if (cost <= 0 || !economy.SpendGold(cost))
            {
                return;
            }

            currentTower.Upgrade();
        }
    }
}