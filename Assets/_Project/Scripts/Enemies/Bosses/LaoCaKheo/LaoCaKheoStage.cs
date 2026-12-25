namespace HacHo
{
    /// <summary>The two phases of Lão Cà Kheo. Unlike other bosses he can fall back from the second to the first.</summary>
    public enum LaoCaKheoStage
    {
        /// <summary>Pha 1: only Low hits on the stilts count, and they take Vững, not HP.</summary>
        OnStilts = 0,
        /// <summary>Pha 2: the tide is in, he totters at half speed; a throw ends the fight.</summary>
        OffBalance = 1
    }
}
