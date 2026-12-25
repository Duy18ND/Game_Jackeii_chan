namespace HacHo
{
    /// <summary>
    /// Where M5BossBuilder puts things, relative to the middle of the 24-unit arena screen. Checked by M5BossTests:
    /// the gap cannot be jumped during the fight, can be after the boss boat has drifted, and the chain reaches the
    /// whole of Truong's boat.
    /// </summary>
    public static class ThuyXaArenaLayout
    {
        public const float TruongBoatX = -5f;
        public const float TruongBoatWidth = 8f;
        public const float BossBoatX = 6.5f;
        public const float BossBoatWidth = 6f;
        public const float BossHomeX = 5f;
        public const float WallX = 11.5f;
        /// <summary>From the previous platform or boat to the next ground.</summary>
        public const float WaterMinX = -10.5f;
        public const float WaterMaxX = 11f;

        public const float TruongBoatMinX = TruongBoatX - TruongBoatWidth * 0.5f;
        public const float TruongBoatMaxX = TruongBoatX + TruongBoatWidth * 0.5f;
        public const float Gap = BossBoatX - BossBoatWidth * 0.5f - TruongBoatMaxX;
        /// <summary>
        /// The 1-unit left wall ends flush with Truong's boat: water left of it could put him back on the previous
        /// platform, outside the locked arena, with no way in again.
        /// </summary>
        public const float LeftWallX = TruongBoatMinX - 0.5f;
    }
}
