using UnityEngine;

namespace HacHo
{
    public enum TamTier
    {
        Low,
        Medium,
        High
    }

    /// <summary>
    /// Hidden Tâm score tracker matching Design/data/diem_tam.json (0..100, default 50).
    /// </summary>
    public class TamTracker
    {
        public int MinScore { get; }
        public int MaxScore { get; }
        public int LowThreshold { get; }
        public int HighThreshold { get; }
        public int Score { get; private set; }

        public TamTracker(int startScore = 50, int min = 0, int max = 100, int lowBelow = 40, int highFrom = 70)
        {
            MinScore = min;
            MaxScore = max;
            LowThreshold = lowBelow;
            HighThreshold = highFrom;
            Score = Mathf.Clamp(startScore, min, max);
        }

        public TamTier Tier
        {
            get
            {
                if (Score < LowThreshold) return TamTier.Low;
                if (Score >= HighThreshold) return TamTier.High;
                return TamTier.Medium;
            }
        }

        public void Add(int delta)
        {
            Score = Mathf.Clamp(Score + delta, MinScore, MaxScore);
        }

        /// <summary>Sets the score directly (clamped). Used to roll back to an arena snapshot on respawn.</summary>
        public void RestoreScore(int score)
        {
            Score = Mathf.Clamp(score, MinScore, MaxScore);
        }

        public void SpareEnemy(int amount = 2) => Add(amount);
        public void SpareBoss(int amount = 5) => Add(amount);
        public void RescueVillager(int amount = 4) => Add(amount);
        public void LeaveSurrendered(int amount = 1) => Add(amount);
        public void HitSurrendered(int penalty = -5) => Add(penalty);
        public void HitVillager(int penalty = -3) => Add(penalty);
    }
}
