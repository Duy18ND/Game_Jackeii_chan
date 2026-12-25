using System;

namespace HacHo
{
    /// <summary>Numbers of the stilt walk (GDD v2 §14.3). Edited through StiltWalkConfig.</summary>
    [Serializable]
    public class StiltWalkSettings
    {
        public float durationSeconds = 60f;
        public float courseLength = 45f;
        public float walkSpeed = 1f;
        /// <summary>Tilt is normalised: falls when it reaches -1 or +1.</summary>
        public float instability = 0.9f;
        public float controlStrength = 1.6f;
        public float damping = 1.4f;
        public float windStrength = 0.55f;
        public float windPeriodSeconds = 7f;
        public float waveStrength = 1.1f;
        public float waveIntervalSeconds = 6f;
        public float waveSeconds = 0.6f;
        public float easyForceScale = 0.7f;
        public float hardForceScale = 1.25f;
        public float fallLostDistance = 4f;
        public float fallRecoverSeconds = 1.5f;

        public int rewardCoins = 40;

        public float ForceScaleFor(DifficultyLevel level)
        {
            switch (level)
            {
                case DifficultyLevel.Easy: return easyForceScale;
                case DifficultyLevel.Hard: return hardForceScale;
                default: return 1f;
            }
        }
    }
}
