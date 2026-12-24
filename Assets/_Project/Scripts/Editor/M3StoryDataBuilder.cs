using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M3-08: creates the placeholder string table and the opening sequence of stage 1, only when missing,
    /// so hand edits are never overwritten. No scene is touched.
    /// </summary>
    [InitializeOnLoad]
    internal static class M3StoryDataBuilder
    {
        internal const string StoryDir = "Assets/_Project/Data/Story";
        internal const string StringTablePath = StoryDir + "/StringTable_vi.asset";
        private const string SequencePath = StoryDir + "/man1_mo_dau.asset";
        private const string VersionPrefKey = "HacHo.M3StoryData.Version";
        private const string BuildVersion = "M3_story_v1";

        static M3StoryDataBuilder()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += AutoBuildOnce;
        }

        private static void AutoBuildOnce()
        {
            if (EditorPrefs.GetString(VersionPrefKey, "") == BuildVersion) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += AutoBuildOnce;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            EnsureAll();
            EditorPrefs.SetString(VersionPrefKey, BuildVersion);
        }

        [MenuItem("HacHo/Story/Tạo dữ liệu tranh kể còn thiếu", priority = 210)]
        private static void EnsureAll()
        {
            Directory.CreateDirectory(StoryDir);
            AssetDatabase.Refresh();

            if (AssetDatabase.LoadAssetAtPath<StringTable>(StringTablePath) == null)
            {
                var table = ScriptableObject.CreateInstance<StringTable>();
                table.SetEntries(PlaceholderStrings());
                AssetDatabase.CreateAsset(table, StringTablePath);
            }

            if (AssetDatabase.LoadAssetAtPath<StorySequenceDef>(SequencePath) == null)
            {
                var sequence = ScriptableObject.CreateInstance<StorySequenceDef>();
                sequence.id = "man1_mo_dau";
                for (int i = 1; i <= 3; i++)
                {
                    sequence.panels.Add(new StoryPanelDef
                    {
                        id = $"man1_mo_dau_{i}",
                        captionKey = $"story.man1_mo_dau.{i}"
                    });
                }

                AssetDatabase.CreateAsset(sequence, SequencePath);
            }

            AssetDatabase.SaveAssets();
        }

        private static List<StringTableEntry> PlaceholderStrings()
        {
            // TODO(thiết kế): placeholder lines after scene 1.0 (02_COT_TRUYEN.md); the real script needs approval.
            return new List<StringTableEntry>
            {
                new StringTableEntry(StoryPanelPlayer.AdvanceHintKey, "J / Enter / nút A: xem tiếp"),
                new StringTableEntry(StoryPanelPlayer.SkipHintKey, "Giữ để bỏ qua"),
                new StringTableEntry("story.man1_mo_dau.1",
                    "Làng Hạ Đê nằm dưới chân đê.\nMùa hội đến, trống vật lại nổi. (tạm)"),
                new StringTableEntry("story.man1_mo_dau.2",
                    "Trường và em gái Lam lớn lên bên sới vật của làng. (tạm)"),
                new StringTableEntry("story.man1_mo_dau.3",
                    "Ông Hắc Hổ khóa cuốn quyền phổ trong hòm,\nchỉ truyền cho một người. (tạm)")
            };
        }
    }
}
