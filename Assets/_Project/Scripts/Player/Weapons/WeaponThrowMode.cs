namespace HacHo
{
    /// <summary>What K does while this weapon is in hand (GDD v2 §8).</summary>
    public enum WeaponThrowMode
    {
        Throw = 0,
        /// <summary>Xích: pull the enemy in close, then go back to bare hands so K can grab.</summary>
        Pull = 1,
        /// <summary>Song kiếm: K is the crossed heavy cut; Lam never lets go of her swords.</summary>
        HeavyAttack = 2
    }
}
