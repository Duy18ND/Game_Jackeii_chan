namespace HacHo
{
    /// <summary>What an unguarded hit does to a fighter besides damage.</summary>
    public struct HitReaction
    {
        public float HitstunSeconds;
        public float KnockbackScale;

        public HitReaction(float hitstunSeconds, float knockbackScale)
        {
            HitstunSeconds = hitstunSeconds;
            KnockbackScale = knockbackScale;
        }
    }

    /// <summary>
    /// Optional component next to HealthComponent: bosses use it to shrug off light hits (SPEC_M2 §1.3)
    /// or to ignore hits completely for a moment. Fighters without it react as before.
    /// </summary>
    public interface IHitReactionModifier
    {
        /// <summary>True while every hit passes through (no damage, no reaction).</summary>
        bool IgnoresHits { get; }

        HitReaction ModifyHitReaction(in HitInfo hit, HitReaction normal);
    }
}
