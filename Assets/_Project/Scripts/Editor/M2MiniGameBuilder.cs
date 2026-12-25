using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo.Editor
{
    /// <summary>
    /// M2-06/M2-07: grey-box objects for both mini games. Config assets are created only when missing.
    /// Ground is not created: the caller must provide walkable ground under the two entry signs.
    /// </summary>
    public static class M2MiniGameBuilder
    {
        private const string DataDir = "Assets/_Project/Data/MiniGames";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string InputActionsPath = "Assets/_Project/Input/HacHoControls.inputactions";
        private const float EntryHalfWidth = 1.5f;

        [MenuItem("HacHo/M2/Tạo mini game (vào scene đang mở)")]
        private static void BuildFromMenu()
        {
            // TODO(thiết kế): test placement inside the grey-box stage; the integrator picks the real one.
            GameObject root = BuildInto(null, 40f);
            Undo.RegisterCreatedObjectUndo(root, "Tạo mini game");
            EditorSceneManager.MarkSceneDirty(root.scene);
        }

        /// <summary>
        /// Mud ball field centred on originX (24 units wide), pot strike at originX + potOffsetX.
        /// </summary>
        public static GameObject BuildInto(Transform parent, float originX, float groundY = 0f,
            float potOffsetX = 30f)
        {
            Directory.CreateDirectory(DataDir);
            AssetDatabase.Refresh();

            var mudConfig = EnsureAsset<MudBallConfig>(DataDir + "/MudBallConfig.asset");
            var potConfig = EnsureAsset<PotStrikeConfig>(DataDir + "/PotStrikeConfig.asset");
            AssetDatabase.SaveAssets();

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            if (sprite == null) Debug.LogWarning($"M2MiniGameBuilder: missing {WhiteSpritePath}.");
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            if (actions == null) Debug.LogWarning($"M2MiniGameBuilder: missing {InputActionsPath}.");

            var root = new GameObject("MiniGames");
            root.transform.SetParent(parent, false);
            var rewards = root.AddComponent<MiniGameRewards>();

            BuildMudBall(root.transform, new Vector3(originX, groundY, 0f), sprite, actions, mudConfig, rewards);
            BuildPotStrike(root.transform, new Vector3(originX + potOffsetX, groundY, 0f), sprite, actions,
                potConfig, rewards);
            return root;
        }

        private static void BuildMudBall(Transform parent, Vector3 position, Sprite sprite,
            InputActionAsset actions, MudBallConfig config, MiniGameRewards rewards)
        {
            var go = new GameObject("MiniGame_CuopCauBun");
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            MudBallSettings settings = config.settings;

            Box("Mud", go.transform, sprite, new Vector2(0f, -0.2f),
                new Vector2(settings.fieldHalfWidth * 2f, 0.4f), DongHoPalette.NauBun, 1);
            Box("Hole_Truong", go.transform, sprite, new Vector2(settings.holeDistance, 0.05f),
                new Vector2(settings.holeRadius * 2f, 0.3f), DongHoPalette.VangHoaHoe, 2);
            Box("Hole_Villagers", go.transform, sprite, new Vector2(-settings.holeDistance, 0.05f),
                new Vector2(settings.holeRadius * 2f, 0.3f), DongHoPalette.XanhCham, 2);
            BuildSign(go.transform, sprite);

            Transform one = Box("Villager_1", go.transform, sprite, new Vector2(settings.villagerOneStartX, 1.5f),
                new Vector2(settings.bodyHalfWidth * 2f, 3f), DongHoPalette.XanhLa, 6);
            Transform two = Box("Villager_2", go.transform, sprite, new Vector2(settings.villagerTwoStartX, 1.5f),
                new Vector2(settings.bodyHalfWidth * 2f, 3f), DongHoPalette.TrangDiep, 5);
            Transform ball = Box("Ball", go.transform, sprite, new Vector2(0f, 0.35f),
                new Vector2(0.7f, 0.7f), DongHoPalette.DoSon, 12);

            var game = go.AddComponent<MudBallGame>();
            game.ConfigureEntry(actions, EntryHalfWidth);
            game.Configure(config, rewards, ball, one, two);
        }

        private static void BuildPotStrike(Transform parent, Vector3 position, Sprite sprite,
            InputActionAsset actions, PotStrikeConfig config, MiniGameRewards rewards)
        {
            var go = new GameObject("MiniGame_DapNieu");
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            BuildSign(go.transform, sprite);
            Box("Frame_Post", go.transform, sprite, new Vector2(3.4f, 2.5f), new Vector2(0.25f, 5f),
                DongHoPalette.NauDat, 2);
            Box("Frame_Beam", go.transform, sprite, new Vector2(2.4f, 5f), new Vector2(2.6f, 0.25f),
                DongHoPalette.NauDat, 2);

            var pivot = new GameObject("PotPivot").transform;
            pivot.SetParent(go.transform, false);
            pivot.localPosition = new Vector3(1.8f, 5f, 0f);
            Box("Rope", pivot, sprite, new Vector2(0f, -1f), new Vector2(0.06f, 2f), DongHoPalette.DenThan, 3);
            Box("Pot", pivot, sprite, new Vector2(0f, -2.4f), new Vector2(1f, 0.9f), DongHoPalette.DoSon, 4);

            var stand = new GameObject("StandPoint").transform;
            stand.SetParent(go.transform, false);

            var beats = go.AddComponent<MoBeatPlayer>();
            var game = go.AddComponent<PotStrikeGame>();
            game.ConfigureEntry(actions, EntryHalfWidth);
            game.Configure(config, rewards, beats, pivot, stand);
        }

        private static void BuildSign(Transform parent, Sprite sprite)
        {
            // Stands behind the player and marks the entry zone.
            Box("EntrySign_Post", parent, sprite, new Vector2(0f, 1.2f), new Vector2(0.2f, 2.4f),
                DongHoPalette.NauDat, 0);
            Box("EntrySign_Flag", parent, sprite, new Vector2(0.6f, 2.1f), new Vector2(1.1f, 0.7f),
                DongHoPalette.DoSon, 0);
            Box("EntryZone", parent, sprite, new Vector2(0f, 0.04f), new Vector2(EntryHalfWidth * 2f, 0.08f),
                DongHoPalette.VangHoaHoe, 3);
        }

        private static Transform Box(string name, Transform parent, Sprite sprite, Vector2 localPosition,
            Vector2 size, Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return go.transform;
        }

        private static T EnsureAsset<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
