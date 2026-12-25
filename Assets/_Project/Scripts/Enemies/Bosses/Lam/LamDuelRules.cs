using System;

namespace HacHo
{
    /// <summary>Pure rules of the duel, covered by M6LamTests.</summary>
    public static class LamDuelRules
    {
        /// <summary>"Thế về 0 thì Lam loạng choạng 2 giây, đó là lúc bấm" the grab: no other opening allows it.</summary>
        public static bool CanBeGrabbed(LamBossState state) => state == LamBossState.Staggered;

        /// <summary>Openings in which her poise is gone (light hits make her flinch).</summary>
        public static bool IsOpen(LamBossState state) => state == LamBossState.LostStance || state == LamBossState.GrabMissed;

        public static bool IsAttackActive(LamBossState state) => state == LamBossState.Active || state == LamBossState.GrabLunge;

        public static bool IgnoresHits(LamBossState state)
        {
            return state == LamBossState.Dormant || state == LamBossState.Grappled || state == LamBossState.Thrown;
        }

        /// <summary>States a parry, an escape or an empty Thế gauge may cut short.</summary>
        public static bool CanBeInterrupted(LamBossState state)
        {
            return !IgnoresHits(state) && state != LamBossState.Staggered;
        }

        /// <summary>
        /// "Bị Lam quật ngửa thì chơi lại trận": a grab he did not escape, or a grapple of his own that he lost after
        /// being thrown in it. Losing his own grapple without being thrown only ends the grapple.
        /// TODO(thiết kế): a throw that still leaves him the second try of GDD v2 §6.3 does not end the duel yet.
        /// </summary>
        public static bool TruongWasThrown(bool lamGrabbed, int healthBefore, int healthAfter)
        {
            return lamGrabbed || healthAfter < healthBefore;
        }

        /// <summary>Forward step of an attack, shortened so that she stops in front of Truong instead of passing him.</summary>
        public static float ClampStep(float distance, float minGap, float step)
        {
            return Math.Min(step, Math.Max(0f, distance - minGap));
        }
    }
}
