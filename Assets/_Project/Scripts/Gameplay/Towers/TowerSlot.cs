using KingdomLastStand.Core.SaveSystem;
using KingdomLastStand.Gameplay.Managers;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class TowerSlot : MonoBehaviour
    {
        [SerializeField] private BaseTower currentTower;
        [SerializeField] private BaseTower towerPrefab;

        public bool IsOccupied => currentTower != null;

        public void PlaceTower(BaseTower prefab)
        {
            if (IsOccupied)
            {
                return;
            }

            if (prefab == null)
            {
                Debug.LogError($"Cannot place a null tower on {name}", this);
                return;
            }

            currentTower = Instantiate(prefab, transform.position, Quaternion.identity, transform);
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

            ProgressionManager progression = FindFirstObjectByType<ProgressionManager>();

            bool towerUnlocked;

            if (progression != null)
            {
                towerUnlocked = progression.IsTowerUnlocked(towerPrefab.TowerData);
            }
            else
            {
                towerUnlocked = towerPrefab.TowerData.UnlockedByDefault
                    || (!string.IsNullOrWhiteSpace(towerPrefab.TowerData.TowerId)
                        && SaveManager.GetOrCreate().IsTowerUnlocked(towerPrefab.TowerData.TowerId));
            }

            if (!towerUnlocked)
            {
                Debug.Log($"Tower Locked: {towerPrefab.TowerData.TowerId}");
                return;
            }

            EconomyManager economy = FindFirstObjectByType<EconomyManager>();

            if (economy == null)
            {
                Debug.LogError($"EconomyManager is missing on the scene while placing tower on {name}", this);
                return;
            }

            int cost = Mathf.Max(0, towerPrefab.TowerData.BuildCost);

            if (cost > 0 && !economy.SpendGold(cost))
            {
                Debug.Log("Not Enough Gold");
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

            if (cost > 0 && !economy.SpendGold(cost))
            {
                Debug.Log("Not Enough Gold");
                return;
            }

            currentTower.Upgrade();
        }
    }
}