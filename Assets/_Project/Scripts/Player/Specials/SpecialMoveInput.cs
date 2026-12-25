namespace HacHo
{
    /// <summary>Direction held together with I (GDD v2 §7.2).</summary>
    public enum SpecialMoveInput
    {
        Neutral = 0,
        Down = 1,
        Forward = 2,
        Back = 3,
        /// <summary>Not a direction: I right after a dodged or parried High attack (Hổ Phục).</summary>
        Counter = 4
    }
}
