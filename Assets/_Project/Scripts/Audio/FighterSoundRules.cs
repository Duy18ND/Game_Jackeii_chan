namespace HacHo
{
    /// <summary>Which sound a combat moment makes.</summary>
    public static class FighterSoundRules
    {
        private static readonly string[] WeaponTokens = { "gay", "con", "xich", "dao" };

        public static bool IsWeaponAttack(string attackId, bool thrown)
        {
            if (thrown) return true;
            if (string.IsNullOrEmpty(attackId)) return false;
            foreach (string token in attackId.Split('_'))
            {
                if (System.Array.IndexOf(WeaponTokens, token) >= 0) return true;
            }
            return false;
        }

        /// <summary>Hắc Hổ quyền moves use the chiêu id ("ho_...") as attack id.</summary>
        public static bool IsSpecialAttack(string attackId) =>
            attackId != null && (attackId.StartsWith("ho_", System.StringComparison.Ordinal)
                                 || attackId.StartsWith("hac_ho_", System.StringComparison.Ordinal));

        public static SfxId ForHit(bool guarded, bool parried, bool guardBroken, bool heavy, bool weapon)
        {
            if (parried) return SfxId.ParryClack;
            if (guardBroken) return SfxId.GuardBreak;
            if (guarded) return SfxId.GuardBlock;
            if (weapon) return SfxId.WeaponHit;
            return heavy ? SfxId.PunchHeavy : SfxId.PunchLight;
        }

        /// <summary>
        /// The weapon slot went from full to empty: broken by the last landed hit, thrown with K, or knocked
        /// away (hurt). durabilityBefore is 0 for a weapon that never breaks.
        /// </summary>
        public static SfxId ForWeaponLost(int durabilityBefore, bool attacking, bool hurt)
        {
            if (attacking && durabilityBefore == 1) return SfxId.WeaponBreak;
            return hurt ? SfxId.WeaponHit : SfxId.WeaponThrow;
        }
    }
}
