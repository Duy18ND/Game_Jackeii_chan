namespace HacHo
{
    /// <summary>Pure rules of the Gã Đầu Lĩnh fight (SPEC_M2 §1.2 and §2), covered by M2BossTests.</summary>
    public static class GaDauLinhRules
    {
        /// <summary>
        /// Next fight stage, at most one step forward, so a big hit still plays the phase 2 shout before the
        /// staff is thrown away.
        /// </summary>
        public static GaDauLinhStage NextStage(GaDauLinhStage current, int phaseIndex, int health, int maxHealth, float finishRatio)
        {
            if (current == GaDauLinhStage.Phase1) return StageAtPhaseStart(phaseIndex);
            if (current == GaDauLinhStage.Phase2 && maxHealth > 0 && health < maxHealth * finishRatio - 0.0001f)
            {
                return GaDauLinhStage.StaffThrown;
            }
            return current;
        }

        /// <summary>Stage after Truong dies: the staff is back in hand when phase 2 restarts.</summary>
        public static GaDauLinhStage StageAtPhaseStart(int phaseIndex)
        {
            return phaseIndex >= 1 ? GaDauLinhStage.Phase2 : GaDauLinhStage.Phase1;
        }

        public static GrappleThrowOutcome ResolveThrow(int health, int maxHealth, float finishRatio)
        {
            return EliteRules.CanFinishByThrow(health, maxHealth, finishRatio)
                ? GrappleThrowOutcome.SpareBoss
                : GrappleThrowOutcome.NotFinished;
        }

        /// <summary>Openings: normal hits make him flinch and K can grab him.</summary>
        public static bool IsOpen(GaDauLinhState state)
        {
            return state == GaDauLinhState.Breathing || state == GaDauLinhState.LostStance || state == GaDauLinhState.GrabMissed;
        }

        public static bool IgnoresHits(GaDauLinhState state)
        {
            return state == GaDauLinhState.Dormant || state == GaDauLinhState.Shouting
                || state == GaDauLinhState.KnockedDown || state == GaDauLinhState.Kneeling;
        }

        public static bool IsAttackActive(GaDauLinhState state)
        {
            return state == GaDauLinhState.Active || state == GaDauLinhState.GrabLunge;
        }

        /// <summary>States that finish by themselves before a new stage may start or a stagger may interrupt.</summary>
        public static bool CanBeInterrupted(GaDauLinhState state)
        {
            switch (state)
            {
                case GaDauLinhState.Approach:
                case GaDauLinhState.Startup:
                case GaDauLinhState.Active:
                case GaDauLinhState.Recovery:
                case GaDauLinhState.Breathing:
                case GaDauLinhState.LostStance:
                case GaDauLinhState.GrabWarning:
                case GaDauLinhState.GrabLunge:
                case GaDauLinhState.GrabMissed:
                    return true;
                default:
                    return false;
            }
        }
    }
}
