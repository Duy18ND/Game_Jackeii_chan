using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M3-08 / M4-06: creates the string table rows and the story sequences of the first release, only when
    /// missing, so hand edits are never overwritten. The one upgrade is the untouched 3-panel placeholder of
    /// man1_mo_dau. A panel that has no picture yet gets one when its painting exists. No scene is touched.
    /// Captions follow Design_v2/COT_TRUYEN_MO_DAU.md and Design/docs/02_COT_TRUYEN.md.
    /// </summary>
    [InitializeOnLoad]
    internal static class M3StoryDataBuilder
    {
        internal const string StoryDir = "Assets/_Project/Data/Story";
        internal const string StringTablePath = StoryDir + "/StringTable_vi.asset";
        private const string VersionPrefKey = "HacHo.M3StoryData.Version";
        private const string BuildVersion = "M4_story_v2";
        private const string UpgradableId = "man1_mo_dau";
        private const int PlaceholderPanelCount = 3;

        private sealed class Panel
        {
            public readonly int Sheet;
            public readonly string Image; // file name in Art/Story without extension, null = no painting yet
            public readonly string Caption;

            public Panel(int sheet, string image, string caption)
            {
                Sheet = sheet;
                Image = image;
                Caption = caption;
            }
        }

        private sealed class Sequence
        {
            public readonly string Id;
            public readonly Panel[] Panels;

            public Sequence(string id, params Panel[] panels)
            {
                Id = id;
                Panels = panels;
            }
        }

        // TODO(thiết kế): all captions are drafts from the proposed script and need the user's approval.
        // TODO(thiết kế): the script has no sheets before stage 2 and stage 3; one short bridge panel each.
        private static readonly Sequence[] Sequences =
        {
            new Sequence("man1_mo_dau",
                new Panel(0, "ke_mo_dau_to0", "Có những keo vật mà người thắng cũng không vui. (tạm)"),
                new Panel(1, "ke_mo_dau_to1", "Làng Hạ Đê nằm dưới chân đê.\nMỗi mùa hội, sới vật mở cho mọi trai làng. (tạm)"),
                new Panel(2, "ke_mo_dau_to2", "Chỉ bài Hắc Hổ quyền là khóa trong hòm.\nLệ làng: mỗi đời truyền cho một người. (tạm)"),
                new Panel(3, "ke_mo_dau_to3", "Đời này, ông chọn Trường.\nTrường chưa bao giờ hỏi vì sao lại là mình. (tạm)"),
                new Panel(4, "ke_mo_dau_to4", "Lam cũng tập từ nhỏ, chẳng kém anh.\nÔng bảo: \"Mỗi đời một người.\" (tạm)"),
                new Panel(5, "ke_mo_dau_to5", "Đêm trước hội, Lam ngồi rất lâu bên chiếc hòm.\nKhông ai để ý. (tạm)"),
                new Panel(6, "ke_mo_dau_to6", "Sáng hôm sau, trống mở hội vang khắp đồng chiêm. (tạm)")),
            new Sequence("man1_ket",
                new Panel(1, "ke_sau_man1_to1", "Người Thập Bát Môn đã cướp cuốn quyền phổ. (tạm)"),
                new Panel(2, "ke_sau_man1_to2", "Ông bị thương khi giữ chiếc hòm. (tạm)"),
                new Panel(3, "ke_sau_man1_to3", "Và Lam không còn ở làng nữa. (tạm)"),
                new Panel(4, "ke_sau_man1_to4", "Ông: \"Đi tìm em mày. Đưa nó về.\" (tạm)"),
                new Panel(5, "ke_sau_man1_to5", "Trường: \"Cháu sẽ cứu em về.\" (tạm)")),
            new Sequence("man2_mo_dau",
                new Panel(1, null, "Trường theo dấu người Thập Bát Môn\nxuống Bến Vạn, giữa ngày chợ phiên. (tạm)")),
            new Sequence("man2_ket",
                new Panel(1, "ke_sau_man2_to1", "Trang thứ nhất. Hổ Xuất Sơn. (tạm)"),
                new Panel(2, "ke_sau_man2_to2", "Trường: \"Ông có thấy một cô gái bị chúng bắt đi không?\" (tạm)"),
                // Sheet 3 (the ferryman shakes his head) is not painted: same conversation, same picture.
                new Panel(3, "ke_sau_man2_to2", "Lái đò: \"Bắt đâu. Cô ấy tự bước lên thuyền.\nCòn trả tiền đò cho tôi.\" (tạm)"),
                new Panel(4, "ke_sau_man2_to4", "Trường không nói gì nữa. (tạm)")),
            new Sequence("hoi_tuong_mo_dau",
                new Panel(1, "ke_truoc_hoi_tuong_to1", "Dải vải tập của Lam. Trường nhận ra nét chữ thêu. (tạm)"),
                new Panel(2, null, "Nhiều năm trước, bên bờ ao sau nhà… (tạm)")),
            new Sequence("hoi_tuong_ket",
                new Panel(1, null, "Ông: \"Võ này mỗi đời một người. Không phải đời cháu.\" (tạm)"),
                new Panel(2, null, "Lam không khóc. Lam chỉ chép lại một trang. (tạm)"),
                new Panel(3, null, "Trang thứ ba. Hổ Trảo. Chữ của Lam. (tạm)")),
            new Sequence("man3_mo_dau",
                new Panel(1, null, "Rời Bến Vạn, Trường đi tiếp ra Cồn Muối,\nnơi bãi muối nằm cạnh rừng sú vẹt. (tạm)")),
            new Sequence("man3_ket",
                new Panel(1, null, "Lam: \"Lưng em chạm đất rồi. Anh thắng.\" (tạm)"),
                new Panel(2, null, "Trường: \"Về với ông đi.\nÔng chỉ sợ em bị người ta lợi dụng.\" (tạm)"),
                new Panel(3, null, "Lam: \"Anh được dạy vì anh là anh.\nCòn em phải tự đi mà tìm.\" (tạm)"),
                new Panel(4, null, "Lam: \"Em không đứng ngoài sới nữa.\" (tạm)"),
                new Panel(5, null, "Còn tiếp. (tạm)"))
        };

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
        internal static void EnsureAll()
        {
            Directory.CreateDirectory(StoryDir);
            AssetDatabase.Refresh();

            EnsureStrings();
            foreach (Sequence spec in Sequences) EnsureSequence(spec);

            AssetDatabase.SaveAssets();
        }

        /// <summary>The asset of a sequence created by <see cref="EnsureAll"/>, e.g. "man1_ket".</summary>
        internal static StorySequenceDef LoadSequence(string id) =>
            AssetDatabase.LoadAssetAtPath<StorySequenceDef>($"{StoryDir}/{id}.asset");

        private static string CaptionKey(Sequence sequence, Panel panel) => $"story.{sequence.Id}.to{panel.Sheet}";

        /// <summary>Adds the missing rows; a row that is already in the table is never touched.</summary>
        private static void EnsureStrings()
        {
            var table = AssetDatabase.LoadAssetAtPath<StringTable>(StringTablePath);
            if (table == null)
            {
                table = ScriptableObject.CreateInstance<StringTable>();
                AssetDatabase.CreateAsset(table, StringTablePath);
            }

            var entries = new List<StringTableEntry>(table.Entries);
            var keys = new HashSet<string>();
            foreach (StringTableEntry entry in entries) keys.Add(entry.key);

            int before = entries.Count;
            void Add(string key, string text)
            {
                if (keys.Add(key)) entries.Add(new StringTableEntry(key, text));
            }

            Add(StoryPanelPlayer.AdvanceHintKey, "J / Enter / nút A: xem tiếp");
            Add(StoryPanelPlayer.SkipHintKey, "Giữ để bỏ qua");
            foreach (Sequence sequence in Sequences)
            {
                foreach (Panel panel in sequence.Panels) Add(CaptionKey(sequence, panel), panel.Caption);
            }

            if (entries.Count == before) return;
            table.SetEntries(entries);
            EditorUtility.SetDirty(table);
        }

        private static void EnsureSequence(Sequence spec)
        {
            StorySequenceDef sequence = LoadSequence(spec.Id);
            if (sequence == null)
            {
                sequence = ScriptableObject.CreateInstance<StorySequenceDef>();
                sequence.id = spec.Id;
                Fill(sequence, spec);
                AssetDatabase.CreateAsset(sequence, $"{StoryDir}/{spec.Id}.asset");
                return;
            }

            if (spec.Id == UpgradableId && IsOldPlaceholder(sequence))
            {
                sequence.panels.Clear();
                Fill(sequence, spec);
                EditorUtility.SetDirty(sequence);
                return;
            }

            // A painting that arrived after the asset was made. An assigned picture is never replaced.
            foreach (StoryPanelDef panel in sequence.panels)
            {
                if (panel.image != null) continue;
                foreach (Panel source in spec.Panels)
                {
                    if (source.Image == null || panel.captionKey != CaptionKey(spec, source)) continue;
                    panel.image = LoadPainting(source.Image);
                    if (panel.image != null) EditorUtility.SetDirty(sequence);
                }
            }
        }

        /// <summary>The v1 opening: exactly three panels, its own keys, no picture.</summary>
        private static bool IsOldPlaceholder(StorySequenceDef sequence)
        {
            if (sequence.panels.Count != PlaceholderPanelCount) return false;
            for (int i = 0; i < PlaceholderPanelCount; i++)
            {
                StoryPanelDef panel = sequence.panels[i];
                if (panel.image != null || panel.captionKey != $"story.{UpgradableId}.{i + 1}") return false;
            }

            return true;
        }

        private static void Fill(StorySequenceDef sequence, Sequence spec)
        {
            for (int i = 0; i < spec.Panels.Length; i++)
            {
                Panel panel = spec.Panels[i];
                sequence.panels.Add(new StoryPanelDef
                {
                    id = $"{spec.Id}_{i + 1}",
                    image = panel.Image == null ? null : LoadPainting(panel.Image),
                    captionKey = CaptionKey(spec, panel)
                });
            }
        }

        private static Sprite LoadPainting(string name)
        {
            string path = ArtImportPostprocessor.StoryRoot + name + ".png";
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[HacHo Story] Thiếu tranh: {path}");
                return null;
            }

            // The picture may have been imported before the Story rule compiled.
            if (ArtImportPostprocessor.StoryArtNeedsReimport(path))
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
