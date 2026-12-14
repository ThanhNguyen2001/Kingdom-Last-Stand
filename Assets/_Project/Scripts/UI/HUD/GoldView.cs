using TMPro;
using UnityEngine;
using KingdomLastStand.Core.Events;
using KingdomLastStand.Gameplay.Managers;

namespace KingdomLastStand.UI.HUD
{
    public class GoldView : MonoBehaviour
    {
        [SerializeField] private TMP_Text goldText;

        private void OnEnable()
        {
            GameEvents.OnGoldChanged += UpdateGold;

            EconomyManager economy = FindFirstObjectByType<EconomyManager>();

            if (economy != null)
            {
                UpdateGold(economy.CurrentGold);
            }
        }

        private void OnDisable()
        {
            GameEvents.OnGoldChanged -= UpdateGold;
        }

        private void UpdateGold(int gold)
        {
            if (goldText != null)
            {
                goldText.text = $"Gold: {gold}";
            }
        }
    }
}