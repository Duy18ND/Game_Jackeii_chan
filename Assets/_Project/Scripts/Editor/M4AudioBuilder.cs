using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// M4-07: ensures the SfxLibrary asset and wires audio into a scene. Existing entries keep their tuning
    /// and hand-assigned clips; only missing entries and empty clip fields are filled.
    /// </summary>
    public static class M4AudioBuilder
    {
        private const string AudioDir = "Assets/_Project/Audio";
        private const string LibraryPath = "Assets/_Project/Data/SfxLibrary.asset";
        private const string DrumCueConfigPath = "Assets/_Project/Data/DrumCueConfig.asset";

        [MenuItem("HacHo/M4/Tạo thư viện âm thanh", priority = 400)]
        public static void BuildLibraryMenu() => EnsureLibrary();

        [MenuItem("HacHo/M4/Gắn âm thanh vào scene đang mở", priority = 401)]
        public static void BuildIntoOpenScene()
        {
            Transform existing = null;
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.GetComponentInChildren<SfxPlayer>(true) != null) existing = root.transform;
            }
            if (existing == null) BuildInto(null);

            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (var health in root.GetComponentsInChildren<HealthComponent>(true)) AttachTo(health.gameObject);
            }
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        /// <summary>Call after the arenas exist: they get fight music.</summary>
        public static GameObject BuildInto(Transform parent)
        {
            SfxLibrary library = EnsureLibrary();
            var go = new GameObject("Audio");
            go.transform.SetParent(parent, false);
            go.AddComponent<SfxPlayer>().Configure(library);
            go.AddComponent<MusicPlayer>().Configure(library, MusicId.Festival, AmbienceId.VillageFestival);
            go.AddComponent<WorldAudio>();

            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (var section in root.GetComponentsInChildren<CombatArenaSection>(true))
                {
                    EnsureRequester(section.gameObject).Configure(MusicId.Fight, section, null);
                }
                foreach (var section in root.GetComponentsInChildren<ArenaSection>(true))
                {
                    EnsureRequester(section.gameObject).Configure(MusicId.Fight, null, section);
                }
            }
            return go;
        }

        /// <summary>Fighters and breakables. Safe to call twice.</summary>
        public static void AttachTo(GameObject fighter)
        {
            if (fighter == null) return;
            if (fighter.GetComponent<FighterAudio>() == null) fighter.AddComponent<FighterAudio>();
            if (fighter.GetComponent<Breakable2D>() != null && fighter.GetComponent<BreakableAudio>() == null)
            {
                fighter.AddComponent<BreakableAudio>();
            }
        }

        /// <summary>Boss music while the boss is wounded and alive. Call once per boss fight.</summary>
        public static void AttachBossMusic(GameObject boss)
        {
            if (boss == null) return;
            EnsureRequester(boss).Configure(MusicId.Boss, null, null, boss.GetComponent<HealthComponent>());
        }

        public static SfxLibrary EnsureLibrary()
        {
            var library = AssetDatabase.LoadAssetAtPath<SfxLibrary>(LibraryPath);
            if (library == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LibraryPath));
                AssetDatabase.Refresh();
                library = ScriptableObject.CreateInstance<SfxLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
            {
                if (id == SfxId.None) continue;
                SfxEntry entry = library.Find(id);
                if (entry == null)
                {
                    entry = NewEntry(id);
                    library.sfx.Add(entry);
                }
                if (entry.clip == null) entry.clip = Load(AudioFileNames.IsDrum(id) ? "Drum" : "Sfx", AudioFileNames.For(id), false);
            }

            foreach (MusicId id in Enum.GetValues(typeof(MusicId)))
            {
                if (id == MusicId.None) continue;
                MusicEntry entry = library.Find(id);
                if (entry == null)
                {
                    entry = new MusicEntry { id = id };
                    library.music.Add(entry);
                }
                if (entry.clip == null) entry.clip = Load("Music", AudioFileNames.For(id), true);
            }

            foreach (AmbienceId id in Enum.GetValues(typeof(AmbienceId)))
            {
                if (id == AmbienceId.None) continue;
                AmbienceEntry entry = library.Find(id);
                if (entry == null)
                {
                    entry = new AmbienceEntry { id = id };
                    library.ambience.Add(entry);
                }
                if (entry.clip == null) entry.clip = Load("Ambience", AudioFileNames.For(id), true);
            }

            EditorUtility.SetDirty(library);
            FillDrumCueConfig(library);
            AssetDatabase.SaveAssets();
            return library;
        }

        // DrumCueService prefers configured clips to its procedural placeholders.
        private static void FillDrumCueConfig(SfxLibrary library)
        {
            var config = AssetDatabase.LoadAssetAtPath<DrumCueConfig>(DrumCueConfigPath);
            if (config == null) return;
            if (config.vaoTheClip == null) config.vaoTheClip = library.GetClip(SfxId.DrumVaoThe);
            if (config.sapNgaClip == null) config.sapNgaClip = library.GetClip(SfxId.DrumSapNga);
            if (config.quaNguyClip == null) config.quaNguyClip = library.GetClip(SfxId.DrumQuaNguy);
            if (config.phanThangBaiClip == null) config.phanThangBaiClip = library.GetClip(SfxId.DrumPhanThangBai);
            if (config.parryClackClip == null) config.parryClackClip = library.GetClip(SfxId.ParryClack);
            EditorUtility.SetDirty(config);
        }

        private static SfxEntry NewEntry(SfxId id)
        {
            var entry = new SfxEntry { id = id };
            switch (id)
            {
                case SfxId.Footstep: entry.volume = 0.3f; entry.pitchJitter = 0.12f; entry.maxVoices = 2; break;
                case SfxId.Jump:
                case SfxId.Land: entry.volume = 0.45f; break;
                case SfxId.Whoosh:
                case SfxId.WeaponSwing: entry.volume = 0.5f; entry.pitchJitter = 0.1f; break;
                case SfxId.UiMove: entry.volume = 0.5f; entry.pitchJitter = 0f; break;
                case SfxId.UiConfirm:
                case SfxId.UiBack:
                case SfxId.SaveChime: entry.volume = 0.6f; entry.pitchJitter = 0f; break;
                case SfxId.Shout: entry.volume = 0.5f; entry.minInterval = 0.25f; entry.maxVoices = 2; break;
                case SfxId.Coin: entry.volume = 0.5f; entry.minInterval = 0.06f; entry.maxVoices = 2; break;
                case SfxId.DrumVaoThe:
                case SfxId.DrumSapNga:
                case SfxId.DrumQuaNguy:
                case SfxId.DrumPhanThangBai: entry.volume = 0.85f; entry.pitchJitter = 0f; entry.maxVoices = 1; break;
            }
            return entry;
        }

        private static AudioClip Load(string folder, string fileName, bool loop)
        {
            string path = $"{AudioDir}/{folder}/{fileName}.wav";
            // Long loops stay compressed in memory (Switch budget); only untouched import settings change.
            if (loop && AssetImporter.GetAtPath(path) is AudioImporter importer)
            {
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                if (settings.loadType == AudioClipLoadType.DecompressOnLoad)
                {
                    settings.loadType = AudioClipLoadType.CompressedInMemory;
                    settings.compressionFormat = AudioCompressionFormat.Vorbis;
                    settings.quality = 0.7f;
                    importer.defaultSampleSettings = settings;
                    importer.SaveAndReimport();
                }
            }

            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) Debug.LogWarning($"[M4Audio] Missing clip {path} (run Tools/audio/make_sfx.py).");
            return clip;
        }

        private static MusicRequester EnsureRequester(GameObject host)
        {
            var requester = host.GetComponent<MusicRequester>();
            return requester != null ? requester : host.AddComponent<MusicRequester>();
        }
    }
}
