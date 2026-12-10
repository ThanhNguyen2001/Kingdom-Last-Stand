using UnityEngine;
using KingdomLastStand.Core.Events;

namespace KingdomLastStand.Gameplay.Managers
{
    public class EconomyManager : MonoBehaviour
    {
        [SerializeField]
        private int startingGold = 100;

        [SerializeField]
        private int currentGold;

        public int CurrentGold => currentGold;

        private void Awake()
        {
            currentGold = startingGold;

            GameEvents.OnGoldChanged?.Invoke(currentGold);
        }

        public bool CanAfford(int cost)
        {
            return currentGold >= cost;
        }

        public void AddGold(int amount)
        {
            currentGold += amount;

            Debug.Log($"Gold +{amount} => {currentGold}");

            GameEvents.OnGoldChanged?.Invoke(currentGold);
        }

        public bool SpendGold(int amount)
        {
            if (!CanAfford(amount))
            {
                return false;
            }

            currentGold -= amount;

            Debug.Log($"Gold -{amount} => {currentGold}");

            GameEvents.OnGoldChanged?.Invoke(currentGold);

            return true;
        }
    }
}