using KingdomLastStand.Core.SaveSystem;
using KingdomLastStand.Gameplay.Data;
using UnityEngine;

namespace KingdomLastStand.Gameplay.Managers
{
    public class ProgressionManager : MonoBehaviour
    {
        public SaveManager Save { get; private set; }

        private void Awake()
        {
            Save = SaveManager.GetOrCreate();
        }

        public bool IsLevelUnlocked(int levelIndex)
        {
            Save ??= SaveManager.GetOrCreate();
            return Save != null && Save.IsLevelUnlocked(levelIndex);
        }

        public bool UnlockLevelAfterCompletion(int completedLevelIndex)
        {
            Save ??= SaveManager.GetOrCreate();
            return Save != null && Save.UnlockNextLevel(completedLevelIndex);
        }

        public bool IsTowerUnlocked(TowerData towerData)
        {
            if (towerData == null)
            {
                return false;
            }

            if (towerData.UnlockedByDefault)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(towerData.TowerId))
            {
                return false;
            }

            Save ??= SaveManager.GetOrCreate();
            return Save != null && Save.IsTowerUnlocked(towerData.TowerId);
        }

        public bool UnlockTower(TowerData towerData)
        {
            if (towerData == null || string.IsNullOrWhiteSpace(towerData.TowerId))
            {
                return false;
            }

            Save ??= SaveManager.GetOrCreate();
            return Save != null && Save.UnlockTower(towerData.TowerId);
        }
    }
}
