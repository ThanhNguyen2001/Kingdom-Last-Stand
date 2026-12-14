#if UNITY_EDITOR
using System.Collections.Generic;
using KingdomLastStand.Core;
using KingdomLastStand.Gameplay.Buffs;
using KingdomLastStand.Gameplay.Castles;
using KingdomLastStand.Gameplay.Data;
using KingdomLastStand.Gameplay.Enemies;
using KingdomLastStand.Gameplay.Managers;
using KingdomLastStand.Gameplay.Pooling;
using KingdomLastStand.Gameplay.Towers;
using KingdomLastStand.Gameplay.Waves;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KingdomLastStand.Editor
{
    public static class HierarchySetupTool
    {
        private const string ProjectScenesFolder = "Assets/_Project/Scenes";
        private const string LevelScenePath = ProjectScenesFolder + "/Level01.unity";
        private const string BootstrapScenePath = ProjectScenesFolder + "/Bootstrap.unity";

        [MenuItem("Kingdom Last Stand/Setup/Create Bootstrap Hierarchy")]
        private static void CreateBootstrapHierarchy()
        {
            Scene scene = OpenOrCreateScene(BootstrapScenePath);
            RemoveGeneratedRoot(scene, "GeneratedBootstrap");

            GameObject root = new GameObject("GeneratedBootstrap");

            GameObject manager = new GameObject("GameManager");
            manager.transform.SetParent(root.transform);
            GameManager gameManager = manager.AddComponent<GameManager>();
            SerializedObject gameManagerSerialized = new SerializedObject(gameManager);
            gameManagerSerialized.FindProperty("levelIndex").intValue = 0;
            gameManagerSerialized.FindProperty("unlockNextLevelOnVictory").boolValue = true;
            gameManagerSerialized.ApplyModifiedProperties();

            GameObject loader = new GameObject("SceneLoader");
            loader.transform.SetParent(root.transform);
            loader.AddComponent<SceneLoader>();

            SaveScene(scene, BootstrapScenePath);
            Selection.activeGameObject = root;
            Debug.Log("Created Bootstrap hierarchy.");
        }

        [MenuItem("Kingdom Last Stand/Setup/Create Level01 Hierarchy")]
        private static void CreateLevelHierarchy()
        {
            Scene scene = OpenOrCreateScene(LevelScenePath);
            RemoveGeneratedRoot(scene, "GeneratedLevel01");

            GameObject root = new GameObject("GeneratedLevel01");

            CreateCamera(root.transform);
            GameObject managers = CreateManagers(root.transform);

            Transform[] waypoints = CreatePath(root.transform);
            Transform spawnPoint = CreateSpawnPoint(root.transform);

            Castle castle = CreateCastle(root.transform);
            TowerSlot[] slots = CreateTowerSlots(root.transform);

            WaveManager waveManager = managers.GetComponentInChildren<WaveManager>();
            ConfigureWaveManager(waveManager, waypoints, spawnPoint);

            CreateCanvas(root.transform, managers.GetComponentInChildren<EconomyManager>(), waveManager);

            CreateEventSystem(root.transform);

            SaveScene(scene, LevelScenePath);
            Selection.activeGameObject = root;
            EditorGUIUtility.PingObject(root);
            Debug.Log("Created Level01 hierarchy using Unity primitive sprites.");
        }

        [MenuItem("Kingdom Last Stand/Setup/Create Complete Demo")]
        private static void CreateCompleteDemo()
        {
            CreateBootstrapHierarchy();
            CreateLevelHierarchy();

            EditorSceneManager.OpenScene(BootstrapScenePath);
            EditorUtility.DisplayDialog(
                "Demo Hierarchy Created",
                "Bootstrap and Level01 hierarchies were created. Open Level01 in Build Profiles or Play Bootstrap to test the demo.",
                "OK");
        }

        private static Scene OpenOrCreateScene(string path)
        {
            if (System.IO.File.Exists(path))
            {
                return EditorSceneManager.OpenScene(path);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            System.IO.Directory.CreateDirectory(ProjectScenesFolder);
            EditorSceneManager.SaveScene(scene, path);
            return scene;
        }

        private static void SaveScene(Scene scene, string path)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            AssetDatabase.SaveAssets();
        }

        private static void RemoveGeneratedRoot(Scene scene, string rootName)
        {
            foreach (GameObject gameObject in scene.GetRootGameObjects())
            {
                if (gameObject.name == rootName)
                {
                    Object.DestroyImmediate(gameObject);
                }
            }
        }

        private static GameObject CreateManagers(Transform parent)
        {
            GameObject managers = new GameObject("Managers");
            managers.transform.SetParent(parent);

            managers.AddComponent<PoolManager>();
            managers.AddComponent<EnemyManager>();
            managers.AddComponent<EconomyManager>();
            managers.AddComponent<ProgressionManager>();

            GameObject towerBuilder = new GameObject("TowerBuilder");
            towerBuilder.transform.SetParent(managers.transform);
            towerBuilder.AddComponent<TowerBuilder>();

            GameObject waveManagerObject = new GameObject("WaveManager");
            waveManagerObject.transform.SetParent(managers.transform);
            waveManagerObject.AddComponent<WaveManager>();

            GameObject gameManagerObject = new GameObject("GameManager");
            gameManagerObject.transform.SetParent(managers.transform);
            GameManager gameManager = gameManagerObject.AddComponent<GameManager>();

            SerializedObject serialized = new SerializedObject(gameManager);
            serialized.FindProperty("levelIndex").intValue = 0;
            serialized.FindProperty("unlockNextLevelOnVictory").boolValue = true;
            serialized.ApplyModifiedProperties();

            return managers;
        }

        private static void CreateCamera(Transform parent)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.transform.SetParent(parent);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            cameraObject.tag = "MainCamera";

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.10f, 0.14f);
            cameraObject.AddComponent<AudioListener>();
        }

        private static Transform[] CreatePath(Transform parent)
        {
            GameObject path = new GameObject("PathManager");
            path.transform.SetParent(parent);
            PathManager pathManager = path.AddComponent<PathManager>();

            Vector3[] positions =
            {
                new Vector3(-8f, 0f, 0f),
                new Vector3(-4f, 1f, 0f),
                new Vector3(0f, -1f, 0f),
                new Vector3(4f, 1f, 0f),
                new Vector3(8f, 0f, 0f)
            };

            Transform[] waypoints = new Transform[positions.Length];

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject waypoint = new GameObject($"Waypoint_{i + 1}");
                waypoint.transform.SetParent(path.transform);
                waypoint.transform.position = positions[i];
                waypoints[i] = waypoint.transform;

                SpriteRenderer marker = waypoint.AddComponent<SpriteRenderer>();
                marker.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("Sprites/Square.psd");
                marker.color = new Color(1f, 1f, 1f, 0.2f);
                waypoint.transform.localScale = Vector3.one * 0.25f;
            }

            SerializedObject serialized = new SerializedObject(pathManager);
            SerializedProperty array = serialized.FindProperty("waypoints");
            array.arraySize = waypoints.Length;

            for (int i = 0; i < waypoints.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = waypoints[i];
            }

            serialized.ApplyModifiedProperties();
            return waypoints;
        }

        private static Transform CreateSpawnPoint(Transform parent)
        {
            GameObject spawnPoint = new GameObject("EnemySpawnPoint");
            spawnPoint.transform.SetParent(parent);
            spawnPoint.transform.position = new Vector3(-8f, 0f, 0f);

            SpriteRenderer sprite = spawnPoint.AddComponent<SpriteRenderer>();
            sprite.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("Sprites/Circle.psd");
            sprite.color = Color.red;
            return spawnPoint.transform;
        }

        private static Castle CreateCastle(Transform parent)
        {
            GameObject castleObject = new GameObject("Castle");
            castleObject.transform.SetParent(parent);
            castleObject.transform.position = new Vector3(8f, 0f, 0f);

            SpriteRenderer sprite = castleObject.AddComponent<SpriteRenderer>();
            sprite.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("Sprites/Square.psd");
            sprite.color = new Color(0.2f, 0.5f, 1f);
            castleObject.transform.localScale = new Vector3(1.4f, 1.4f, 1f);

            Health health = castleObject.AddComponent<Health>();
            SerializedObject healthSerialized = new SerializedObject(health);
            healthSerialized.FindProperty("maxHealth").floatValue = 100f;
            healthSerialized.ApplyModifiedProperties();

            return castleObject.AddComponent<Castle>();
        }

        private static TowerSlot[] CreateTowerSlots(Transform parent)
        {
            Vector3[] positions =
            {
                new Vector3(-3f, 3f, 0f),
                new Vector3(0f, 3f, 0f),
                new Vector3(3f, 3f, 0f),
                new Vector3(-3f, -3f, 0f)
            };

            TowerSlot[] slots = new TowerSlot[positions.Length];

            BaseTower archer = LoadPrefab<BaseTower>("Assets/_Project/Prefabs/Towers/ArcherTower.prefab");
            BaseTower cannon = LoadPrefab<BaseTower>("Assets/_Project/Prefabs/Towers/CannonTower.prefab");
            BaseTower ice = LoadPrefab<BaseTower>("Assets/_Project/Prefabs/Towers/IceTower.prefab");
            BaseTower lightning = LoadPrefab<BaseTower>("Assets/_Project/Prefabs/Towers/LightningTower.prefab");
            BaseTower[] prefabs = { archer, cannon, ice, lightning };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject slotObject = new GameObject($"TowerSlot_{i + 1}");
                slotObject.transform.SetParent(parent);
                slotObject.transform.position = positions[i];

                SpriteRenderer sprite = slotObject.AddComponent<SpriteRenderer>();
                sprite.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("Sprites/Square.psd");
                sprite.color = new Color(0.7f, 0.7f, 0.7f, 0.45f);

                BoxCollider2D collider = slotObject.AddComponent<BoxCollider2D>();
                collider.size = Vector2.one;

                TowerSlot slot = slotObject.AddComponent<TowerSlot>();

                if (prefabs[i] != null)
                {
                    SerializedObject serialized = new SerializedObject(slot);
                    serialized.FindProperty("towerPrefab").objectReferenceValue = prefabs[i];
                    serialized.ApplyModifiedProperties();
                }

                slots[i] = slot;
            }

            return slots;
        }

        private static void ConfigureWaveManager(WaveManager waveManager, Transform[] waypoints, Transform spawnPoint)
        {
            if (waveManager == null)
            {
                return;
            }

            PathManager pathManager = Object.FindFirstObjectByType<PathManager>();
            WaveData[] waves = FindWaveAssets();

            SerializedObject serialized = new SerializedObject(waveManager);
            serialized.FindProperty("startOnAwake").boolValue = false;
            serialized.FindProperty("spawnPoint").objectReferenceValue = spawnPoint;
            serialized.FindProperty("pathManager").objectReferenceValue = pathManager;

            SerializedProperty waveArray = serialized.FindProperty("waves");
            waveArray.arraySize = waves.Length;

            for (int i = 0; i < waves.Length; i++)
            {
                waveArray.GetArrayElementAtIndex(i).objectReferenceValue = waves[i];
            }

            serialized.ApplyModifiedProperties();
        }

        private static WaveData[] FindWaveAssets()
        {
            List<WaveData> waves = new List<WaveData>();

            string[] guids = AssetDatabase.FindAssets("t:WaveData", new[] { "Assets/_Project/ScriptableObjects/WaveData" });

            foreach (string guid in guids)
            {
                WaveData wave = AssetDatabase.LoadAssetAtPath<WaveData>(AssetDatabase.GUIDToAssetPath(guid));

                if (wave != null)
                {
                    waves.Add(wave);
                }
            }

            waves.Sort((a, b) => a.name.CompareTo(b.name));
            return waves.ToArray();
        }

        private static T LoadPrefab<T>(string path) where T : Component
        {
            return AssetDatabase.LoadAssetAtPath<T>(path);
        }

        private static void CreateCanvas(Transform parent, EconomyManager economy, WaveManager waveManager)
        {
            GameObject canvasObject = new GameObject("Canvas");
            canvasObject.transform.SetParent(parent);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject goldObject = CreateTMPText(canvasObject.transform, "GoldView", "Gold: 0", new Vector2(-850f, 470f));
            Component goldView = AddComponentByTypeName(goldObject, "KingdomLastStand.UI.HUD.GoldView, KingdomLastStand.UI");

            if (goldView != null)
            {
                Component goldText = goldObject.GetComponent(GetTypeByName("TMPro.TextMeshProUGUI, Unity.TextMeshPro"));
                SerializedObject goldSerialized = new SerializedObject(goldView);
                goldSerialized.FindProperty("goldText").objectReferenceValue = goldText;
                goldSerialized.ApplyModifiedProperties();
            }

            GameObject waveObject = CreateTMPText(canvasObject.transform, "WaveView", "Wave 1/0", new Vector2(0f, 470f));
            Component waveView = AddComponentByTypeName(waveObject, "KingdomLastStand.UI.HUD.WaveView, KingdomLastStand.UI");

            if (waveView != null)
            {
                Component waveText = waveObject.GetComponent(GetTypeByName("TMPro.TextMeshProUGUI, Unity.TextMeshPro"));
                SerializedObject waveSerialized = new SerializedObject(waveView);
                waveSerialized.FindProperty("waveText").objectReferenceValue = waveText;
                waveSerialized.FindProperty("waveManager").objectReferenceValue = waveManager;
                waveSerialized.ApplyModifiedProperties();
            }

            CreateStartWaveButton(canvasObject.transform, waveManager);
        }

        private static GameObject CreateTMPText(Transform parent, string name, string text, Vector2 anchoredPosition)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent);

            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(400f, 60f);

            System.Type tmpType = GetTypeByName("TMPro.TextMeshProUGUI, Unity.TextMeshPro");

            if (tmpType != null)
            {
                Component tmp = textObject.AddComponent(tmpType);
                System.Reflection.PropertyInfo textProperty = tmpType.GetProperty("text");
                textProperty?.SetValue(tmp, text);

                System.Reflection.PropertyInfo fontSizeProperty = tmpType.GetProperty("fontSize");
                fontSizeProperty?.SetValue(tmp, 36f);
            }
            else
            {
                UnityEngine.UI.Text fallback = textObject.AddComponent<UnityEngine.UI.Text>();
                fallback.text = text;
                fallback.fontSize = 36;
                fallback.alignment = TextAnchor.MiddleCenter;
            }

            return textObject;
        }

        private static void CreateStartWaveButton(Transform parent, WaveManager waveManager)
        {
            GameObject buttonObject = new GameObject("StartWaveButton");
            buttonObject.transform.SetParent(parent);

            RectTransform rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -430f);
            rect.sizeDelta = new Vector2(320f, 80f);

            Image image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.15f, 0.35f, 0.15f);
            buttonObject.AddComponent<Button>();

            Component waveStartButton = AddComponentByTypeName(buttonObject, "KingdomLastStand.UI.HUD.WaveStartButton, KingdomLastStand.UI");

            if (waveStartButton != null)
            {
                SerializedObject serialized = new SerializedObject(waveStartButton);
                serialized.FindProperty("waveManager").objectReferenceValue = waveManager;
                serialized.ApplyModifiedProperties();
            }

            GameObject label = CreateTMPText(buttonObject.transform, "Text", "Start Wave", Vector2.zero);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.sizeDelta = rect.sizeDelta;
        }

        private static System.Type GetTypeByName(string typeName)
        {
            return System.Type.GetType(typeName);
        }

        private static Component AddComponentByTypeName(GameObject target, string typeName)
        {
            System.Type type = GetTypeByName(typeName);

            if (type == null || !typeof(Component).IsAssignableFrom(type))
            {
                Debug.LogWarning($"Could not add component type '{typeName}'. Make sure its assembly is compiled.");
                return null;
            }

            return target.AddComponent(type);
        }

        private static void CreateEventSystem(Transform parent)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.transform.SetParent(parent);
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}
#endif
