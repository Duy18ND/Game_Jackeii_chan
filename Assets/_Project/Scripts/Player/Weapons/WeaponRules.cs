using UnityEngine;

namespace HacHo
{
    /// <summary>Pure weapon rules (GDD v2 §8), covered by M2WeaponTests.</summary>
    public static class WeaponRules
    {
        /// <summary>K throws (or pulls with xích) only while a weapon is drawn; otherwise it grabs.</summary>
        public static GrabInputAction ResolveGrabInput(bool weaponInHand, WeaponThrowMode mode)
        {
            if (!weaponInHand) return GrabInputAction.Grapple;
            if (mode == WeaponThrowMode.HeavyAttack) return GrabInputAction.HeavyAttack;
            return mode == WeaponThrowMode.Pull ? GrabInputAction.Pull : GrabInputAction.Throw;
        }

        /// <summary>Durability left after one landed hit. maxDurability 0 means unbreakable.</summary>
        public static int ApplyWear(int current, int maxDurability)
        {
            if (maxDurability <= 0) return current;
            return Mathf.Max(0, current - 1);
        }

        public static bool IsBroken(int current, int maxDurability) => maxDurability > 0 && current <= 0;

        /// <summary>
        /// The weapon falls on a heavy enemy hit that gets through: not parried, and not held off by a guard
        /// that survives it.
        /// </summary>
        public static bool ShouldDropOnHit(bool isHeavy, bool guarded, bool parried, bool guardBroken)
        {
            if (!isHeavy || parried) return false;
            return !guarded || guardBroken;
        }
    }
}
