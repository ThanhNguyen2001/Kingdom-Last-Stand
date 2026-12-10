using TMPro;
using UnityEngine;
using KingdomLastStand.Events;

namespace KingdomLastStand.UI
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
            goldText.text =
                $"Gold: {gold}";
        }
    }
}