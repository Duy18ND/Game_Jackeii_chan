using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M3-03: grey-box drumsticks, Chú Kép and trang quyền phổ pickups. Ground is not created.
    /// The config asset is created only when missing.
    /// </summary>
    public static class M3CompanionBuilder
    {
        private const string DataDir = "Assets/_Project/Data/Companion";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const float PickupRadius = 0.6f;

        [MenuItem("HacHo/M3/Tạo Chú Kép, dùi trống, trang 1 (vào scene đang mở)")]
        private static void BuildFromMenu()
        {
            // TODO(thiết kế): test placement; the integrator hides the sticks around stage 1.
            GameObject root = BuildInto(null, 12f);
            BuildPagePickupInto(root.transform, 12f + 16f, 1);
            Undo.RegisterCreatedObjectUndo(root, "Tạo Chú Kép");
            EditorSceneManager.MarkSceneDirty(root.scene);
        }

        /// <summary>Chú Kép at originX, the drumsticks at originX + stickOffsetsX (default 4, 8, 12).</summary>
        public static GameObject BuildInto(Transform parent, float originX, float groundY = 0f,
            float[] stickOffsetsX = null)
        {
            var root = new GameObject("M3_ChuKep");
            root.transform.SetParent(parent, false);

            ChuKep kep = BuildChuKepInto(root.transform, originX, groundY);
            stickOffsetsX ??= new[] { 4f, 8f, 12f };
            for (int i = 0; i < stickOffsetsX.Length; i++)
            {
                BuildDrumstickInto(root.transform, originX + stickOffsetsX[i], i + 1, kep, groundY);
            }
            return root;
        }

        public static ChuKep BuildChuKepInto(Transform parent, float originX, float groundY = 0f)
        {
            var go = new GameObject("ChuKep");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(originX, groundY, 0f);

            var visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            Box("Body", visual, new Vector2(0f, 1.4f), new Vector2(0.9f, 2.8f), DongHoPalette.XanhLa, 4);
            Box("Drum", visual, new Vector2(0.5f, 1.3f), new Vector2(0.8f, 0.8f), DongHoPalette.DoSon, 5);

            var kep = go.AddComponent<ChuKep>();
            kep.Configure(EnsureConfig(), visual);
            return kep;
        }

        /// <summary>number is 1..3 and gives the stick its saved id.</summary>
        public static DrumstickPickup2D BuildDrumstickInto(Transform parent, float originX, int number,
            ChuKep owner, float groundY = 0f)
        {
            GameObject go = Pickup(parent, "Pickup_dui_" + number, originX, groundY, out Transform visual);
            Box("Stick", visual, new Vector2(0f, 0.5f), new Vector2(1f, 0.15f), DongHoPalette.VangHoaHoe, 6);
            var pickup = go.AddComponent<DrumstickPickup2D>();
            pickup.Configure("dui_" + number, owner, visual.gameObject);
            return pickup;
        }

        /// <summary>pageNumber is 1..5.</summary>
        public static PagePickup2D BuildPagePickupInto(Transform parent, float originX, int pageNumber,
            float groundY = 0f)
        {
            GameObject go = Pickup(parent, "Pickup_trang_" + pageNumber, originX, groundY, out Transform visual);
            Box("Page", visual, new Vector2(0f, 0.6f), new Vector2(0.7f, 0.9f), DongHoPalette.TrangDiep, 6);
            Box("Seal", visual, new Vector2(0f, 0.6f), new Vector2(0.25f, 0.25f), DongHoPalette.DoSon, 7);
            var pickup = go.AddComponent<PagePickup2D>();
            pickup.Configure("trang_" + pageNumber, visual.gameObject);
            return pickup;
        }

        private static GameObject Pickup(Transform parent, string name, float x, float y, out Transform visual)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0f);

            var trigger = go.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = PickupRadius;
            trigger.offset = new Vector2(0f, PickupRadius);

            visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            return go;
        }

        private static void Box(string name, Transform parent, Vector2 localPosition, Vector2 size, Color color,
            int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
        }

        private static CompanionConfig EnsureConfig()
        {
            const string path = DataDir + "/CompanionConfig.asset";
            var existing = AssetDatabase.LoadAssetAtPath<CompanionConfig>(path);
            if (existing != null) return existing;

            Directory.CreateDirectory(DataDir);
            AssetDatabase.Refresh();
            var asset = ScriptableObject.CreateInstance<CompanionConfig>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            return asset;
        }
    }
}
