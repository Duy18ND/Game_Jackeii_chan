using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>IMGUI drawing of a <see cref="MenuStack"/>, same stack as the HUD. Mouse clicks work too.</summary>
    public sealed class MenuRenderer
    {
        private const float ReferenceHeight = 720f;
        private const float RowHeight = 34f;
        private const int VisibleRows = 13;

        private GUIStyle _title;
        private GUIStyle _row;
        private Font _font;
        private int _first;

        public void Draw(MenuStack menu, Font font, string hint, Action<int> onClick)
        {
            if (!menu.IsOpen) return;
            EnsureStyles(font);

            float scale = Screen.height / ReferenceHeight;
            _title.fontSize = Mathf.RoundToInt(32f * scale);
            _row.fontSize = Mathf.RoundToInt(20f * scale);

            Color previous = GUI.color;
            Block(new Rect(0f, 0f, Screen.width, Screen.height), DongHoPalette.DenThan, 0.75f);
            float width = Mathf.Min(Screen.width - 24f, 820f * scale);
            var panel = new Rect((Screen.width - width) * 0.5f, 40f * scale, width, Screen.height - 80f * scale);
            Block(panel, DongHoPalette.TrangDiep, 1f);
            GUI.color = Color.white;

            _title.normal.textColor = DongHoPalette.DoSon;
            GUI.Label(new Rect(panel.x, panel.y + 8f * scale, panel.width, 46f * scale), menu.Page.Title, _title);

            int count = menu.Page.Items.Count;
            int selected = menu.Selected;
            // Keep the selection in view; a page of plain text has none and starts at the top.
            if (selected >= 0 && selected < count && menu.Page.Items[selected].IsSelectable)
                _first = Mathf.Clamp(_first, selected - VisibleRows + 1, selected);
            _first = Mathf.Clamp(_first, 0, Mathf.Max(0, count - VisibleRows));

            float y = panel.y + 64f * scale;
            for (int i = _first; i < count && i < _first + VisibleRows; i++)
            {
                MenuItemModel item = menu.Page.Items[i];
                var rect = new Rect(panel.x + 24f * scale, y, panel.width - 48f * scale, RowHeight * scale);
                if (i == selected && item.IsSelectable) Block(rect, DongHoPalette.VangHoaHoe, 1f);
                GUI.color = Color.white;
                _row.normal.textColor = item.IsSelectable ? DongHoPalette.DenThan : DongHoPalette.NauDat;
                GUI.Label(rect, item.Label, _row);
                if (item.IsSelectable && GUI.Button(rect, GUIContent.none, GUIStyle.none)) onClick?.Invoke(i);
                y += RowHeight * scale;
            }

            _row.normal.textColor = DongHoPalette.NauDat;
            GUI.Label(new Rect(panel.x, panel.yMax - 34f * scale, panel.width, 30f * scale), hint, _row);
            GUI.color = previous;
        }

        private void EnsureStyles(Font font)
        {
            if (_row != null) return;

            if (font == null)
                font = _font != null ? _font : _font = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Tahoma", "Arial" }, 20);
            _title = new GUIStyle(GUI.skin.label) { font = font, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            _row = new GUIStyle(GUI.skin.label) { font = font, alignment = TextAnchor.MiddleCenter, wordWrap = false };
        }

        private static void Block(Rect rect, Color color, float alpha)
        {
            color.a *= alpha;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
        }
    }
}
