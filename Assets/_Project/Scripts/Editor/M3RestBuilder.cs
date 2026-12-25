using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>M3-07 and M5-02: grey-box rest village, Bà Lang's stall and their data assets.</summary>
    public static class M3RestBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/LangNghi.unity";
        private const string RestDir = "Assets/_Project/Data/Rest";
        private const string ShopDir = "Assets/_Project/Data/Shop";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string InputActionsPath = "Assets/_Project/Input/HacHoControls.inputactions";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string DifficultyConfigPath = "Assets/_Project/Data/Difficulty/DifficultyConfig.asset";
        private const float EntryHalfWidth = 1.5f;
        private const int GroundLayer = 6;
        private const int FighterLayer = 7;

        [MenuItem("HacHo/M3/Dựng scene Làng nghỉ")]
        public static void BuildRestScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var sprite = Load<Sprite>(WhiteSpritePath);
            var move = Load<MovementConfig>(MovementConfigPath);
            if (move == null)
            {
                Debug.LogError("M3RestBuilder: build Man1_HaDe first (TruongMovementConfig is missing).");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            var camera = cameraGo.AddComponent<Camera>();
            cameraGo.AddComponent<AudioListener>();
            cameraGo.AddComponent<UniversalAdditionalCameraData>();
            camera.orthographic = true;
            camera.orthographicSize = 6.75f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = DongHoPalette.TrangDiep;
            cameraGo.transform.position = new Vector3(0f, 4.25f, -10f);

            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;

            new GameObject("SaveService").AddComponent<SaveService>();
            GameObject truong = BuildTruong(sprite, move, new Vector2(-1.5f, 0f));
            cameraGo.AddComponent<StageCameraController>().Configure(truong.transform, 4.25f, 0f, 0f);

            BuildInto(null, 0f);

            EditorSceneManager.MarkSceneDirty(scene);
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddScenesToBuildSettings();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Village content (about 24 units wide around originX) without player, camera or SaveService.</summary>
        public static GameObject BuildInto(Transform parent, float originX, float groundY = 0f)
        {
            var village = EnsureAsset<RestVillageConfig>(RestDir, "RestVillageConfig");
            var moves = EnsureAsset<GrappleMoveCatalog>(RestDir, "GrappleMoveCatalog");
            var sprite = Load<Sprite>(WhiteSpritePath);
            var actions = Load<InputActionAsset>(InputActionsPath);

            var root = new GameObject("LangNghi");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(originX, groundY, 0f);
            root.AddComponent<RestSaveNotice>();

            GameObject ground = Box("Ground", root.transform, sprite, new Vector2(0f, -1.5f),
                new Vector2(28f, 3f), DongHoPalette.NauBun, 0);
            ground.layer = GroundLayer;
            ground.AddComponent<BoxCollider2D>();

            // Rest hut: walking in saves (GDD v2 §9).
            GameObject hut = Station(root.transform, sprite, "SaveStation_LangNghi", -9f, DongHoPalette.XanhLa);
            var trigger = hut.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(2f, 3f);
            trigger.offset = new Vector2(0f, 1.5f);
            hut.AddComponent<SaveStation2D>().Configure("", RestVillageFlow.VillageCheckpointId);

            var teacher = Station(root.transform, sprite, "Station_MiengVat", -4.5f, DongHoPalette.XanhCham)
                .AddComponent<MoveTeacherStation>();
            teacher.ConfigureEntry(actions, EntryHalfWidth);
            teacher.Configure(village, moves);

            var board = Station(root.transform, sprite, "Station_DuongDi", 2f, DongHoPalette.NauDat)
                .AddComponent<StageBoardStation>();
            board.ConfigureEntry(actions, EntryHalfWidth);
            board.Configure(village);

            BuildShopInto(root.transform, 8f);
            return root;
        }

        /// <summary>
        /// Bà Lang's stall at local (x, groundY). Pass openWithoutProgress for stalls inside man2 and later.
        /// </summary>
        public static GameObject BuildShopInto(Transform parent, float x, float groundY = 0f,
            bool openWithoutProgress = false)
        {
            var catalog = EnsureAsset<ShopCatalog>(ShopDir, "ShopCatalog");
            var sprite = Load<Sprite>(WhiteSpritePath);

            GameObject stall = Station(parent, sprite, "Shop_BaLang", x, DongHoPalette.DoSon);
            stall.transform.localPosition = new Vector3(x, groundY, 0f);
            var shop = stall.AddComponent<ShopStall2D>();
            shop.ConfigureEntry(Load<InputActionAsset>(InputActionsPath), EntryHalfWidth);
            shop.Configure(catalog, Load<DifficultyConfig>(DifficultyConfigPath), openWithoutProgress);
            return stall;
        }

        /// <summary>Gives a stage's Truong his carried potions, auto-revive and learned moves.</summary>
        public static void AddToTruong(GameObject truong)
        {
            if (!truong.TryGetComponent(out PlayerItems items)) items = truong.AddComponent<PlayerItems>();
            items.Configure(EnsureAsset<ShopCatalog>(ShopDir, "ShopCatalog"));
            if (!truong.TryGetComponent(out GrappleMoveBinding binding))
            {
                binding = truong.AddComponent<GrappleMoveBinding>();
            }

            binding.Configure(EnsureAsset<GrappleMoveCatalog>(RestDir, "GrappleMoveCatalog"));
        }

        // Walking-only Truong: there is no fighting in the village.
        private static GameObject BuildTruong(Sprite sprite, MovementConfig move, Vector2 position)
        {
            var truong = new GameObject("Truong");
            truong.tag = "Player";
            truong.layer = FighterLayer;
            truong.transform.position = position;

            var body = truong.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var collider = truong.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(move.standingWidth, move.standingHeight);
            collider.offset = new Vector2(0f, move.standingHeight * 0.5f);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(truong.transform, false);
            Box("Body_NauDat", visual.transform, sprite, new Vector2(0f, 1.5f), new Vector2(1f, 3f),
                DongHoPalette.NauDat, 10);
            Box("FacingIndicator", visual.transform, sprite, new Vector2(0.3125f, 2.5f),
                new Vector2(0.375f, 0.3125f), DongHoPalette.TrangDiep, 11);

            truong.AddComponent<InnerEnergy>();
            truong.AddComponent<HealthComponent>();
            var motor = truong.AddComponent<FighterMotor>();
            motor.SetConfig(move);
            motor.SetReferences(visual.transform, null);
            motor.SetWorldBounds(-11.5f, 11.5f);
            truong.AddComponent<PlayerController>().SetInputActions(Load<InputActionAsset>(InputActionsPath));
            truong.AddComponent<CoinWallet>();
            truong.AddComponent<CoinSaveBinding>();
            AddToTruong(truong);
            return truong;
        }

        private static GameObject Station(Transform parent, Sprite sprite, string name, float x, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, 0f, 0f);
            Box("Post", go.transform, sprite, new Vector2(0f, 1.2f), new Vector2(0.2f, 2.4f), DongHoPalette.DenThan, 0);
            Box("Roof", go.transform, sprite, new Vector2(0f, 3.8f), new Vector2(3f, 0.6f), color, 0);
            Box("EntryZone", go.transform, sprite, new Vector2(0f, 0.04f),
                new Vector2(EntryHalfWidth * 2f, 0.08f), DongHoPalette.VangHoaHoe, 3);
            return go;
        }

        private static GameObject Box(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size,
            Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return go;
        }

        private static void AddScenesToBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            var names = new List<string> { RestVillageFlow.VillageSceneName };
            foreach (RestStageEntry stage in new RestVillageSettings().stages) names.Add(stage.sceneName);

            foreach (string name in names)
            {
                string path = $"Assets/_Project/Scenes/{name}.unity";
                if (File.Exists(path) && !scenes.Exists(s => s.path == path))
                {
                    scenes.Add(new EditorBuildSettingsScene(path, true));
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

        private static T EnsureAsset<T>(string directory, string name) where T : ScriptableObject
        {
            string path = $"{directory}/{name}.asset";
            var existing = Load<T>(path);
            if (existing != null) return existing;

            Directory.CreateDirectory(directory);
            AssetDatabase.Refresh();
            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
