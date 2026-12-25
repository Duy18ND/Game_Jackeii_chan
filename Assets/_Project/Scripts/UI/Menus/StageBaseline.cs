using System;

namespace HacHo
{
    /// <summary>The session counters when a stage was entered; the summary shows what was added since.</summary>
    public readonly struct StageBaseline
    {
        public readonly double PlayTimeSeconds;
        public readonly int Spared;
        public readonly int Quests;

        public StageBaseline(double playTimeSeconds, int spared, int quests)
        {
            PlayTimeSeconds = playTimeSeconds;
            Spared = spared;
            Quests = quests;
        }

        public static StageBaseline From(SaveData data)
        {
            // In the first stage everything in the save belongs to it, also after "Chơi tiếp".
            // TODO(thiết kế): later stages continued from a checkpoint only count from that point,
            // because the save holds no per-stage counters.
            if (data == null || data.completedStageIds == null || data.completedStageIds.Length == 0)
                return default;
            return new StageBaseline(data.playTimeSeconds, data.sparedEnemiesCount,
                data.completedQuestIds != null ? data.completedQuestIds.Length : 0);
        }
    }
}
