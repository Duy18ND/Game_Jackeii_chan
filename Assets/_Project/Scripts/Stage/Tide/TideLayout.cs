namespace HacHo
{
    /// <summary>
    /// Grey-box measures of the two tide places, relative to their left edge and the ground.
    /// Kept out of the editor builder so M6StageTests can check that they can be jumped.
    /// </summary>
    public static class TideLayout
    {
        public const float Thickness = 0.4f;

        // 3b, rừng sú vẹt: pieces are { left, right }. Roots stand on the mud; bridges leave room to walk under.
        public const float MangroveWidth = 41f;
        public const float MangroveHighWater = 1.3f;
        public const float RootTop = 1.6f;
        public const float BridgeTop = 3.6f;

        public static readonly float[][] Roots =
        {
            new[] { 2f, 4.5f }, new[] { 14.5f, 17f }, new[] { 19.5f, 22f }, new[] { 24.5f, 27f }, new[] { 37f, 39f }
        };

        public static readonly float[][] Bridges = { new[] { 5f, 14f }, new[] { 27.5f, 36.5f } };

        // 3e, kho muối: at high water the raft lifts Truong to the beam that holds page 5.
        public const float StoreWidth = 16f;
        public const float StoreWaterLeft = 2f;
        public const float StoreWaterRight = 13.5f;
        public const float StoreHighWater = 2.4f;
        public const float RaftLeft = 4f;
        public const float RaftRight = 7f;
        public const float RaftRestTop = 0.35f;
        public const float RaftFreeboard = 0.2f;
        /// <summary>A full body width past the raft: a rider on its edge must not be lifted into the beam.</summary>
        public const float BeamLeft = 8.2f;
        /// <summary>Past the water, so he can always drop down on the far side.</summary>
        public const float BeamRight = 15f;
        public const float BeamTop = 4.4f;
        public const float PageX = 12f;
    }
}
