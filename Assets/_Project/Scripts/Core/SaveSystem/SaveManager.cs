using System;
using System.IO;
using KingdomLastStand.Core.Events;
using UnityEngine;

namespace KingdomLastStand.Core.SaveSystem
{
    public class SaveManager : Singleton<SaveManager>
    {
        private const string SaveFileName = "progress.save.json";

        [SerializeField]
        private bool createRuntimeIfMissing = true;

        private SaveData data;

        public SaveData Data => data ?? (data = CreateDefaultData());

        public static SaveManager GetOrCreate()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject saveObject = new GameObject("SaveManager");
            return saveObject.AddComponent<SaveManager>();
        }

        protected override void Awake()
        {
            base.Awake();

            if (Instance != this)
            {
                return;
            }

            Load();
        }

        public bool IsLevelUnlocked(int levelIndex)
        {
            return levelIndex >= 0 && levelIndex <= Data.highestUnlockedLevelIndex;
        }

        public bool UnlockNextLevel(int completedLevelIndex)
        {
            int nextLevelIndex = Math.Max(0, completedLevelIndex + 1);

            if (nextLevelIndex <= Data.highestUnlockedLevelIndex)
            {
                return false;
            }

            Data.highestUnlockedLevelIndex = nextLevelIndex;
            Save();
            GameEvents.OnLevelUnlocked?.Invoke(nextLevelIndex);
            GameEvents.OnProgressionChanged?.Invoke();
            return true;
        }

        public bool UnlockTower(string towerId)
        {
            if (string.IsNullOrWhiteSpace(towerId))
            {
                Debug.LogWarning("Cannot unlock tower with an empty TowerId.");
                return false;
            }

            if (Data.unlockedTowerIds.Contains(towerId))
            {
                return false;
            }

            Data.unlockedTowerIds.Add(towerId);
            Save();
            GameEvents.OnTowerUnlocked?.Invoke(towerId);
            GameEvents.OnProgressionChanged?.Invoke();
            return true;
        }

        public bool IsTowerUnlocked(string towerId)
        {
            return !string.IsNullOrWhiteSpace(towerId)
                && Data.unlockedTowerIds.Contains(towerId);
        }

        public void Save()
        {
            try
            {
                string directory = Application.persistentDataPath;

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonUtility.ToJson(Data, true);
                File.WriteAllText(GetSavePath(), json);
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not save progression: {exception.Message}");
            }
        }

        public void Load()
        {
            string path = GetSavePath();

            if (!File.Exists(path))
            {
                data = CreateDefaultData();
                Save();
                return;
            }

            try
            {
                string json = File.ReadAllText(path);

                if (string.IsNullOrWhiteSpace(json))
                {
                    data = CreateDefaultData();
                    return;
                }

                SaveData loaded = JsonUtility.FromJson<SaveData>(json);

                if (loaded == null)
                {
                    data = CreateDefaultData();
                    return;
                }

                loaded.highestUnlockedLevelIndex = Mathf.Max(0, loaded.highestUnlockedLevelIndex);

                if (loaded.unlockedTowerIds == null)
                {
                    loaded.unlockedTowerIds = new System.Collections.Generic.List<string>();
                }

                data = loaded;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not load progression: {exception.Message}");
                data = CreateDefaultData();
            }
        }

        public void ResetSave()
        {
            data = CreateDefaultData();
            Save();
            GameEvents.OnProgressionChanged?.Invoke();
        }

        private SaveData CreateDefaultData()
        {
            return new SaveData
            {
                version = 1,
                highestUnlockedLevelIndex = 0,
                unlockedTowerIds = new System.Collections.Generic.List<string>()
            };
        }

        private string GetSavePath()
        {
            return Path.Combine(Application.persistentDataPath, SaveFileName);
        }
    }
}
