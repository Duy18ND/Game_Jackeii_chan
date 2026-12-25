using System;

namespace HacHo
{
    /// <summary>Numbers of the sampan race (GDD v2 §14.3). Edited through BoatRaceConfig.</summary>
    [Serializable]
    public class BoatRaceSettings
    {
        public float durationSeconds = 90f;
        public float courseLength = 85f;
        /// <summary>Seconds between two beats of the rowing drum.</summary>
        public float beatSeconds = 0.7f;
        /// <summary>A stroke this close to a beat is on the beat (Normal).</summary>
        public float beatWindowSeconds = 0.13f;
        public float easyWindowScale = 1.4f;
        public float hardWindowScale = 0.75f;
        public float onBeatDistance = 1f;
        public float offBeatDistance = 0.4f;

        public float firstBranchSeconds = 12f;
        public float branchIntervalSeconds = 11f;
        /// <summary>How long a branch is announced before it arrives.</summary>
        public float branchWarnSeconds = 1.5f;
        public float branchLostDistance = 4f;
        public float branchStunSeconds = 1f;

        public int rewardCoins = 40;
        public int rewardQiPotions = 1;

        public float WindowFor(DifficultyLevel level)
        {
            switch (level)
            {
                case DifficultyLevel.Easy: return beatWindowSeconds * easyWindowScale;
                case DifficultyLevel.Hard: return beatWindowSeconds * hardWindowScale;
                default: return beatWindowSeconds;
            }
        }
    }
}
