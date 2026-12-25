namespace HacHo
{
    /// <summary>What Lão Cà Kheo is doing right now.</summary>
    public enum LaoCaKheoState
    {
        /// <summary>Outside a fight: does nothing and cannot be hit.</summary>
        Dormant = 0,
        Approach = 1,
        Startup = 2,
        Active = 3,
        Recovery = 4,
        Striding = 5,
        /// <summary>Stands still: parried, thrown off by a heavy hit, or his stilts just gave way.</summary>
        LostStance = 6,
        /// <summary>Finds his footing again at the end of phase 2.</summary>
        Steadying = 7,
        Grappled = 8,
        Kneeling = 9,
        Dead = 10
    }
}
