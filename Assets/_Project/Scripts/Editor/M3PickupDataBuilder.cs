using System.IO;
using UnityEditor;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M3-05: creates PickupConfig and the three BreakableDef assets when missing.
    /// Existing assets are never touched, so tuned values survive.
    /// </summary>
    [InitializeOnLoad]
    internal static class M3PickupDataBuilder
    {
        private const string VersionPrefKey = "HacHo_M3_PickupData_Version";
        private const string CurrentVersion = "M3_pickups_v1";
        private const string PickupsDir = "Assets/_Project/Data/Pickups";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";

        static M3PickupDataBuilder()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += AutoBuildOnceOnReload;
        }

        private static void AutoBuildOnceOnReload()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += AutoBuildOnceOnReload;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorPrefs.GetString(VersionPrefKey, "") == CurrentVersion
                && AssetDatabase.LoadAssetAtPath<PickupConfig>(PickupsDir + "/PickupConfig.asset") != null) return;

            EnsureAll();
            EditorPrefs.SetString(VersionPrefKey, CurrentVersion);
        }

        [MenuItem("HacHo/M3/Tạo dữ liệu vật phẩm và đồ đập được")]
        internal static void EnsureAll()
        {
            Directory.CreateDirectory(PickupsDir);
            AssetDatabase.Refresh();

            EnsureConfig();
            // Coin ranges, hit counts, xôi chances and hurtbox sizes: Đề xuất (GDD v2 §11 asks 150-250 coins per level).
            EnsureBreakable("chum_sanh", "Chum sành", 2, 3, 6, 0.15f, new Vector2(1.0f, 1.2f));
            EnsureBreakable("sap_cho", "Sạp chợ", 4, 8, 12, 0.3f, new Vector2(2.2f, 1.6f));
            EnsureBreakable("bu_nhin_rom", "Bù nhìn rơm", 3, 2, 5, 0.1f, new Vector2(1.0f, 2.4f));
            AssetDatabase.SaveAssets();
        }

        private static void EnsureConfig()
        {
            const string path = PickupsDir + "/PickupConfig.asset";
            if (AssetDatabase.LoadAssetAtPath<PickupConfig>(path) != null) return;

            var asset = ScriptableObject.CreateInstance<PickupConfig>();
            asset.pickupSprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            AssetDatabase.CreateAsset(asset, path);
        }

        private static void EnsureBreakable(string id, string displayName, int hitPoints,
            int coinsMin, int coinsMax, float xoiChance, Vector2 hurtboxSize)
        {
            string path = $"{PickupsDir}/Breakable_{id}.asset";
            if (AssetDatabase.LoadAssetAtPath<BreakableDef>(path) != null) return;

            var asset = ScriptableObject.CreateInstance<BreakableDef>();
            asset.id = id;
            asset.displayName = displayName;
            asset.hitPoints = hitPoints;
            asset.coinsMin = coinsMin;
            asset.coinsMax = coinsMax;
            asset.xoiChance = xoiChance;
            asset.hurtboxSize = hurtboxSize;
            asset.hurtboxOffset = new Vector2(0f, hurtboxSize.y * 0.5f);
            AssetDatabase.CreateAsset(asset, path);
        }
    }
}
