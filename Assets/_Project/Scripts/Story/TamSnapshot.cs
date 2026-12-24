namespace HacHo
{
    /// <summary>
    /// Value copy of the hidden Tâm state, taken when a locked arena starts and restored when
    /// Truong respawns there, so a respawned wave cannot be spared twice for extra Tâm.
    /// </summary>
    public readonly struct TamSnapshot
    {
        public readonly int Score;
        public readonly int SparedEnemiesCount;
        public readonly int OverkillCount;
        public readonly int RescuedVillagersCount;

        public TamSnapshot(int score, int spared, int overkill, int rescued)
        {
            Score = score;
            SparedEnemiesCount = spared;
            OverkillCount = overkill;
            RescuedVillagersCount = rescued;
        }
    }
}
