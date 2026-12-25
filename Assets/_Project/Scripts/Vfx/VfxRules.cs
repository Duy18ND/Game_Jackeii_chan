using System;

namespace HacHo
{
    /// <summary>M4-05: when to show an effect, derived from fighter state (no event needed).</summary>
    public static class VfxRules
    {
        public static bool IsLanding(bool wasGrounded, bool grounded, float airSeconds, float minAirSeconds) =>
            !wasGrounded && grounded && airSeconds >= minAirSeconds;

        public static bool IsDashing(bool grounded, bool hitstun, float velocityX, float walkSpeed, float ratio) =>
            grounded && !hitstun && walkSpeed > 0f && Math.Abs(velocityX) >= walkSpeed * ratio;

        /// <summary>
        /// The weapon slot emptied: it broke only if it was on its last hit, during the wielder's own attack
        /// (throwing needs no attack running; being disarmed comes with hitstun).
        /// </summary>
        public static bool IsWeaponBreak(bool hadWeapon, int lastDurability, bool hasWeapon, bool attacking, bool hitstun) =>
            hadWeapon && !hasWeapon && lastDurability == 1 && attacking && !hitstun;

        /// <summary>Truong has a GuardSystem; enemy guards break only on guard-breaking attacks.</summary>
        public static bool IsGuardBreak(bool guarded, bool parried, bool hasGuardSystem, bool guardSystemBroken,
            bool attackBreaksGuard)
        {
            if (!guarded || parried) return false;
            return hasGuardSystem ? guardSystemBroken : attackBreaksGuard;
        }

        public static float HitHeight(AttackHeight height)
        {
            switch (height)
            {
                case AttackHeight.Cao: return 2.3f;
                case AttackHeight.Thap: return 0.55f;
                case AttackHeight.Nam: return 1.2f;
                default: return 1.65f;
            }
        }
    }
}
