using UnityEngine;

namespace HacHo
{
    /// <summary>M6-03: balance numbers of Lão Cà Kheo. HP (150) is in his BossDef.</summary>
    [CreateAssetMenu(fileName = "LaoCaKheoConfig", menuName = "HacHo/Enemies/Lão Cà Kheo Config")]
    public class LaoCaKheoConfig : ScriptableObject
    {
        [Header("Vững (stilts)")]
        [Min(1f)] public float maxBalance = 100f;
        [Tooltip("Vững lost per point of damage of a Low hit. At 2, quét chân (5) takes 10.")]
        // TODO(thiết kế): the docs do not say how much Vững one hit takes.
        [Min(0f)] public float balancePerDamage = 2f;
        public Vector2 stiltHurtboxSize = new Vector2(1.6f, 0.95f);

        [Header("Attacks")]
        public AttackDef boCon;
        [Min(1)] public int blowsPerStride = 2;
        [Min(0f)] public float strideWindupSeconds = 0.5f;
        [Min(0.1f)] public float strideSeconds = 0.7f;
        [Tooltip("How far behind Truong he lands.")]
        [Min(0f)] public float strideLandingDistance = 3f;
        [Tooltip("With less room than this before the wall he strikes instead.")]
        [Min(0f)] public float strideMinDistance = 1.5f;
        [Min(0f)] public float strideRecoverySeconds = 0.5f;

        [Header("Rhythm")]
        [Min(0.5f)] public float approachRange = 3f;
        [Tooltip("Fraction of MovementConfig.moveSpeed.")]
        [Range(0f, 1f)] public float moveSpeedFactor = 0.6f;
        [Min(0f)] public float restBetweenMovesSeconds = 0.7f;
        [Min(0f)] public float heavyFlinchSeconds = 0.3f;

        [Header("Phase 2: off balance")]
        [Min(1f)] public float offBalanceSeconds = 30f;
        [Tooltip("0.5 = 50% slower: walking, wind-up and recovery.")]
        [Range(0.1f, 1f)] public float offBalanceSpeed = 0.5f;
        [Min(0f)] public float recoveredBalance = 50f;
        [Tooltip("Stands helpless this long when the gauge runs out.")]
        [Min(0f)] public float toppleSeconds = 1.5f;
        [Tooltip("Cannot be hit while he finds his footing again.")]
        [Min(0f)] public float steadySeconds = 1f;
        public Vector2 bodyHurtboxSize = new Vector2(1.4f, 3.2f);
        [Min(0f)] public float wobbleDegrees = 8f;

        [Header("Grapple")]
        [Min(0f)] public float restAfterGrappleSeconds = 0.8f;
        [Min(0f)] public float grappleReleaseKnockbackSpeed = 3f;
        [Min(0f)] public float thrownKnockbackSpeed = 5.5f;

        [Header("Tide in the arena (looks only)")]
        [Min(0f)] public float arenaWaterDepth = 0.6f;
        [Min(0.1f)] public float arenaWaterSeconds = 1.5f;

        [Header("End of the fight")]
        [Tooltip("Truong's controls stay locked this long after he kneels.")]
        [Min(0f)] public float kneelControlLockSeconds = 2f;
    }
}
