using UnityEngine;

namespace HacHo
{
    /// <summary>Pure rules shared by bosses and sub-bosses (SPEC_M2 §1.2 and §1.3).</summary>
    public static class EliteRules
    {
        /// <summary>A won grapple ends the fight only at or under this HP ratio.</summary>
        public static bool CanFinishByThrow(int currentHealth, int maxHealth, float finishRatio)
        {
            return maxHealth > 0 && currentHealth <= maxHealth * finishRatio + 0.0001f;
        }

        /// <summary>Damage of a throw that does not finish: never lowers HP below 1.</summary>
        public static int ClampThrowDamage(int currentHealth, int throwDamage)
        {
            return Mathf.Clamp(throwDamage, 0, Mathf.Max(0, currentHealth - 1));
        }

        /// <summary>
        /// Breathing: normal reaction, but never longer than the breath itself.
        /// Otherwise light hits do nothing; heavy hits flinch, except while the attack is already active.
        /// </summary>
        public static HitReaction ResolvePoise(HitReaction normal, bool isHeavy, bool isBreathing,
            float breathRemainingSeconds, bool isAttackActive, float heavyFlinchSeconds)
        {
            if (isBreathing)
            {
                return new HitReaction(Mathf.Min(normal.HitstunSeconds, Mathf.Max(0f, breathRemainingSeconds)), normal.KnockbackScale);
            }
            if (isHeavy && !isAttackActive) return new HitReaction(heavyFlinchSeconds, 0f);
            return new HitReaction(0f, 0f);
        }
    }
}
