using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// SPEC_M2 §3, Đội trưởng Bóng Gậy: the default numbers for the data assets and the pure timing maths.
    /// Shared by M2CaptainBuilder and M2CaptainTests; the game itself reads the ScriptableObjects.
    /// </summary>
    public static class CaptainSpec
    {
        public readonly struct Strike
        {
            public readonly string Id;
            public readonly string DisplayName;
            public readonly AttackHeight Height;
            public readonly int Damage, Startup, Active, Recovery;
            public readonly float Knockback, Hitstun;
            public readonly Vector2 HitboxSize, HitboxOffset;

            public Strike(string id, string displayName, AttackHeight height, int damage, int startup, int active,
                int recovery, float knockback, float hitstun, Vector2 hitboxSize, Vector2 hitboxOffset)
            {
                Id = id;
                DisplayName = displayName;
                Height = height;
                Damage = damage;
                Startup = startup;
                Active = active;
                Recovery = recovery;
                Knockback = knockback;
                Hitstun = hitstun;
                HitboxSize = hitboxSize;
                HitboxOffset = hitboxOffset;
            }

            public float HitboxBottom => HitboxOffset.y - HitboxSize.y * 0.5f;
            public float HitboxTop => HitboxOffset.y + HitboxSize.y * 0.5f;
        }

        // Frames, damage and heights: SPEC_M2 §3. Knockback, hitstun and hitboxes follow lb_gay_quet (Đề xuất).
        public static readonly Strike HighSweep = new Strike("dt_quet_cao", "Quét vòng một (Cao)", AttackHeight.Cao,
            10, 26, 5, 8, 4.8f, 0.3f, new Vector2(2.0f, 0.65f), new Vector2(1.35f, 2.35f));

        public static readonly Strike LowSweep = new Strike("dt_quet_thap", "Quét vòng hai (Thấp)", AttackHeight.Thap,
            10, 22, 5, 26, 4.8f, 0.3f, new Vector2(2.0f, 0.65f), new Vector2(1.35f, 0.4f));

        public static readonly Strike Thrust = new Strike("dt_thuc_gay", "Thúc gậy (Giữa)", AttackHeight.Giua,
            8, 20, 4, 20, 3.2f, 0.25f, new Vector2(1.9f, 0.6f), new Vector2(1.35f, 1.7f));

        public const float BreathSeconds = 1.2f;
        public const int MaxHealth = 70;
        public const float ThrowFinishRatio = 0.5f;
        public const int ThrowDamage = 20;
        public const float KnockdownSeconds = 1f;
        public const float VisualScale = 1.15f;
        /// <summary>Truong's post-hit invulnerability (0.6 s) in frames.</summary>
        public const int PlayerPostHitInvulnFrames = 36;

        /// <summary>One loop of the fight; the breath follows the last step. Attacks are filled in by the builder.</summary>
        public static Strike[] PatternStrikes() => new[] { HighSweep, LowSweep, Thrust, HighSweep, LowSweep };

        /// <summary>Which steps of <see cref="PatternStrikes"/> run straight into the next one.</summary>
        public static bool[] PatternChains() => new[] { true, false, false, true, false };

        /// <summary>Frames from the first active frame of a strike to the first active frame of the one chained to it.</summary>
        public static int ChainedGapFrames(in Strike first, in Strike second) => first.Active + first.Recovery + second.Startup;

        /// <summary>Seconds during which a full jump keeps the feet above <paramref name="height"/>.</summary>
        public static float SecondsAbove(float height, float jumpHeight, float timeToApex)
        {
            if (jumpHeight <= height) return 0f;
            return 2f * timeToApex * Mathf.Sqrt(1f - height / jumpHeight);
        }
    }
}
