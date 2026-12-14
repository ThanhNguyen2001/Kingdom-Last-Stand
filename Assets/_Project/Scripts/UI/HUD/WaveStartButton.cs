using KingdomLastStand.Gameplay.Waves;
using UnityEngine;
using UnityEngine.UI;

namespace KingdomLastStand.UI.HUD
{
    [RequireComponent(typeof(Button))]
    public class WaveStartButton : MonoBehaviour
    {
        [SerializeField] private WaveManager waveManager;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            if (button != null)
            {
                button.onClick.AddListener(StartLevel);
            }
        }

        private void OnDisable()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(StartLevel);
            }
        }

        public void StartLevel()
        {
            if (waveManager == null)
            {
                waveManager = FindFirstObjectByType<WaveManager>();
            }

            waveManager?.StartLevel();
        }
    }
}
