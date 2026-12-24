namespace HacHo
{
    /// <summary>What the slot selection menu needs. Data fields are only meaningful when State is Ok.</summary>
    public readonly struct SaveSlotSummary
    {
        public readonly int SlotIndex;
        public readonly SaveResult State;
        public readonly string StageId;
        public readonly string CheckpointId;
        public readonly DifficultyLevel Difficulty;
        public readonly int Coins;
        public readonly double PlayTimeSeconds;
        public readonly long SavedAtUtcTicks;

        public bool IsEmpty => State == SaveResult.Empty;

        public SaveSlotSummary(int slotIndex, SaveResult state, SaveData data = null)
        {
            SlotIndex = slotIndex;
            State = state;
            StageId = data?.stageId ?? "";
            CheckpointId = data?.checkpointId ?? "";
            Difficulty = data?.difficulty ?? DifficultyLevel.Normal;
            Coins = data?.coins ?? 0;
            PlayTimeSeconds = data?.playTimeSeconds ?? 0d;
            SavedAtUtcTicks = data?.savedAtUtcTicks ?? 0L;
        }
    }
}
