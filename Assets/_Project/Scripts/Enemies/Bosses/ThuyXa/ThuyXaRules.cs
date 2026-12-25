using UnityEngine;

namespace HacHo
{
    /// <summary>Pure rules of the Thủy Xà fight (Design/docs/04 §3, SPEC_M2 §1), covered by M5BossTests.</summary>
    public static class ThuyXaRules
    {
        /// <summary>Openings: normal hits make him flinch and K can grab him.</summary>
        public static bool IsOpen(ThuyXaState state)
        {
            return state == ThuyXaState.Pulled || state == ThuyXaState.Missed || state == ThuyXaState.LostStance;
        }

        public static bool IgnoresHits(ThuyXaState state)
        {
            return state == ThuyXaState.Dormant || state == ThuyXaState.Flying
                || state == ThuyXaState.KnockedDown || state == ThuyXaState.Kneeling;
        }

        public static bool IsAttackActive(ThuyXaState state)
        {
            return state == ThuyXaState.Active || state == ThuyXaState.PullActive;
        }

        /// <summary>States in which phase 2 may start or a stagger may interrupt.</summary>
        public static bool CanBeInterrupted(ThuyXaState state)
        {
            return IsOpen(state) || IsAttackActive(state) || state == ThuyXaState.Rest || state == ThuyXaState.Startup
                || state == ThuyXaState.Recovery || state == ThuyXaState.PullWarning;
        }

        public static GrappleThrowOutcome ResolveThrow(int health, int maxHealth, float finishRatio)
        {
            return EliteRules.CanFinishByThrow(health, maxHealth, finishRatio)
                ? GrappleThrowOutcome.SpareBoss
                : GrappleThrowOutcome.NotFinished;
        }

        /// <summary>Truong is on the same side of the boat as the boss (the middle strip counts as safe).</summary>
        public static bool IsOnWrongSide(float truongX, float bossX, float boatCenterX, float safeHalfWidth)
        {
            float side = bossX >= boatCenterX ? 1f : -1f;
            return (truongX - boatCenterX) * side > safeHalfWidth;
        }

        /// <summary>GDD v2 §4.2: a grab is avoided by jumping, crouching or, here, standing on the other side.</summary>
        public static bool PullCatches(bool wrongSide, bool grounded, bool crouching, bool invulnerable)
        {
            return wrongSide && grounded && !crouching && !invulnerable;
        }

        /// <summary>Where he stands in phase 2: on the side away from Truong, so Truong starts on the right side.</summary>
        public static float PerchX(float boatCenterX, float boatHalfWidth, float perchFraction, float truongX)
        {
            float side = truongX > boatCenterX ? -1f : 1f;
            return boatCenterX + side * boatHalfWidth * perchFraction;
        }

        /// <summary>
        /// Landing spot after a parry: next to Truong on the side the chain comes from, or behind Truong when the
        /// deck ends there.
        /// </summary>
        public static float PulledX(float truongX, float bossX, float bodyDistance, float standMinX, float standMaxX)
        {
            float side = bossX >= truongX ? 1f : -1f;
            float x = truongX + side * bodyDistance;
            if (x < standMinX || x > standMaxX) x = truongX - side * bodyDistance;
            return Mathf.Clamp(x, standMinX, standMaxX);
        }
    }
}
