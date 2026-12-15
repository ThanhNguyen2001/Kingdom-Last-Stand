using System.Collections.Generic;
using KingdomLastStand.Core;
using KingdomLastStand.Data;
using KingdomLastStand.Towers;
using UnityEngine;

namespace KingdomLastStand.UI
{
    public class TowerBuildUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private List<TowerDataSO> towerDataOptions = new List<TowerDataSO>();
        [SerializeField] private List<GameObject> towerPrefabOptions = new List<GameObject>();

        private TowerSpot activeSpot;

        public void Show(TowerSpot spot)
        {
            activeSpot = spot;
            if (panel != null)
            {
                panel.SetActive(true);
            }
        }

        public void Hide()
        {
            activeSpot = null;
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        public void BuildTower(int optionIndex)
        {
            if (activeSpot == null || activeSpot.IsOccupied)
            {
                return;
            }

            if (optionIndex < 0 || optionIndex >= towerDataOptions.Count || optionIndex >= towerPrefabOptions.Count)
            {
                return;
            }

            TowerDataSO towerData = towerDataOptions[optionIndex];
            if (towerData == null)
            {
                return;
            }

            GameObject towerPrefab = towerPrefabOptions[optionIndex];
            if (towerPrefab == null || !GameManager.Instance.SpendGold(towerData.buildCost))
            {
                return;
            }

            if (activeSpot.TryBuild(towerPrefab))
            {
                Hide();
            }
            else
            {
                GameManager.Instance.AddGold(towerData.buildCost);
            }
        }

        public void UpgradeTower()
        {
            if (activeSpot == null || activeSpot.Tower == null)
            {
                return;
            }

            TowerController tower = activeSpot.Tower;
            int cost = tower.GetUpgradeCost();
            if (cost > 0 && GameManager.Instance.SpendGold(cost))
            {
                tower.Upgrade();
            }
        }

        public void SellTower()
        {
            if (activeSpot == null)
            {
                return;
            }

            GameManager.Instance.SellTower(activeSpot);
            Hide();
        }

        public void SetNearestStrategy()
        {
            SetStrategy(new NearestTargetStrategy());
        }

        public void SetLowestHPStrategy()
        {
            SetStrategy(new LowestHPTargetStrategy());
        }

        public void SetHighestHPStrategy()
        {
            SetStrategy(new HighestHPTargetStrategy());
        }

        public void SetFirstInLineStrategy()
        {
            SetStrategy(new FirstInLineTargetStrategy());
        }

        private void SetStrategy(ITargetStrategy strategy)
        {
            if (activeSpot == null || activeSpot.Tower == null)
            {
                return;
            }

            activeSpot.Tower.SetTargetStrategy(strategy);
        }
    }
}
