namespace HacHo
{
    public enum MudBallHolder
    {
        /// <summary>Ball lies on the ground.</summary>
        None,
        Player,
        VillagerOne,
        VillagerTwo,
        /// <summary>Just scored; waiting to reappear in the middle.</summary>
        Respawning
    }
}
