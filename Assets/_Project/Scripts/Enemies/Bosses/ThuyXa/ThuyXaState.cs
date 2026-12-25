namespace HacHo
{
    public enum ThuyXaState
    {
        Dormant = 0,
        Rest = 1,
        Startup = 2,
        Active = 3,
        Recovery = 4,
        /// <summary>In the air between boats or sides; see ThuyXaFlight.</summary>
        Flying = 5,
        /// <summary>Phase 1: dragged next to Truong by his own chain after a parry.</summary>
        Pulled = 6,
        /// <summary>Phase 2: his attack missed.</summary>
        Missed = 7,
        LostStance = 8,
        PullWarning = 9,
        PullActive = 10,
        Grappled = 11,
        KnockedDown = 12,
        Kneeling = 13,
        Dead = 14
    }
}
