namespace HacHo
{
    /// <summary>What Lam is doing in the duel.</summary>
    public enum LamBossState
    {
        /// <summary>Outside the fight: does nothing and cannot be hit.</summary>
        Dormant = 0,
        Approach = 1,
        Startup = 2,
        Active = 3,
        Recovery = 4,
        /// <summary>Parried, or Truong slipped out of her grab. She cannot be grabbed yet.</summary>
        LostStance = 5,
        /// <summary>Thế at 0: the only moment K works.</summary>
        Staggered = 6,
        GrabWarning = 7,
        GrabLunge = 8,
        GrabMissed = 9,
        Grappled = 10,
        /// <summary>Thrown on her back: the duel is over.</summary>
        Thrown = 11
    }
}
