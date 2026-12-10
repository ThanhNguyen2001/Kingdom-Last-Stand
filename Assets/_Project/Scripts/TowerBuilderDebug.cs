using UnityEngine;

namespace KingdomLastStand.Gameplay.Towers
{
    public class TowerBuilderDebug : MonoBehaviour
    {
        [SerializeField]
        private TowerSlot slot;

        [SerializeField]
        private BaseTower towerPrefab;

        private void Start()
        {
            slot.PlaceTower(towerPrefab);
        }
    }
}