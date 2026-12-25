namespace HacHo
{
    /// <summary>One fighter standing on a boat, as the tilt rules see him.</summary>
    public readonly struct BoatRider
    {
        /// <summary>-1 at the left edge, 0 in the middle, 1 at the right edge.</summary>
        public readonly float Offset;
        public readonly float Weight;
        /// <summary>Standing long at the edge makes the boat lean further.</summary>
        public readonly bool BuildsLean;
        public readonly bool CanSlip;

        public BoatRider(float offset, float weight, bool buildsLean, bool canSlip)
        {
            Offset = offset < -1f ? -1f : offset > 1f ? 1f : offset;
            Weight = weight;
            BuildsLean = buildsLean;
            CanSlip = canSlip;
        }
    }
}
