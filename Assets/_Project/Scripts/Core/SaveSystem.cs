using System.IO;
using UnityEngine;

namespace KingdomLastStand.Core
{
    public static class SaveSystem
    {
        private static string SaveFilePath
        {
            get { return Application.persistentDataPath + "/savegame.json"; }
        }

        public static void Save(SaveData data)
        {
            SaveData saveData = data ?? new SaveData();
            string json = JsonUtility.ToJson(saveData, true);

            try
            {
                File.WriteAllText(SaveFilePath, json);
            }
            catch (System.Exception exception)
            {
                Debug.LogError("Failed to save game data: " + exception.Message);
            }
        }

        public static SaveData Load()
        {
            if (!File.Exists(SaveFilePath))
            {
                return new SaveData();
            }

            try
            {
                string json = File.ReadAllText(SaveFilePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);

                if (data == null)
                {
                    return new SaveData();
                }

                if (data.unlockedTowerIDs == null)
                {
                    data.unlockedTowerIDs = new System.Collections.Generic.List<string>
                    {
                        "Tower_Archer",
                        "Tower_Cannon"
                    };
                }

                return data;
            }
            catch (System.Exception exception)
            {
                Debug.LogError("Failed to load game data: " + exception.Message);
                return new SaveData();
            }
        }

        public static bool DeleteSave()
        {
            if (!File.Exists(SaveFilePath))
            {
                return false;
            }

            try
            {
                File.Delete(SaveFilePath);
                return true;
            }
            catch (System.Exception exception)
            {
                Debug.LogError("Failed to delete game data: " + exception.Message);
                return false;
            }
        }
    }
}
