using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M3-08: translator CSV export/import. Works on the StringTable selected in the Project window,
    /// otherwise on the default Vietnamese table.
    /// </summary>
    internal static class StoryStringTableTools
    {
        [MenuItem("HacHo/Story/Xuất bảng chuỗi (CSV)", priority = 200)]
        private static void Export()
        {
            StringTable table = FindTable();
            if (table == null) return;

            string path = EditorUtility.SaveFilePanel("Xuất bảng chuỗi", "", table.name + ".csv", "csv");
            if (string.IsNullOrEmpty(path)) return;

            File.WriteAllText(path, StringTableCsv.Write(table.Entries), new UTF8Encoding(true)); // BOM for Excel
            Debug.Log($"[HacHo] Đã xuất {table.Entries.Count} chuỗi: {path}");
        }

        [MenuItem("HacHo/Story/Nhập bảng chuỗi (CSV)", priority = 201)]
        private static void Import()
        {
            StringTable table = FindTable();
            if (table == null) return;

            string path = EditorUtility.OpenFilePanel("Nhập bảng chuỗi", "", "csv");
            if (string.IsNullOrEmpty(path)) return;

            List<StringTableEntry> entries;
            try
            {
                // Strict UTF-8: a file saved in an ANSI code page must fail instead of losing diacritics.
                entries = StringTableCsv.Read(File.ReadAllText(path, new UTF8Encoding(true, true)));
            }
            catch (Exception e) when (e is FormatException || e is IOException || e is DecoderFallbackException)
            {
                EditorUtility.DisplayDialog("Nhập bảng chuỗi", "Không nhập được (cần CSV UTF-8).\n" + e.Message, "Đóng");
                return;
            }

            bool confirmed = EditorUtility.DisplayDialog("Nhập bảng chuỗi",
                $"Thay {table.Entries.Count} chuỗi trong {table.name} bằng {entries.Count} chuỗi từ file?", "Nhập", "Hủy");
            if (!confirmed) return;

            Undo.RecordObject(table, "Import string table");
            table.SetEntries(entries);
            EditorUtility.SetDirty(table);
            AssetDatabase.SaveAssets();
            Debug.Log($"[HacHo] Đã nhập {entries.Count} chuỗi vào {table.name}.");
        }

        private static StringTable FindTable()
        {
            var table = Selection.activeObject as StringTable;
            if (table == null) table = AssetDatabase.LoadAssetAtPath<StringTable>(M3StoryDataBuilder.StringTablePath);
            if (table == null)
            {
                EditorUtility.DisplayDialog("Bảng chuỗi", "Chưa có " + M3StoryDataBuilder.StringTablePath, "Đóng");
            }

            return table;
        }
    }
}
