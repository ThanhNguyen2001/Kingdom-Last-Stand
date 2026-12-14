#if UNITY_EDITOR
using KingdomLastStand.Core.SaveSystem;
using KingdomLastStand.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace KingdomLastStand.Editor
{
    public static class KingdomLastStandMenu
    {
        [MenuItem("Kingdom Last Stand/Progression/Reset Save")]
        private static void ResetSave()
        {
            if (!EditorUtility.DisplayDialog("Reset Progression", "Delete all saved level and tower progression?", "Reset", "Cancel"))
            {
                return;
            }

            SaveManager saveManager = SaveManager.GetOrCreate();
            saveManager.ResetSave();
            Debug.Log("Kingdom Last Stand progression reset.");
        }

        [MenuItem("Kingdom Last Stand/Progression/Unlock All Towers")]
        private static void UnlockAllTowers()
        {
            string[] guids = AssetDatabase.FindAssets("t:TowerData", new[] { "Assets/_Project/ScriptableObjects/TowerData" });
            SaveManager saveManager = SaveManager.GetOrCreate();

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TowerData tower = AssetDatabase.LoadAssetAtPath<TowerData>(path);

                if (tower != null && !string.IsNullOrWhiteSpace(tower.TowerId))
                {
                    saveManager.UnlockTower(tower.TowerId);
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Unlocked all configured towers.");
        }

        [MenuItem("Kingdom Last Stand/Open Persistent Save Folder")]
        private static void OpenSaveFolder()
        {
            EditorUtility.RevealInFinder(Application.persistentDataPath);
        }

        [MenuItem("Kingdom Last Stand/Validation/Validate Gameplay Assets")]
        private static void ValidateAssets()
        {
            int issueCount = 0;

            string[] towerGuids = AssetDatabase.FindAssets("t:TowerData", new[] { "Assets/_Project/ScriptableObjects" });

            foreach (string guid in towerGuids)
            {
                TowerData tower = AssetDatabase.LoadAssetAtPath<TowerData>(AssetDatabase.GUIDToAssetPath(guid));

                if (tower == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(tower.TowerId))
                {
                    Debug.LogWarning($"TowerData '{tower.name}' has no TowerId.", tower);
                    issueCount++;
                }

                if (tower.Levels == null || tower.Levels.Count == 0)
                {
                    Debug.LogWarning($"TowerData '{tower.name}' has no levels.", tower);
                    issueCount++;
                }
            }

            string[] enemyGuids = AssetDatabase.FindAssets("t:EnemyData", new[] { "Assets/_Project/ScriptableObjects" });

            foreach (string guid in enemyGuids)
            {
                EnemyData enemy = AssetDatabase.LoadAssetAtPath<EnemyData>(AssetDatabase.GUIDToAssetPath(guid));

                if (enemy == null)
                {
                    continue;
                }

                if (enemy.Prefab == null)
                {
                    Debug.LogWarning($"EnemyData '{enemy.name}' has no prefab.", enemy);
                    issueCount++;
                }

                if (enemy.MaxHealth <= 0f)
                {
                    Debug.LogWarning($"EnemyData '{enemy.name}' has invalid MaxHealth.", enemy);
                    issueCount++;
                }
            }

            Debug.Log(issueCount == 0
                ? "Gameplay asset validation passed."
                : $"Gameplay asset validation found {issueCount} issue(s).");
        }
    }
}
#endif
