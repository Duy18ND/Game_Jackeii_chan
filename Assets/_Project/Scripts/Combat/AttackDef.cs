using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Delivery classification for GDD v2 §12 anti-unfair-Tâm-penalty rule:
    /// only DirectMelee can hit kneeling/surrendered enemies or villagers;
    /// AreaOfEffect (Hổ Khiếu, staff sweep) and ThrownWeapon cannot.
    /// </summary>
    public enum AttackDeliveryKind
    {
        DirectMelee = 0,
        AreaOfEffect = 1,
        ThrownWeapon = 2
    }

    /// <summary>
    /// Data-driven attack definition matching GDD v2 §4 (60 fps frames, AttackHeight, hitstop, screen shake).
    /// </summary>
    [CreateAssetMenu(fileName = "AttackDef", menuName = "HacHo/Combat/Attack Definition")]
    public class AttackDef : ScriptableObject
    {
        [Header("Identity")]
        public string attackId = "nhe_1";
        public string displayName = "Đấm nhẹ 1";
        public AttackHeight height = AttackHeight.Giua;
        public AttackDeliveryKind deliveryKind = AttackDeliveryKind.DirectMelee;

        [Header("Damage & Impact")]
        [Min(0)] public int damage = 4;
        [Min(0f)] public float knockbackSpeed = 3.0f;
        [Min(0f)] public float hitstunSeconds = 0.25f;
        public bool isHeavy;
        public bool breaksGuard;
        public bool knocksDown;

        [Header("Hit Feel (GDD v2 §4.1)")]
        [Min(0)] public int hitstopFrames = 4;
        [Min(0f)] public float screenShakeIntensity = 0f;

        [Header("Frame Data (at 60 fps)")]
        [Min(1)] public int startupFrames = 4;
        [Min(1)] public int activeFrames = 3;
        [Min(1)] public int recoveryFrames = 8;

        [Header("Hitbox (local relative to fighter facing right)")]
        public Vector2 hitboxSize = new Vector2(1.1f, 0.9f);
        public Vector2 hitboxOffset = new Vector2(0.95f, 1.75f);

        public int TotalFrames => startupFrames + activeFrames + recoveryFrames;
        public float StartupSeconds => CombatCalculator.FramesToSeconds(startupFrames);
        public float ActiveSeconds => CombatCalculator.FramesToSeconds(activeFrames);
        public float RecoverySeconds => CombatCalculator.FramesToSeconds(recoveryFrames);
    }
}
