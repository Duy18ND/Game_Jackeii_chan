using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>Grey-box IMGUI list shared by the village and shop menus.</summary>
    internal static class RestMenuGui
    {
        public static void Draw(string title, IReadOnlyList<string> rows, int selected, string footer)
        {
            float top = Screen.height * 0.2f;
            float height = 130f + rows.Count * 34f;
            MiniGameGui.Fill(new Rect(Screen.width * 0.15f, top, Screen.width * 0.7f, height),
                new Color(0f, 0f, 0f, 0.8f));
            MiniGameGui.Label(top + 30f, title, 24, DongHoPalette.VangHoaHoe);
            for (int i = 0; i < rows.Count; i++)
            {
                MiniGameGui.Label(top + 75f + i * 34f, i == selected ? "> " + rows[i] + " <" : rows[i], 18,
                    i == selected ? DongHoPalette.VangHoaHoe : DongHoPalette.TrangDiep);
            }

            MiniGameGui.Label(top + height - 25f, footer, 16, DongHoPalette.TrangDiep);
        }
    }
}
