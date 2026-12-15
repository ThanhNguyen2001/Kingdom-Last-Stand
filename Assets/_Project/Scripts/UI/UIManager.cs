using KingdomLastStand.Core;
using KingdomLastStand.Waves;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KingdomLastStand.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI castleHpText;
        [SerializeField] private TextMeshProUGUI waveText;
        [SerializeField] private Button startWaveButton;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject gameOverPanel;

        private void Awake()
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(false);
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }

            if (startWaveButton != null)
            {
                startWaveButton.onClick.AddListener(OnStartWaveClicked);
            }
        }

        private void OnEnable()
        {
            EventBus.OnGoldChanged += HandleGoldChanged;
            EventBus.OnCastleHpChanged += HandleCastleHpChanged;
            EventBus.OnWaveChanged += HandleWaveChanged;
            EventBus.OnLevelWin += HandleLevelWin;
            EventBus.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            EventBus.OnGoldChanged -= HandleGoldChanged;
            EventBus.OnCastleHpChanged -= HandleCastleHpChanged;
            EventBus.OnWaveChanged -= HandleWaveChanged;
            EventBus.OnLevelWin -= HandleLevelWin;
            EventBus.OnGameOver -= HandleGameOver;
        }

        private void OnDestroy()
        {
            if (startWaveButton != null)
            {
                startWaveButton.onClick.RemoveListener(OnStartWaveClicked);
            }
        }

        private void OnStartWaveClicked()
        {
            WaveSpawner waveSpawner = FindAnyObjectByType<WaveSpawner>();
            if (waveSpawner != null)
            {
                waveSpawner.StartWaves();
            }

            if (startWaveButton != null)
            {
                startWaveButton.gameObject.SetActive(false);
            }
        }

        private void HandleGoldChanged(int currentGold)
        {
            if (goldText != null)
            {
                goldText.text = currentGold.ToString();
            }
        }

        private void HandleCastleHpChanged(int currentCastleHp)
        {
            if (castleHpText != null)
            {
                castleHpText.text = currentCastleHp.ToString();
            }
        }

        private void HandleWaveChanged(int currentWave)
        {
            if (waveText != null)
            {
                waveText.text = currentWave.ToString();
            }
        }

        private void HandleLevelWin()
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }

            if (startWaveButton != null)
            {
                startWaveButton.gameObject.SetActive(false);
            }
        }

        private void HandleGameOver()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            if (victoryPanel != null)
            {
                victoryPanel.SetActive(false);
            }

            if (startWaveButton != null)
            {
                startWaveButton.gameObject.SetActive(false);
            }
        }
    }
}
