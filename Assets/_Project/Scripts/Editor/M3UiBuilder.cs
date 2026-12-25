using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>M3-09: main menu scene, stage menus, menu strings and build settings.</summary>
    public static class M3UiBuilder
    {
        private const string MainMenuPath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string StagePath = "Assets/_Project/Scenes/Man1_HaDe.unity";
        private const string InputPath = "Assets/_Project/Input/HacHoControls.inputactions";

        [MenuItem("HacHo/UI/Tạo cảnh menu chính", priority = 300)]
        public static void BuildMainMenuScene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            // An existing menu scene may be hand edited: never rebuild over it.
            if (File.Exists(MainMenuPath))
            {
                Debug.Log("[HacHo] " + MainMenuPath + " đã có, giữ nguyên.");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(MainMenuPath));
            StringTable table = MergeStrings();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6.75f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = DongHoPalette.DenThan;
            cameraGo.AddComponent<AudioListener>();

            new GameObject("SaveService").AddComponent<SaveService>();
            new GameObject("MainMenu").AddComponent<MainMenuController>().Configure(LoadActions(), table);

            M4AudioBuilder.BuildInto(null);
            new GameObject("DiepFlecks").AddComponent<DiepFlecks>().Configure(M4VfxBuilder.EnsureLibrary());

            EditorSceneManager.SaveScene(scene, MainMenuPath);
        }

        /// <summary>
        /// Adds pause, summary, notebook and an empty checkpoint registry. The caller registers the
        /// stage's checkpoints on the returned object's <see cref="CheckpointRegistry"/>.
        /// </summary>
        public static StageMenus BuildInto(Transform parent, float originX = 0f, string stageId = "man1_ha_de")
        {
            var go = new GameObject("StageMenus");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(originX, 0f, 0f);
            go.AddComponent<CheckpointRegistry>();
            var menus = go.AddComponent<StageMenus>();
            menus.Configure(LoadActions(), MergeStrings(), stageId);
            return menus;
        }

        [MenuItem("HacHo/UI/Thêm cảnh vào Build Settings", priority = 301)]
        public static void AddScenesToBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            AddScene(scenes, MainMenuPath, 0); // first, so a build starts in the menu
            AddScene(scenes, StagePath, scenes.Count);
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        /// <summary>Adds the missing menu rows to the string table; existing rows are not touched.</summary>
        [MenuItem("HacHo/UI/Bổ sung chuỗi menu", priority = 302)]
        public static StringTable MergeStrings()
        {
            var table = AssetDatabase.LoadAssetAtPath<StringTable>(M3StoryDataBuilder.StringTablePath);
            if (table == null)
            {
                Directory.CreateDirectory(M3StoryDataBuilder.StoryDir);
                AssetDatabase.Refresh();
                table = ScriptableObject.CreateInstance<StringTable>();
                AssetDatabase.CreateAsset(table, M3StoryDataBuilder.StringTablePath);
            }

            List<StringTableEntry> merged = MenuStrings.MergeMissing(table.Entries);
            if (merged.Count != table.Entries.Count)
            {
                table.SetEntries(merged);
                EditorUtility.SetDirty(table);
                AssetDatabase.SaveAssets();
            }

            return table;
        }

        private static void AddScene(List<EditorBuildSettingsScene> scenes, string path, int index)
        {
            if (!File.Exists(path) || scenes.Exists(s => s.path == path)) return;
            scenes.Insert(index, new EditorBuildSettingsScene(path, true));
        }

        private static InputActionAsset LoadActions() => AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
    }
}
