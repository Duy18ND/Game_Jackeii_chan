namespace HacHo
{
    /// <summary>
    /// M4-05: ring pulses of the four drum cues, on the same beats as DrumCueService's synthesized strikes.
    /// Reduced flashing: one pulse per cue (colour and size still tell them apart).
    /// </summary>
    public static class DrumPulsePattern
    {
        private static readonly float[] VaoThe = { 0f, 0.11f, 0.22f };
        private static readonly float[] QuaNguy = { 0f, 0.28f };
        private static readonly float[] SapNga = { 0f, 0.09f, 0.17f, 0.24f, 0.30f, 0.35f };
        private static readonly float[] Single = { 0f };
        private static readonly float[] None = new float[0];

        public static float[] Times(DrumCueType cue, bool reducedFlashing)
        {
            if (cue == DrumCueType.None) return None;
            if (reducedFlashing) return Single;
            switch (cue)
            {
                case DrumCueType.VaoThe: return VaoThe;
                case DrumCueType.QuaNguy: return QuaNguy;
                case DrumCueType.SapNga: return SapNga;
                default: return Single;
            }
        }

        public static float Scale(DrumCueType cue)
        {
            switch (cue)
            {
                case DrumCueType.VaoThe: return 0.7f;
                case DrumCueType.QuaNguy: return 0.9f;
                case DrumCueType.SapNga: return 0.75f;
                default: return 1.4f;
            }
        }
    }
}
