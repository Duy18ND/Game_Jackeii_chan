using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Player options shared by all save slots. Field names are the JSON schema.</summary>
    [Serializable]
    public class GameSettings
    {
        // TODO(thiết kế): default volumes and the 10% slider step are not in the design.
        public float masterVolume = 1f;
        public float musicVolume = 0.8f;
        public float sfxVolume = 1f;
        public bool drumIcons = true;
        public bool subtitles = true;
        public bool reducedFlashing;

        /// <summary>Difficulty offered to a new game; a running session keeps its own in SaveData.</summary>
        public DifficultyLevel difficulty = DifficultyLevel.Normal;

        public List<KeyOverride> keys = new List<KeyOverride>();

        public void Sanitize()
        {
            masterVolume = Clamp01(masterVolume);
            musicVolume = Clamp01(musicVolume);
            sfxVolume = Clamp01(sfxVolume);
            if (difficulty < DifficultyLevel.Easy || difficulty > DifficultyLevel.Hard) difficulty = DifficultyLevel.Normal;
            keys ??= new List<KeyOverride>();
            keys.RemoveAll(k => k == null || string.IsNullOrEmpty(k.slot) || string.IsNullOrEmpty(k.path));
        }

        /// <summary>One slider step of 10%, snapped so repeated steps do not drift.</summary>
        public static float StepVolume(float value, int direction) =>
            Clamp01((float)Math.Round(value * 10f + Math.Sign(direction)) / 10f);

        private static float Clamp01(float v) => float.IsNaN(v) ? 1f : Math.Max(0f, Math.Min(1f, v));
    }
}
