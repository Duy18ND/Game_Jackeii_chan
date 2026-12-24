using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Pure combat math helpers matching GDD v2 §4, §5, §10 (damage, directional guard,
    /// height rules, guard stamina drain, parry anti-spam lockout, charge attack scaling).
    /// Covered by EditMode tests in CombatAndStoryTests.cs.
    /// </summary>
    public static class CombatCalculator
    {
        public const float ReferenceFps = 60f;

        public static float FramesToSeconds(int frames, float fps = ReferenceFps)
        {
            return Mathf.Max(0, frames) / Mathf.Max(1f, fps);
        }

        public static int CalculateDamage(
            int baseDamage,
            bool isFromEnemy,
            float enemyDifficultyMultiplier,
            bool isGuarding,
            float guardDamageReduction)
        {
            if (baseDamage <= 0) return 0;

            float dmg = baseDamage;
            if (isFromEnemy)
            {
                dmg *= Mathf.Max(0f, enemyDifficultyMultiplier);
            }

            if (isGuarding)
            {
                dmg *= 1f - Mathf.Clamp01(guardDamageReduction);
            }

            return Mathf.Max(1, Mathf.RoundToInt(dmg));
        }

        /// <summary>
        /// Guard only blocks attacks coming from the front: attacker's facing direction must oppose defender's facing.
        /// </summary>
        public static bool IsHitFromFront(int defenderFacing, int attackFacing)
        {
            int defDir = defenderFacing >= 0 ? 1 : -1;
            int atkDir = attackFacing >= 0 ? 1 : -1;
            return defDir == -atkDir;
        }

        public static bool CanCrouchDodge(AttackHeight height)
        {
            return height == AttackHeight.Cao;
        }

        public static bool CanNormalGuardHeight(AttackHeight height)
        {
            return height == AttackHeight.Cao || height == AttackHeight.Giua;
        }

        public static bool CanParryHeight(AttackHeight height)
        {
            return height == AttackHeight.Cao || height == AttackHeight.Giua || height == AttackHeight.ChopDo;
        }

        public static bool CanOpenParryWindow(float secondsSinceGuardRelease, int lockoutFrames, float fps = ReferenceFps)
        {
            if (lockoutFrames <= 0) return true;
            return secondsSinceGuardRelease >= FramesToSeconds(lockoutFrames, fps) - 0.0001f;
        }

        /// <summary>
        /// A parry window opens only on a fresh L press made while the fighter can guard right then
        /// (grounded, not attacking, not stunned), and not within the re-press lockout after the last L release.
        /// Holding L through an attack or stun and letting the guard start later never opens a window.
        /// </summary>
        public static bool ShouldOpenParryWindow(bool canGuardAtPress, float secondsSinceLastRelease, int lockoutFrames, float fps = ReferenceFps)
        {
            return canGuardAtPress && CanOpenParryWindow(secondsSinceLastRelease, lockoutFrames, fps);
        }

        public static bool IsWithinParryWindow(float secondsSinceGuardPress, int parryFrames, float fps = ReferenceFps)
        {
            if (secondsSinceGuardPress < 0f || parryFrames <= 0) return false;
            return secondsSinceGuardPress <= FramesToSeconds(parryFrames, fps) + 0.0001f;
        }

        public static float CalculateGuardStaminaDrain(
            bool isHeavyOrGuardBreak,
            float lightCost,
            float heavyCost,
            float difficultyDrainMultiplier)
        {
            float baseCost = isHeavyOrGuardBreak ? heavyCost : lightCost;
            return Mathf.Max(0f, baseCost * Mathf.Max(0f, difficultyDrainMultiplier));
        }

        public static bool HasCrossedChargeThreshold(int heldFrames, int thresholdFrames = 15)
        {
            return heldFrames > thresholdFrames;
        }

        public static int CalculateChargeDamage(
            int heldFrames,
            int startFrames = 15,
            int fullFrames = 40,
            int minDamage = 10,
            int maxDamage = 16)
        {
            if (heldFrames <= startFrames) return minDamage;
            float t = Mathf.Clamp01((float)(heldFrames - startFrames) / Mathf.Max(1, fullFrames - startFrames));
            return Mathf.RoundToInt(Mathf.Lerp(minDamage, maxDamage, t));
        }
    }
}
