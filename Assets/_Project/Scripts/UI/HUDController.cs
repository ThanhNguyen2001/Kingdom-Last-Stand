using KingdomLastStand.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingdomLastStand.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Text goldText;
        [SerializeField] private Text livesText;
        [SerializeField] private Text waveText;

        private void OnEnable()
        {
            EventBus.OnGoldChanged += HandleGoldChanged;
            EventBus.OnLivesChanged += HandleLivesChanged;
            EventBus.OnWaveComplete += HandleWaveComplete;
        }

        private void OnDisable()
        {
            EventBus.OnGoldChanged -= HandleGoldChanged;
            EventBus.OnLivesChanged -= HandleLivesChanged;
            EventBus.OnWaveComplete -= HandleWaveComplete;
        }

        private void HandleGoldChanged(int currentGold)
        {
            if (goldText != null)
            {
                goldText.text = currentGold.ToString();
            }
        }

        private void HandleLivesChanged(int currentLives)
        {
            if (livesText != null)
            {
                livesText.text = currentLives.ToString();
            }
        }

        private void HandleWaveComplete(int waveIndex)
        {
            if (waveText != null)
            {
                waveText.text = "Wave " + (waveIndex + 1).ToString();
            }
        }
    }
}
