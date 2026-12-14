using TMPro;
using UnityEngine;
using KingdomLastStand.Gameplay.Waves;

namespace KingdomLastStand.UI.HUD
{
    public class WaveView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text waveText;

        [SerializeField]
        private WaveManager waveManager;

        private void Update()
        {
            if (waveText != null && waveManager != null)
            {
                waveText.text = $"Wave {waveManager.CurrentWave}/{waveManager.TotalWaves}";
            }
        }
    }
}