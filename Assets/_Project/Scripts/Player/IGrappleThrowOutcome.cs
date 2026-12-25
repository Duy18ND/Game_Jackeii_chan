namespace HacHo
{
    public enum GrappleThrowOutcome
    {
        /// <summary>Normal enemy: surrenders, +2 Tâm.</summary>
        SpareEnemy = 0,
        /// <summary>Boss at or under its throw threshold: surrenders, +5 Tâm.</summary>
        SpareBoss = 1,
        /// <summary>Boss still too healthy: falls and loses HP, no Tâm (SPEC_M2 §1.2).</summary>
        NotFinished = 2
    }

    /// <summary>
    /// Optional on an IGrappleTarget. Asked once when Truong wins the grapple, before
    /// OnGrappleLostThrownByPlayer. Targets without it count as SpareEnemy.
    /// </summary>
    public interface IGrappleThrowOutcome
    {
        GrappleThrowOutcome ResolveThrowOutcome();
    }
}
