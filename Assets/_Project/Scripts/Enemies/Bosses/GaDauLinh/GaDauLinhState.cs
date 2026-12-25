namespace HacHo
{
    /// <summary>What Gã Đầu Lĩnh is doing right now.</summary>
    public enum GaDauLinhState
    {
        /// <summary>Outside a fight: does nothing and cannot be hit.</summary>
        Dormant = 0,
        Shouting = 1,
        Approach = 2,
        Startup = 3,
        Active = 4,
        Recovery = 5,
        Breathing = 6,
        LostStance = 7,
        ThrowingStaff = 8,
        GrabWarning = 9,
        GrabLunge = 10,
        GrabMissed = 11,
        Grappled = 12,
        KnockedDown = 13,
        Kneeling = 14,
        Dead = 15
    }
}
