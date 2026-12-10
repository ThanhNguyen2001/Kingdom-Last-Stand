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
            waveText.text = $"Wave {waveManager.CurrentWave}/{waveManager.TotalWaves}";
        }
    }
}