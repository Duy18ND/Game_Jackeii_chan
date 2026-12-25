using System;

namespace HacHo
{
    /// <summary>Numbers of the pot strike game (SPEC_M2 section 5). Edited through PotStrikeConfig.</summary>
    [Serializable]
    public class PotStrikeSettings
    {
        /// <summary>One entry per round: seconds between two mo beats.</summary>
        public float[] beatIntervals = { 0.8f, 0.65f, 0.5f };
        /// <summary>Beats that are heard; the press is due one interval after the last one.</summary>
        public int heardBeats = 4;

        public float easyWindowSeconds = 0.15f;
        public float normalWindowSeconds = 0.10f;
        public float hardWindowSeconds = 0.07f;

        public float swingSeconds = 1.5f;
        public float darkenSeconds = 1.0f;
        public float firstBeatDelaySeconds = 0.5f;
        /// <summary>After the window closes, a press is still reported as late for this long.</summary>
        public float lateGraceSeconds = 0.4f;
        public float feedbackSeconds = 1.6f;
        public float beatIconSeconds = 0.15f;

        public int coinsPerPot = 20;

        public float WindowFor(DifficultyLevel level)
        {
            switch (level)
            {
                case DifficultyLevel.Easy: return easyWindowSeconds;
                case DifficultyLevel.Hard: return hardWindowSeconds;
                default: return normalWindowSeconds;
            }
        }
    }
}
