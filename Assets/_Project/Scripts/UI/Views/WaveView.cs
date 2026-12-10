using TMPro;
using UnityEngine;
using KingdomLastStand.Waves;

namespace KingdomLastStand.UI
{
    public class WaveView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text waveText;

        [SerializeField]
        private WaveManager waveManager;

        private void Update()
        {
            waveText.text =
                $"Wave {waveManager.CurrentWave}/{waveManager.TotalWaves}";
        }
    }
}