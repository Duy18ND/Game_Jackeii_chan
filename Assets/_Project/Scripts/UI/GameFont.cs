using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// The one font of every text the player reads: Be Vietnam Pro (SIL OFL 1.1), shipped with the game.
    /// WebGL and consoles cannot borrow a system font, so nothing may rely on one.
    /// It has no arrow or triangle glyphs: write directions as words.
    /// </summary>
    public static class GameFont
    {
        public const string ResourcePath = "Fonts/BeVietnamPro-Regular";

        private static Font _font;

        /// <summary>Null (Unity's built-in font) only when the file is missing.</summary>
        public static Font Get()
        {
            if (_font != null) return _font;
            _font = Resources.Load<Font>(ResourcePath);
            if (_font == null) Debug.LogError($"[HacHo] Missing font: Resources/{ResourcePath}.ttf");
            return _font;
        }
    }
}
