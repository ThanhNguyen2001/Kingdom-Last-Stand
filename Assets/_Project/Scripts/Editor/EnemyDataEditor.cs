#if UNITY_EDITOR
using KingdomLastStand.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace KingdomLastStand.Editor
{
    [CustomEditor(typeof(EnemyData))]
    public class EnemyDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawDefaultInspector();

            EnemyData enemy = (EnemyData)target;

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Enemy Validation", EditorStyles.boldLabel);

            if (enemy.Prefab == null)
            {
                EditorGUILayout.HelpBox("Prefab is required.", MessageType.Error);
            }

            if (enemy.MaxHealth <= 0f)
            {
                EditorGUILayout.HelpBox("MaxHealth must be greater than zero.", MessageType.Error);
            }

            if (enemy.MoveSpeed <= 0f)
            {
                EditorGUILayout.HelpBox("MoveSpeed must be greater than zero.", MessageType.Warning);
            }

            if (enemy.IsBoss)
            {
                EditorGUILayout.HelpBox($"Boss profile: {enemy.MaxHealth} HP, {enemy.CastleDamage} castle damage.", MessageType.Info);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
