using UnityEngine;

namespace HacHo
{
    /// <summary>M2-04: balance numbers of Gã Đầu Lĩnh (SPEC_M2 §1 and §2). HP and the 50% phase mark are in BossDef.</summary>
    [CreateAssetMenu(fileName = "GaDauLinhConfig", menuName = "HacHo/Enemies/Gã Đầu Lĩnh Config")]
    public class GaDauLinhConfig : ScriptableObject
    {
        [Header("Staff attacks")]
        public AttackDef quetCon;
        public AttackDef boCon;
        public AttackDef damLao;
        [Tooltip("Distance dashed during the active frames of Đâm lao.")]
        [Min(0f)] public float thrustDistance = 5f;

        [Header("Rhythm")]
        [Tooltip("Walks up to this distance before a staff attack.")]
        [Min(0.5f)] public float approachRange = 2.5f;
        [Tooltip("Fraction of MovementConfig.moveSpeed.")]
        [Range(0f, 1f)] public float moveSpeedFactor = 0.6f;
        [Min(1)] public int attacksPerRound = 3;
        [Min(0f)] public float restBetweenAttacksSeconds = 0.5f;
        [Min(0f)] public float breathSeconds = 1.5f;
        [Tooltip("Forward lean while breathing, degrees.")]
        public float breathLeanDegrees = 14f;

        [Header("Poise & throws")]
        [Min(0f)] public float heavyFlinchSeconds = 0.3f;
        [Tooltip("At or under this HP ratio a won grapple ends the fight; under it he throws the staff away.")]
        [Range(0f, 1f)] public float finishRatio = 0.25f;
        [Tooltip("HP lost to a throw above that ratio (never lethal).")]
        [Min(0)] public int throwDamage = 20;
        [Min(0f)] public float knockdownSeconds = 1f;
        [Min(0f)] public float thrownKnockbackSpeed = 5.5f;
        [Tooltip("Push apart when a grapple ends without a throw; small enough that K still reaches him.")]
        [Min(0f)] public float grappleReleaseKnockbackSpeed = 3f;
        [Tooltip("Pause after he throws Truong or a grapple is cancelled.")]
        [Min(0f)] public float restAfterGrappleSeconds = 0.8f;

        [Header("Phase 2: summons")]
        [Min(0f)] public float shoutSeconds = 1f;
        [Min(0.1f)] public float minionIntervalSeconds = 15f;
        [Min(0)] public int minionsPerWave = 2;
        [Min(0)] public int maxMinions = 2;
        [Tooltip("He starts no attack for this long after a minion's attack.")]
        [Min(0f)] public float pauseAfterMinionAttackSeconds = 0.5f;

        [Header("Under the finish ratio: staff thrown, grabs only")]
        [Min(0.05f)] public float staffThrowSeconds = 0.6f;
        [Tooltip("Where the staff flies relative to his hand, mirrored by facing.")]
        public Vector2 staffThrowOffset = new Vector2(7f, 5f);
        [Tooltip("Distance at which the drum telegraph starts.")]
        [Min(0.5f)] public float grabStartRange = 3f;
        [Min(0f)] public float grabLungeDistance = 3.5f;
        [Min(0.05f)] public float grabLungeSeconds = 0.5f;
        [Min(0.1f)] public float grabContactRangeX = 1.25f;
        [Tooltip("Vertical reach; a jumping Truong is out of it.")]
        [Min(0.1f)] public float grabContactRangeY = 0.9f;
        [Tooltip("Opening after a dodged grab.")]
        [Min(0f)] public float grabMissOpenSeconds = 1f;

        [Header("End of the fight")]
        [Tooltip("Truong's controls stay locked this long after the boss kneels.")]
        [Min(0f)] public float kneelControlLockSeconds = 2f;

        public AttackDef GetAttack(StaffAttackKind kind)
        {
            switch (kind)
            {
                case StaffAttackKind.QuetCon: return quetCon;
                case StaffAttackKind.BoCon: return boCon;
                default: return damLao;
            }
        }
    }
}
