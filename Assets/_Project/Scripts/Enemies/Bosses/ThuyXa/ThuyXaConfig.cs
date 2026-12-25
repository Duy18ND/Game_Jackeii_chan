using UnityEngine;

namespace HacHo
{
    /// <summary>M5-03: balance numbers of Thủy Xà. HP (180) and the 55% phase mark are in BossDef.</summary>
    [CreateAssetMenu(fileName = "ThuyXaConfig", menuName = "HacHo/Enemies/Thủy Xà Config")]
    public class ThuyXaConfig : ScriptableObject
    {
        [Header("Chain attacks")]
        public AttackDef xichThang;
        public AttackDef xichVong;
        [Min(0f)] public float restBetweenAttacksSeconds = 0.8f;

        [Header("Phase 1: parry reward")]
        [Tooltip("He stays next to Truong this long after a parried chain.")]
        [Min(0f)] public float pulledSeconds = 3f;
        [Min(0.05f)] public float pulledFlightSeconds = 0.35f;
        [Tooltip("Gap left between the two bodies when he lands.")]
        [Min(0f)] public float pulledGap = 0.2f;

        [Header("Phase 2: on Truong's boat")]
        [Tooltip("Where he stands, as a fraction of the half width; under the edge zone of the boat.")]
        [Range(0f, 1f)] public float perchFraction = 0.6f;
        [Tooltip("Weight on the boat; Truong is 1. At the perch this alone must stay under the slip angle.")]
        [Min(0f)] public float boatWeight = 1.8f;
        [Tooltip("Opening after a phase 2 attack touched nobody.")]
        [Min(0f)] public float missOpenSeconds = 2f;
        [Tooltip("Shortest opening after a parry in phase 2.")]
        [Min(0f)] public float parryOpenSeconds = 1.5f;
        [Tooltip("Pushed further than this from his perch, he jumps back to the side away from Truong.")]
        [Min(0f)] public float perchTolerance = 0.5f;

        [Header("Phase 2: pull into the water")]
        [Tooltip("The chain drags for this long after the drum warning.")]
        [Min(0.02f)] public float pullActiveSeconds = 0.25f;
        [Tooltip("Half width of the strip in the middle of the boat where the pull does not reach.")]
        [Min(0f)] public float safeHalfWidth = 0.4f;
        [Min(0f)] public float pullRecoverySeconds = 0.5f;

        [Header("Jumps")]
        [Min(0.05f)] public float leapSeconds = 0.6f;
        [Min(0f)] public float leapHeight = 2.2f;

        [Header("Poise & throws (SPEC_M2 §1)")]
        [Min(0f)] public float heavyFlinchSeconds = 0.3f;
        [Tooltip("At or under this HP ratio a won grapple ends the fight.")]
        [Range(0f, 1f)] public float finishRatio = 0.25f;
        [Tooltip("HP lost to a throw above that ratio (never lethal).")]
        [Min(0)] public int throwDamage = 20;
        [Min(0f)] public float knockdownSeconds = 1f;
        [Min(0f)] public float thrownKnockbackSpeed = 4f;

        [Header("End of the fight")]
        [Tooltip("Truong's controls stay locked this long after the boss kneels.")]
        [Min(0f)] public float kneelControlLockSeconds = 2f;
        [Tooltip("The empty boss boat drifts this far towards Truong's boat so he can jump on.")]
        [Min(0f)] public float boatDriftDistance = 1.5f;
        [Min(0.05f)] public float boatDriftSeconds = 2f;

        /// <summary>Null for the pull, which has no hitbox.</summary>
        public AttackDef GetAttack(ChainAttackKind kind)
        {
            switch (kind)
            {
                case ChainAttackKind.XichThang: return xichThang;
                case ChainAttackKind.XichVong: return xichVong;
                default: return null;
            }
        }
    }
}
