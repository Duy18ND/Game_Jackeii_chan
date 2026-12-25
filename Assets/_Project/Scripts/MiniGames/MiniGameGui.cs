using UnityEngine;

namespace HacHo
{
    /// <summary>Grey-box IMGUI helpers shared by the mini games.</summary>
    internal static class MiniGameGui
    {
        private static GUIStyle _style;

        public static void Label(float centerY, string text, int size, Color color)
        {
            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label) { font = GameFont.Get(), alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            }

            _style.fontSize = size;
            _style.normal.textColor = color;
            GUI.Label(new Rect(0f, centerY - size, Screen.width, size * 2f), text, _style);
        }

        public static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
