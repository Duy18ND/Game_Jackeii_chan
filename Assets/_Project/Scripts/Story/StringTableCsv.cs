using System;
using System.Collections.Generic;
using System.Text;

namespace HacHo
{
    /// <summary>
    /// CSV text (columns key,vi) for translators. Lives in the runtime assembly so EditMode tests can reach it.
    /// Reading also accepts ';' as separator, which spreadsheet apps write under a Vietnamese locale.
    /// </summary>
    public static class StringTableCsv
    {
        private const string KeyColumn = "key";
        private const string ViColumn = "vi";

        public static string Write(IReadOnlyList<StringTableEntry> entries)
        {
            var csv = new StringBuilder();
            csv.Append(KeyColumn).Append(',').Append(ViColumn).Append("\r\n");
            foreach (StringTableEntry entry in entries)
            {
                AppendField(csv, entry.key);
                csv.Append(',');
                AppendField(csv, entry.vi);
                csv.Append("\r\n");
            }

            return csv.ToString();
        }

        /// <summary>Throws <see cref="FormatException"/> on a bad header, open quote, empty or repeated key.</summary>
        public static List<StringTableEntry> Read(string csv)
        {
            if (csv == null) throw new FormatException("CSV rỗng.");
            if (csv.Length > 0 && csv[0] == '\uFEFF') csv = csv.Substring(1);

            char separator = csv.StartsWith(KeyColumn + ";", StringComparison.OrdinalIgnoreCase) ? ';' : ',';
            List<List<string>> rows = Split(csv, separator);
            if (rows.Count == 0) throw new FormatException("CSV rỗng.");

            int keyIndex = IndexOf(rows[0], KeyColumn);
            int viIndex = IndexOf(rows[0], ViColumn);
            if (keyIndex < 0 || viIndex < 0) throw new FormatException("Dòng đầu phải có cột key và vi.");

            var entries = new List<StringTableEntry>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                string key = keyIndex < row.Count ? row[keyIndex].Trim() : "";
                string vi = viIndex < row.Count ? row[viIndex] : "";
                if (key.Length == 0)
                {
                    if (vi.Length == 0) continue; // spreadsheet padding rows
                    throw new FormatException($"Dòng {i + 1}: thiếu key.");
                }

                if (!seen.Add(key)) throw new FormatException($"Dòng {i + 1}: trùng key '{key}'.");
                entries.Add(new StringTableEntry(key, vi));
            }

            return entries;
        }

        private static void AppendField(StringBuilder csv, string value)
        {
            if (string.IsNullOrEmpty(value)) return;

            bool quote = value.IndexOfAny(new[] { ',', ';', '"', '\r', '\n' }) >= 0
                         || value[0] == ' ' || value[value.Length - 1] == ' ';
            if (quote) csv.Append('"').Append(value.Replace("\"", "\"\"")).Append('"');
            else csv.Append(value);
        }

        private static int IndexOf(List<string> header, string column)
        {
            for (int i = 0; i < header.Count; i++)
            {
                if (string.Equals(header[i].Trim(), column, StringComparison.OrdinalIgnoreCase)) return i;
            }

            return -1;
        }

        private static List<List<string>> Split(string csv, char separator)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < csv.Length; i++)
            {
                char c = csv[i];
                if (c == '\r') // line breaks are stored as '\n', inside quotes too
                {
                    if (i + 1 < csv.Length && csv[i + 1] == '\n') continue;
                    c = '\n';
                }

                if (quoted)
                {
                    if (c != '"') field.Append(c);
                    else if (i + 1 < csv.Length && csv[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else quoted = false;
                }
                else if (c == '"' && field.Length == 0) quoted = true;
                else if (c == separator) EndField(row, field);
                else if (c == '\n')
                {
                    EndField(row, field);
                    rows.Add(row);
                    row = new List<string>();
                }
                else field.Append(c);
            }

            if (quoted) throw new FormatException("Thiếu dấu ngoặc kép đóng.");
            if (field.Length > 0 || row.Count > 0)
            {
                EndField(row, field);
                rows.Add(row);
            }

            return rows;
        }

        private static void EndField(List<string> row, StringBuilder field)
        {
            row.Add(field.ToString());
            field.Length = 0;
        }
    }
}
