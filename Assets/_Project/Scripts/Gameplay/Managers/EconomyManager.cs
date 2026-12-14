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
            currentGold = Mathf.Max(0, startingGold);
            GameEvents.OnGoldChanged?.Invoke(currentGold);
        }

        public bool CanAfford(int cost)
        {
            return cost >= 0 && currentGold >= cost;
        }

        public void AddGold(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            currentGold = Mathf.Max(0, currentGold + amount);
            Debug.Log($"Gold +{amount} => {currentGold}");
            GameEvents.OnGoldChanged?.Invoke(currentGold);
        }

        public bool SpendGold(int amount)
        {
            if (amount < 0 || !CanAfford(amount))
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