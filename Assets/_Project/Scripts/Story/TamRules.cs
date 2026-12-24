namespace HacHo
{
    /// <summary>
    /// Pure Tâm rules from GDD v2 §12 (anti-unfair-penalty rule).
    /// Covered by EditMode tests in M1SystemsTests.cs.
    /// </summary>
    public static class TamRules
    {
        /// <summary>
        /// GDD v2 §12: Only DirectMelee (J, charged punch, held weapon) can hit a kneeling/surrendered
        /// enemy or a villager and deduct Tâm. Area-of-effect attacks (Hổ Khiếu, sweeping staff) and
        /// thrown weapons MUST NOT hit kneeling enemies or villagers.
        /// </summary>
        public static bool CanHitProtectedTarget(AttackDeliveryKind deliveryKind)
        {
            return deliveryKind == AttackDeliveryKind.DirectMelee;
        }
    }
}
