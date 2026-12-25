using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// Import rules for the map pixel art under Assets/_Project/Art/Map/ (written there by
    /// Tools/pixel/export_to_unity.py). Every PNG becomes a Sprite with PPU 16, Point filter,
    /// no compression, no mipmaps. By kind:
    ///   Prop        (Props/, Dong/ default)     Single, Tight mesh, pivot Bottom Center (root on the ground,
    ///                                            also what the HacHo/WindSway shader needs)
    ///   Hanging     (file name contains _treo)  Single, Tight mesh, pivot Top Center (the hook, for PendulumSway)
    ///   Strip       (Far/, dong_song)           Single, Full Rect (SpriteRenderer Draw Mode Tiled), Bottom Center
    ///   GroundTiles (Ground/)                   Multiple, sliced into 16 x 16 tiles named base_r{row}_c{col},
    ///                                            row 0 = top, with stable sprite IDs so tiles keep their references
    /// The HD map art under Assets/_Project/Art/MapHD/ (full-size Flow originals, export_to_unity.py --hd; the look
    /// the game uses since 23/12/2026) follows the same kinds with PPU 56 (same world size as the pixel twin),
    /// Bilinear, high-quality compression, no mipmaps; its Ground/ strips are one Strip sprite each (no tiles).
    /// Story paintings under Art/Story/ have their own small rule (see the Story art block).
    /// Effects under Art/VFX/ (Tools/vfx/make_vfx.py): PPU 56, Bilinear, high-quality compression, no mipmaps;
    /// name_Nf.png strips are sliced into N cells name_0..name_{N-1}. Dust and mud pivot on their ground line.
    /// Other folders under Art/ (Sprites/, UI/) are left alone.
    /// Bump <see cref="RulesVersion"/> when a rule changes so Unity reimports the map art.
    /// </summary>
    public class ArtImportPostprocessor : AssetPostprocessor
    {
        public const string MapRoot = "Assets/_Project/Art/Map/";
        public const string MapHdRoot = "Assets/_Project/Art/MapHD/";
        public const int PixelsPerUnit = 16;
        public const int HdPixelsPerUnit = 56; // 16 * 3.5, the HD export scale (Tools/pixel/hd.py)
        public const int TileSize = 16;
        private const uint RulesVersion = 4; // v3: HD map art (MapHD/), v4: VFX strips (VFX/)
        public const string VfxRoot = "Assets/_Project/Art/VFX/";

        /// <summary>Build targets of the game (GDD: PC + WebGL). An override here could compress or shrink the art.</summary>
        private static readonly string[] BuildPlatforms = { "Standalone", "WebGL" };

        public enum Kind { Prop, Hanging, Strip, GroundTiles }

        public override uint GetVersion() => RulesVersion;

        public static bool IsMapArt(string path) =>
            (path.StartsWith(MapRoot, StringComparison.Ordinal) || IsHd(path)) &&
            path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);

        public static bool IsVfxArt(string path) =>
            path.StartsWith(VfxRoot, StringComparison.Ordinal) &&
            path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);

        /// <summary>N of a "name_Nf" strip file name, 1 for a single image.</summary>
        public static int VfxFrameCount(string path)
        {
            string file = Path.GetFileNameWithoutExtension(path);
            int underscore = file.LastIndexOf('_');
            if (underscore < 0 || !file.EndsWith("f", StringComparison.Ordinal)) return 1;
            string digits = file.Substring(underscore + 1, file.Length - underscore - 2);
            return int.TryParse(digits, out int n) && n > 1 ? n : 1;
        }

        /// <summary>Pivot height as a fraction of the cell: the ground line drawn by make_vfx.py.</summary>
        public static float VfxPivotY(string path)
        {
            string file = Path.GetFileNameWithoutExtension(path);
            if (file.StartsWith("mud_splash", StringComparison.Ordinal)) return 16f / 140f;
            if (file.StartsWith("dust_", StringComparison.Ordinal)) return 8f / 84f;
            return 0.5f;
        }

        public static bool IsHd(string path) => path.StartsWith(MapHdRoot, StringComparison.Ordinal);

        public static Kind KindOf(string path)
        {
            string file = Path.GetFileNameWithoutExtension(path);
            if (path.Contains("/Ground/")) return IsHd(path) ? Kind.Strip : Kind.GroundTiles;
            if (path.Contains("/Far/") || file == "dong_song") return Kind.Strip;
            if (file.Contains("_treo")) return Kind.Hanging;
            return Kind.Prop;
        }

        public static string TileName(string baseName, int row, int column) => $"{baseName}_r{row}_c{column:00}";

        // ---- Story art (M4-06): full-screen paintings, drawn by StoryPanelPlayer ----

        public const string StoryRoot = "Assets/_Project/Art/Story/";

        public static bool IsStoryArt(string path) =>
            path.StartsWith(StoryRoot, StringComparison.Ordinal) &&
            path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);

        public static bool StoryArtNeedsReimport(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return false;
            return importer.textureType != TextureImporterType.Sprite
                   || importer.spriteImportMode != SpriteImportMode.Single
                   || importer.filterMode != FilterMode.Bilinear
                   || importer.textureCompression != TextureImporterCompression.CompressedHQ
                   || importer.mipmapEnabled
                   || HasPlatformOverride(importer);
        }

        private static void ApplyStoryRule(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            ClearPlatformOverrides(importer);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);
        }

        private void OnPreprocessTexture()
        {
            if (IsStoryArt(assetPath))
            {
                ApplyStoryRule((TextureImporter)assetImporter);
                return;
            }

            if (IsVfxArt(assetPath))
            {
                ImportVfx((TextureImporter)assetImporter);
                return;
            }

            if (!IsMapArt(assetPath)) return;

            var importer = (TextureImporter)assetImporter;
            Kind kind = KindOf(assetPath);

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = kind == Kind.GroundTiles ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            bool hd = IsHd(assetPath);
            importer.spritePixelsPerUnit = hd ? HdPixelsPerUnit : PixelsPerUnit;
            importer.filterMode = hd ? FilterMode.Bilinear : FilterMode.Point;
            importer.textureCompression = hd ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.sRGBTexture = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.isReadable = false;
            importer.maxTextureSize = 2048;
            ClearPlatformOverrides(importer);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool tight = kind == Kind.Prop || kind == Kind.Hanging;
            settings.spriteMeshType = tight ? SpriteMeshType.Tight : SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)(kind == Kind.Hanging ? SpriteAlignment.TopCenter
                : kind == Kind.GroundTiles ? SpriteAlignment.Center
                : SpriteAlignment.BottomCenter);
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);

            if (kind == Kind.GroundTiles) SliceIntoTiles(importer);
        }

        private void ImportVfx(TextureImporter importer)
        {
            int frames = VfxFrameCount(assetPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = frames > 1 ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            importer.spritePixelsPerUnit = HdPixelsPerUnit;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.sRGBTexture = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.isReadable = false;
            importer.maxTextureSize = 2048;
            ClearPlatformOverrides(importer);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.Tight; // less overdraw on Switch
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);

            if (frames > 1) SliceStrip(importer, frames);
        }

        private void SliceStrip(TextureImporter importer, int frames)
        {
            if (!TryReadPngSize(assetPath, out int width, out int height) || width % frames != 0)
            {
                Debug.LogWarning($"[HacHo Art] {assetPath}: không cắt được dải {frames} khung.");
                return;
            }

            string file = Path.GetFileNameWithoutExtension(assetPath);
            string baseName = file.Substring(0, file.LastIndexOf('_'));
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            int cell = width / frames;
            var rects = new SpriteRect[frames];
            var pairs = new List<SpriteNameFileIdPair>(frames);
            for (int i = 0; i < frames; i++)
            {
                string name = $"{baseName}_{i}";
                rects[i] = new SpriteRect
                {
                    name = name,
                    rect = new Rect(i * cell, 0, cell, height),
                    alignment = SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, VfxPivotY(assetPath)),
                    border = Vector4.zero,
                    spriteID = StableGuid(baseName + "/" + name),
                };
                pairs.Add(new SpriteNameFileIdPair(name, rects[i].spriteID));
            }

            provider.SetSpriteRects(rects);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(pairs);
            provider.Apply();
        }

        /// <summary>Builds use the default settings above, never a platform override.
        /// TODO(thiết kế): M8 (Switch/PS5) may want ASTC and a size cap per platform; decide with the user then.</summary>
        private static void ClearPlatformOverrides(TextureImporter importer)
        {
            foreach (string platform in BuildPlatforms)
            {
                TextureImporterPlatformSettings ps = importer.GetPlatformTextureSettings(platform);
                if (!ps.overridden) continue;
                ps.overridden = false;
                importer.SetPlatformTextureSettings(ps);
            }
        }

        private static bool HasPlatformOverride(TextureImporter importer)
        {
            foreach (string platform in BuildPlatforms)
            {
                if (importer.GetPlatformTextureSettings(platform).overridden) return true;
            }

            return false;
        }

        private void SliceIntoTiles(TextureImporter importer)
        {
            if (!TryReadPngSize(assetPath, out int width, out int height))
            {
                Debug.LogWarning($"[HacHo Art] Không đọc được kích thước PNG: {assetPath}");
                return;
            }

            if (width % TileSize != 0 || height % TileSize != 0)
            {
                Debug.LogWarning($"[HacHo Art] {assetPath} là {width}x{height}, không chia hết cho ô {TileSize} px. " +
                                 "Chạy lại Tools/pixel/pixelize.py (dải đất phải 352 px ngang).");
            }

            int columns = width / TileSize;
            int rows = height / TileSize;
            string baseName = Path.GetFileNameWithoutExtension(assetPath);

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            var rects = new SpriteRect[columns * rows];
            var pairs = new List<SpriteNameFileIdPair>(rects.Length);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    string name = TileName(baseName, r, c);
                    var rect = new SpriteRect
                    {
                        name = name,
                        rect = new Rect(c * TileSize, height - (r + 1) * TileSize, TileSize, TileSize),
                        alignment = SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                        border = Vector4.zero,
                        spriteID = StableGuid(baseName + "/" + name),
                    };
                    rects[r * columns + c] = rect;
                    pairs.Add(new SpriteNameFileIdPair(name, rect.spriteID));
                }
            }

            provider.SetSpriteRects(rects);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(pairs);
            provider.Apply();
        }

        /// <summary>Same text, same GUID: reimporting never breaks a tile's reference to its sprite.</summary>
        private static GUID StableGuid(string text)
        {
            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(text));
                var hex = new StringBuilder(32);
                foreach (byte b in hash) hex.Append(b.ToString("x2"));
                return new GUID(hex.ToString());
            }
        }

        /// <summary>Width and height from the PNG IHDR chunk (the texture is not loaded yet during preprocess).</summary>
        public static bool TryReadPngSize(string path, out int width, out int height)
        {
            width = height = 0;
            try
            {
                var header = new byte[24];
                using (FileStream fs = File.OpenRead(path))
                {
                    if (fs.Read(header, 0, 24) != 24) return false;
                }

                if (header[12] != 'I' || header[13] != 'H' || header[14] != 'D' || header[15] != 'R') return false;
                width = (header[16] << 24) | (header[17] << 16) | (header[18] << 8) | header[19];
                height = (header[20] << 24) | (header[21] << 16) | (header[22] << 8) | header[23];
                return width > 0 && height > 0;
            }
            catch (IOException)
            {
                return false;
            }
        }

        /// <summary>True if the texture at path was not imported with the current rules (e.g. it was imported
        /// before this postprocessor compiled).</summary>
        public static bool NeedsReimport(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return false;
            bool multiple = KindOf(path) == Kind.GroundTiles;
            bool hd = IsHd(path);
            return importer.textureType != TextureImporterType.Sprite
                   || !Mathf.Approximately(importer.spritePixelsPerUnit, hd ? HdPixelsPerUnit : PixelsPerUnit)
                   || importer.filterMode != (hd ? FilterMode.Bilinear : FilterMode.Point)
                   || importer.textureCompression != (hd ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed)
                   || importer.mipmapEnabled
                   || HasPlatformOverride(importer)
                   || importer.spriteImportMode != (multiple ? SpriteImportMode.Multiple : SpriteImportMode.Single);
        }

        /// <summary>Reimports the map art that does not follow the rules yet. Returns how many.</summary>
        public static int ReimportOutdated()
        {
            int count = 0;
            string[] roots = Roots();
            if (roots.Length == 0) return count; // FindAssets with no folder would search the whole project
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", roots))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (IsMapArt(path) && NeedsReimport(path))
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    count++;
                }
            }

            return count;
        }

        [MenuItem("HacHo/Art/Nhập lại toàn bộ ảnh map (áp quy tắc)", priority = 120)]
        private static void ReimportAllMapArt()
        {
            int count = 0;
            string[] roots = Roots();
            if (roots.Length == 0) return; // FindAssets with no folder would search the whole project
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", roots))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!IsMapArt(path)) continue;
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                count++;
            }

            Debug.Log($"[HacHo Art] Đã nhập lại {count} ảnh map (pixel: PPU 16 / Point / không nén; HD: PPU 56 / Bilinear / nén HQ).");
        }

        /// <summary>The map art folders that exist (FindAssets rejects a missing folder).</summary>
        private static string[] Roots()
        {
            var roots = new List<string>(2);
            foreach (string r in new[] { MapRoot, MapHdRoot })
            {
                if (AssetDatabase.IsValidFolder(r.TrimEnd('/'))) roots.Add(r.TrimEnd('/'));
            }

            return roots.ToArray();
        }
    }
}
