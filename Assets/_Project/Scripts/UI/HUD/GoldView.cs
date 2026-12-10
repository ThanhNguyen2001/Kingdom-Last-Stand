using TMPro;
using UnityEngine;
using KingdomLastStand.Core.Events;

namespace KingdomLastStand.UI.HUD
{
    public class GoldView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text goldText;

        private void OnEnable()
        {
            GameEvents.OnGoldChanged += UpdateGold;
        }

        private void OnDisable()
        {
            GameEvents.OnGoldChanged -= UpdateGold;
        }

        private void UpdateGold(int gold)
        {
            goldText.text = $"Gold: {gold}";
        }
    }
}