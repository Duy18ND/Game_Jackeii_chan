using UnityEngine;

namespace HacHo
{
    /// <summary>Pure boss phase math, covered by M2WeaponTests.</summary>
    public static class BossPhaseCalculator
    {
        /// <summary>HP a boss has when a phase starts.</summary>
        public static int GetPhaseStartHealth(int maxHealth, float startHpRatio)
        {
            return Mathf.Clamp(Mathf.FloorToInt(maxHealth * startHpRatio + 0.0001f), 1, Mathf.Max(1, maxHealth));
        }

        /// <summary>Index of the last phase whose threshold the current HP has reached (0 when none).</summary>
        public static int GetPhaseIndex(int currentHealth, int maxHealth, BossPhase[] phases)
        {
            if (phases == null || phases.Length == 0 || maxHealth <= 0) return 0;

            int index = 0;
            for (int i = 1; i < phases.Length; i++)
            {
                if (currentHealth <= maxHealth * phases[i].startHpRatio + 0.0001f) index = i;
            }
            return index;
        }
    }
}
