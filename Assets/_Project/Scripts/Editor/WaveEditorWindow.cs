#if UNITY_EDITOR
using KingdomLastStand.Data;
using UnityEditor;
using UnityEngine;

namespace KingdomLastStand.Editor
{
    public class WaveEditorWindow : EditorWindow
    {
        private LevelDataSO selectedLevel;

        [MenuItem("Tools/Kingdom Last Stand/Wave Editor")]
        private static void OpenWindow()
        {
            GetWindow<WaveEditorWindow>("KLS Wave Editor");
        }

        private void OnGUI()
        {
            selectedLevel = (LevelDataSO)EditorGUILayout.ObjectField("Level Data", selectedLevel, typeof(LevelDataSO), false);

            if (selectedLevel == null)
            {
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Level " + selectedLevel.levelNumber, EditorStyles.boldLabel);

            int totalEnemies = 0;
            int totalGold = 0;

            if (selectedLevel.waves != null)
            {
                for (int waveIndex = 0; waveIndex < selectedLevel.waves.Count; waveIndex++)
                {
                    WaveInfo wave = selectedLevel.waves[waveIndex];
                    int waveEnemies = 0;
                    int waveGold = 0;

                    if (wave.groups != null)
                    {
                        for (int groupIndex = 0; groupIndex < wave.groups.Count; groupIndex++)
                        {
                            EnemyGroup group = wave.groups[groupIndex];
                            int count = Mathf.Max(0, group.count);
                            waveEnemies += count;

                            if (group.enemyData != null)
                            {
                                waveGold += count * group.enemyData.goldReward;
                            }
                        }
                    }

                    totalEnemies += waveEnemies;
                    totalGold += waveGold;
                    EditorGUILayout.LabelField("Wave " + (waveIndex + 1) + ": " + waveEnemies + " enemies", "Gold: " + waveGold);
                }
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Total enemies", totalEnemies.ToString());
            EditorGUILayout.LabelField("Total enemy gold", totalGold.ToString());
        }

        [MenuItem("Tools/Kingdom Last Stand/Select Level Data")]
        private static void PingSelection()
        {
            if (Selection.activeObject is LevelDataSO levelData)
            {
                OpenWindow();
            }
        }
    }
}
#endif
