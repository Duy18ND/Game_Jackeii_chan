using System;

namespace HacHo
{
    /// <summary>End-of-stage numbers (GDD v2 §15.2). Tâm is deliberately absent.</summary>
    public readonly struct StageSummary
    {
        public readonly double Seconds;
        public readonly int Spared;
        public readonly int PagesFound;
        public readonly int PagesTotal;
        public readonly int Quests;

        private StageSummary(double seconds, int spared, int pagesFound, int pagesTotal, int quests)
        {
            Seconds = seconds;
            Spared = spared;
            PagesFound = pagesFound;
            PagesTotal = pagesTotal;
            Quests = quests;
        }

        public static StageSummary Build(SaveData data, string stageId, in StageBaseline start)
        {
            int[] pages = MenuCatalog.PagesOfStage(stageId);
            if (data == null) return new StageSummary(0d, 0, 0, pages.Length, 0);

            int found = 0;
            foreach (int page in pages)
            {
                if (Array.IndexOf(data.unlockedPageIds, MenuCatalog.PageId(page)) >= 0) found++;
            }

            return new StageSummary(
                Math.Max(0d, data.playTimeSeconds - start.PlayTimeSeconds),
                Math.Max(0, data.sparedEnemiesCount - start.Spared),
                found, pages.Length,
                Math.Max(0, data.completedQuestIds.Length - start.Quests));
        }
    }
}
