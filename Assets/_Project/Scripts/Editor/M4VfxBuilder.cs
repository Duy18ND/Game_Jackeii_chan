using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M4-05: creates the effect library (assets only when missing, tuned values are never overwritten),
    /// adds the pooled player to a scene and hooks fighters up to it.
    /// </summary>
    public static class M4VfxBuilder
    {
        private const string DataDir = "Assets/_Project/Data/Vfx";
        private const string LibraryPath = DataDir + "/VfxLibrary.asset";
        private const string ArtDir = "Assets/_Project/Art/VFX/";
        private const string BannerPrefix = "ten_";

        [MenuItem("HacHo/M4/Gắn hiệu ứng (vào scene đang mở)")]
        private static void BuildFromMenu()
        {
            if (UnityEngine.Object.FindAnyObjectByType<VfxPlayer>() == null)
            {
                Undo.RegisterCreatedObjectUndo(BuildInto(null), "Gắn hiệu ứng");
            }

            foreach (GameObject sceneRoot in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (HealthComponent health in sceneRoot.GetComponentsInChildren<HealthComponent>(true))
                {
                    AttachTo(health.gameObject);
                }
            }
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        /// <summary>One per scene: the pooled player plus drum-ring and throw-splash listeners.</summary>
        public static GameObject BuildInto(Transform parent)
        {
            VfxLibrary library = EnsureLibrary();
            var root = new GameObject("Vfx");
            root.transform.SetParent(parent, false);
            root.AddComponent<VfxPlayer>().Configure(library);
            root.AddComponent<VfxWorldFx>();
            return root;
        }

        /// <summary>Call for Truong and every enemy. Safe to call again.</summary>
        public static void AttachTo(GameObject fighter)
        {
            if (fighter == null) return;
            VfxLibrary library = EnsureLibrary();

            var fx = fighter.GetComponent<VfxFighterFx>();
            if (fx == null) fx = fighter.AddComponent<VfxFighterFx>();
            fx.Configure(fighter.GetComponent<SpecialMoveRunner>() != null ? FindSpecialMoves() : null);
            EditorUtility.SetDirty(fx);

            ParrySealEffect seal = fighter.GetComponentInChildren<ParrySealEffect>(true);
            VfxDef sealDef = library.Find(VfxKind.Seal);
            if (seal != null && sealDef != null)
            {
                seal.SetSealFrames(sealDef.frames);
                EditorUtility.SetDirty(seal);
            }
        }

        public static VfxLibrary EnsureLibrary()
        {
            Directory.CreateDirectory(DataDir);
            AssetDatabase.Refresh();

            var defs = new List<VfxDef>
            {
                // kind, strip, frame s, duration, loop, fadeStart, order, priority
                Def(VfxKind.SlashLight, "slash_light_4f", 0.045f, 0f, false, 0.6f, 33, 2),
                Def(VfxKind.SlashHeavy, "slash_heavy_5f", 0.055f, 0f, false, 0.65f, 34, 3),
                Def(VfxKind.ChargeRoll, "charge_roll_6f", 0.07f, 0f, true, 1f, 28, 4,
                    d => { d.offset = new Vector2(0f, 1.6f); d.alpha = 0.9f; }),
                Def(VfxKind.Seal, "seal_4f", 0.09f, 0f, false, 0.6f, 32, 4),
                Def(VfxKind.MudSplash, "mud_splash_6f", 0.07f, 0f, false, 0.7f, 29, 3),
                Def(VfxKind.DustLand, "dust_land_5f", 0.06f, 0f, false, 0.55f, 26, 1),
                Def(VfxKind.DustDash, "dust_dash_4f", 0.06f, 0f, false, 0.5f, 26, 1,
                    d => d.offset = new Vector2(-0.8f, 0f)),
                Def(VfxKind.GuardShards, "guard_shards_5f", 0.06f, 0f, false, 0.6f, 35, 3),
                Def(VfxKind.WeaponSplinters, "weapon_splinters_5f", 0.065f, 0f, false, 0.6f, 35, 3),
                Def(VfxKind.SpecialTrail, "special_trail_5f", 0.06f, 0f, false, 0.6f, 31, 3,
                    d => { d.offset = new Vector2(1f, 1.5f); d.velocity = new Vector2(3f, 0f); }),
                Def(VfxKind.RoarWave, "roar_wave_5f", 0.065f, 0f, false, 0.6f, 31, 3,
                    d => { d.offset = new Vector2(0.9f, 1.6f); d.velocity = new Vector2(5.5f, 0f); }),
                // Ring: the frames jitter the brush while the scale pulses outwards.
                Def(VfxKind.DrumRing, "drum_ring_4f", 0.05f, 0.26f, false, 0.4f, 27, 2,
                    d => { d.startScale = 0.35f; d.endScale = 1.1f; d.unscaledTime = true; d.alpha = 0.9f; }),
                Def(VfxKind.DiepFleck, "diep_fleck_4f", 0.1f, 0f, true, 1f, 40, 0),
                Def(VfxKind.MoveName, null, 0.05f, 0.9f, false, 0.75f, 100, 5,
                    d => { d.startScale = 1.1f; d.endScale = 0.85f; d.unscaledTime = true; }),
            };

            var library = AssetDatabase.LoadAssetAtPath<VfxLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<VfxLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            // Append definitions the library does not list yet.
            var effects = new List<VfxDef>(library.effects ?? new VfxDef[0]);
            effects.RemoveAll(d => d == null);
            foreach (VfxDef def in defs)
            {
                if (!effects.Exists(e => e.kind == def.kind)) effects.Add(def);
            }
            library.effects = effects.ToArray();
            library.moveBanners = LoadBanners(library.moveBanners);
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            return library;
        }

        private static VfxDef Def(VfxKind kind, string strip, float frameSeconds, float duration, bool loop,
            float fadeStart, int order, int priority, Action<VfxDef> more = null)
        {
            string path = $"{DataDir}/Vfx_{kind}.asset";
            var def = AssetDatabase.LoadAssetAtPath<VfxDef>(path);
            if (def == null)
            {
                def = ScriptableObject.CreateInstance<VfxDef>();
                def.kind = kind;
                def.frameSeconds = frameSeconds;
                def.durationSeconds = duration;
                def.loop = loop;
                def.fadeStart = fadeStart;
                def.sortingOrder = order;
                def.priority = priority;
                more?.Invoke(def);
                AssetDatabase.CreateAsset(def, path);
            }

            // Sprite references are refilled only when missing.
            if (strip != null && (def.frames == null || def.frames.Length == 0 || Array.IndexOf(def.frames, null) >= 0))
            {
                def.frames = LoadStrip(ArtDir + strip + ".png");
                EditorUtility.SetDirty(def);
            }
            return def;
        }

        private static Sprite[] LoadStrip(string path)
        {
            int count = ArtImportPostprocessor.VfxFrameCount(path);
            List<Sprite> sprites = LoadSprites(path);
            if (sprites.Count != count)
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                sprites = LoadSprites(path);
            }

            if (sprites.Count != count)
            {
                Debug.LogWarning($"M4VfxBuilder: {path} has {sprites.Count} sprites, expected {count}.");
            }
            sprites.Sort((a, b) => FrameNumber(a).CompareTo(FrameNumber(b)));
            return sprites.ToArray();
        }

        private static List<Sprite> LoadSprites(string path)
        {
            var sprites = new List<Sprite>();
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (o is Sprite s) sprites.Add(s);
            }
            return sprites;
        }

        private static int FrameNumber(Sprite sprite)
        {
            int underscore = sprite.name.LastIndexOf('_');
            return int.TryParse(sprite.name.Substring(underscore + 1), out int n) ? n : 0;
        }

        private static MoveBannerEntry[] LoadBanners(MoveBannerEntry[] existing)
        {
            var banners = new List<MoveBannerEntry>(existing ?? new MoveBannerEntry[0]);
            banners.RemoveAll(b => b == null || b.sprite == null);
            foreach (string file in Directory.GetFiles(ArtDir, BannerPrefix + "*.png"))
            {
                string moveId = Path.GetFileNameWithoutExtension(file).Substring(BannerPrefix.Length);
                if (banners.Exists(b => b.moveId == moveId)) continue;
                List<Sprite> sprites = LoadSprites(ArtDir + Path.GetFileName(file));
                if (sprites.Count == 0)
                {
                    AssetDatabase.ImportAsset(ArtDir + Path.GetFileName(file), ImportAssetOptions.ForceUpdate);
                    sprites = LoadSprites(ArtDir + Path.GetFileName(file));
                }
                if (sprites.Count > 0) banners.Add(new MoveBannerEntry { moveId = moveId, sprite = sprites[0] });
            }
            return banners.ToArray();
        }

        private static SpecialMoveDef[] FindSpecialMoves()
        {
            var moves = new List<SpecialMoveDef>();
            foreach (string guid in AssetDatabase.FindAssets("t:SpecialMoveDef"))
            {
                var move = AssetDatabase.LoadAssetAtPath<SpecialMoveDef>(AssetDatabase.GUIDToAssetPath(guid));
                if (move != null) moves.Add(move);
            }
            return moves.ToArray();
        }
    }
}
