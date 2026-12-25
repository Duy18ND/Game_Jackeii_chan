using UnityEngine;

namespace HacHo
{
    /// <summary>First values of one boss AttackDef asset; after creation the asset is the source of truth.</summary>
    public readonly struct StaffAttackSpec
    {
        public readonly string AttackId;
        public readonly string DisplayName;
        public readonly AttackHeight Height;
        public readonly int Damage;
        public readonly int StartupFrames;
        public readonly int ActiveFrames;
        public readonly int RecoveryFrames;
        public readonly bool IsHeavy;
        public readonly float KnockbackSpeed;
        public readonly float HitstunSeconds;
        public readonly Vector2 HitboxSize;
        public readonly Vector2 HitboxOffset;

        public float HitboxBottom => HitboxOffset.y - HitboxSize.y * 0.5f;
        public float HitboxTop => HitboxOffset.y + HitboxSize.y * 0.5f;
        public float Reach => HitboxOffset.x + HitboxSize.x * 0.5f;

        public StaffAttackSpec(string attackId, string displayName, AttackHeight height, int damage,
            int startupFrames, int activeFrames, int recoveryFrames, bool isHeavy, float knockbackSpeed,
            float hitstunSeconds, Vector2 hitboxSize, Vector2 hitboxOffset)
        {
            AttackId = attackId;
            DisplayName = displayName;
            Height = height;
            Damage = damage;
            StartupFrames = startupFrames;
            ActiveFrames = activeFrames;
            RecoveryFrames = recoveryFrames;
            IsHeavy = isHeavy;
            KnockbackSpeed = knockbackSpeed;
            HitstunSeconds = hitstunSeconds;
            HitboxSize = hitboxSize;
            HitboxOffset = hitboxOffset;
        }
    }
}
