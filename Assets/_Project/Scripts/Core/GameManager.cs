using System.Collections;
using KingdomLastStand.Data;
using KingdomLastStand.Enemies;
using KingdomLastStand.Towers;
using KingdomLastStand.UI;
using KingdomLastStand.Waves;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace KingdomLastStand.Core
{
    public class GameManager : Singleton<GameManager>
    {
        [SerializeField] private int startingGold = 150;
        [SerializeField] private int startingLives = 20;
        [SerializeField] private Transform levelContainer;
        [SerializeField] private LevelDataSO levelData;

        private int gold;
        private int lives;
        private Camera mainCamera;
        private LevelController activeLevel;
        private WaveSpawner waveSpawner;
        private AsyncOperationHandle<GameObject> levelHandle;
        private bool hasLevelHandle;

        public int Gold { get { return gold; } }
        public int Lives { get { return lives; } }
        public LevelController ActiveLevel { get { return activeLevel; } }

        protected override void Awake()
        {
            base.Awake();
            if (this != Instance)
            {
                return;
            }

            mainCamera = Camera.main;
        }

        private void OnEnable()
        {
            EventBus.OnEnemyDead += HandleEnemyDead;
            EventBus.OnEnemyReachedCastle += HandleEnemyReachedCastle;
            EventBus.OnLevelWin += HandleLevelWin;
            EventBus.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            EventBus.OnEnemyDead -= HandleEnemyDead;
            EventBus.OnEnemyReachedCastle -= HandleEnemyReachedCastle;
            EventBus.OnLevelWin -= HandleLevelWin;
            EventBus.OnGameOver -= HandleGameOver;

            if (hasLevelHandle)
            {
                Addressables.Release(levelHandle);
                hasLevelHandle = false;
            }
        }

        private void Start()
        {
            gold = levelData != null ? levelData.startingGold : startingGold;
            lives = startingLives;
            EventBus.OnGoldChanged?.Invoke(gold);
            EventBus.OnLivesChanged?.Invoke(lives);
            EventBus.OnCastleHpChanged?.Invoke(lives);

            if (levelData != null)
            {
                LoadLevel(levelData);
            }
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0) && mainCamera != null)
            {
                HandlePointerClick();
            }
        }

        public void LoadLevel(LevelDataSO data)
        {
            levelData = data;
            if (levelData == null)
            {
                Debug.LogError("LevelDataSO is not assigned.");
                return;
            }

            gold = levelData.startingGold > 0 ? levelData.startingGold : startingGold;
            lives = startingLives;
            EventBus.OnGoldChanged?.Invoke(gold);
            EventBus.OnLivesChanged?.Invoke(lives);
            EventBus.OnCastleHpChanged?.Invoke(lives);
            StartCoroutine(LoadLevelRoutine());
        }

        private IEnumerator LoadLevelRoutine()
        {
            string key = string.IsNullOrEmpty(levelData.levelAddressableKey)
                ? "Level_" + levelData.levelNumber.ToString("00")
                : levelData.levelAddressableKey;

            AsyncOperationHandle<GameObject> loadHandle = Addressables.LoadAssetAsync<GameObject>(key);
            yield return loadHandle;

            if (loadHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError("Failed to load level Addressable: " + key);
                yield break;
            }

            levelHandle = loadHandle;
            hasLevelHandle = true;

            Transform parent = levelContainer != null ? levelContainer : transform;
            GameObject levelObject = Instantiate(loadHandle.Result, parent);
            activeLevel = levelObject.GetComponent<LevelController>();

            if (activeLevel == null)
            {
                Debug.LogError("Loaded level prefab does not contain LevelController.");
                yield break;
            }

            waveSpawner = levelObject.GetComponent<WaveSpawner>();
            if (waveSpawner == null)
            {
                waveSpawner = levelObject.AddComponent<WaveSpawner>();
            }

            waveSpawner.Initialize(levelData, activeLevel);
            waveSpawner.StartWaves();
        }

        private void HandlePointerClick()
        {
            Vector2 worldPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);
            if (hit.collider == null)
            {
                return;
            }

            TowerSpot spot = hit.collider.GetComponentInParent<TowerSpot>();
            if (spot == null)
            {
                return;
            }

            TowerBuildUI buildUI = FindAnyObjectByType<TowerBuildUI>();
            if (buildUI != null)
            {
                buildUI.Show(spot);
            }
        }

        public bool SpendGold(int amount)
        {
            if (amount < 0 || gold < amount)
            {
                return false;
            }

            gold -= amount;
            EventBus.OnGoldChanged?.Invoke(gold);
            return true;
        }

        public void AddGold(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            gold += amount;
            EventBus.OnGoldChanged?.Invoke(gold);
        }

        public void TakeCastleDamage(int damage)
        {
            lives = Mathf.Max(0, lives - Mathf.Max(0, damage));
            EventBus.OnLivesChanged?.Invoke(lives);
            EventBus.OnCastleHpChanged?.Invoke(lives);

            if (lives == 0)
            {
                EventBus.OnGameOver?.Invoke();
            }
        }

        private void HandleEnemyDead(EnemyBase enemy)
        {
            if (enemy != null && enemy.EnemyData != null)
            {
                AddGold(enemy.EnemyData.goldReward);
            }
        }

        private void HandleEnemyReachedCastle(EnemyBase enemy)
        {
            if (enemy != null && enemy.EnemyData != null)
            {
                TakeCastleDamage(enemy.EnemyData.castleDamage);
            }
        }

        private void HandleLevelWin()
        {
            if (levelData != null)
            {
                SaveData saveData = SaveSystem.Load();
                saveData.unlockedLevel = Mathf.Max(saveData.unlockedLevel, levelData.levelNumber + 1);
                SaveSystem.Save(saveData);
            }
        }

        private void HandleGameOver()
        {
            if (waveSpawner != null)
            {
                waveSpawner.StopWaves();
            }
        }

        public void RestartLevel()
        {
            if (levelContainer == null)
            {
                return;
            }

            for (int i = levelContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(levelContainer.GetChild(i).gameObject);
            }

            if (levelData != null)
            {
                LoadLevel(levelData);
            }
        }

        public void SellTower(TowerSpot spot)
        {
            if (spot == null || spot.Tower == null || spot.Tower.TowerData == null)
            {
                return;
            }

            int sellValue = Mathf.RoundToInt(spot.Tower.TowerData.buildCost * 0.6f);
            if (spot.Sell())
            {
                AddGold(sellValue);
            }
        }
    }
}
