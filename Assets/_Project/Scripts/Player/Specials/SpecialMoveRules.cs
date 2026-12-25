namespace HacHo
{
    public enum SpecialMoveCheck
    {
        Ready = 0,
        Locked = 1,
        NotEnoughEnergy = 2
    }

    /// <summary>Pure rules for special moves (GDD v2 §7.2), covered by M2WeaponTests.</summary>
    public static class SpecialMoveRules
    {
        public static SpecialMoveCheck Check(bool requiresUnlock, bool unlocked, bool canPay)
        {
            if (requiresUnlock && !unlocked) return SpecialMoveCheck.Locked;
            return canPay ? SpecialMoveCheck.Ready : SpecialMoveCheck.NotEnoughEnergy;
        }

        /// <summary>Hổ Phục (GDD v2 §7.2): only a High attack opens the counter.</summary>
        public static bool OpensCounter(AttackHeight height) => height == AttackHeight.Cao;

        public static bool IsCounterOpen(float secondsSinceOpened, int windowFrames) =>
            secondsSinceOpened >= 0f && secondsSinceOpened <= windowFrames / 60f + 0.0001f;

        /// <summary>
        /// Whether a direction without its own move still performs plain I. S + I is its own move (Hổ Vĩ Tảo,
        /// GDD v2 §7.2): until it exists it does nothing instead of spending energy on another move.
        /// </summary>
        public static bool FallsBackToNeutral(SpecialMoveInput input) =>
            input == SpecialMoveInput.Forward || input == SpecialMoveInput.Back;

        /// <summary>
        /// Direction pressed with I. Holding "back" turns Truong around at once, so a turn made within
        /// <paramref name="turnGraceSeconds"/> toward the held side still counts as Back.
        /// </summary>
        public static SpecialMoveInput ResolveInput(float moveX, bool down, int facing, float secondsSinceTurn, float turnGraceSeconds)
        {
            if (down) return SpecialMoveInput.Down;
            if (moveX > -0.5f && moveX < 0.5f) return SpecialMoveInput.Neutral;

            int held = moveX > 0f ? 1 : -1;
            if (held != facing) return SpecialMoveInput.Back;
            return secondsSinceTurn <= turnGraceSeconds ? SpecialMoveInput.Back : SpecialMoveInput.Forward;
        }
    }
}
