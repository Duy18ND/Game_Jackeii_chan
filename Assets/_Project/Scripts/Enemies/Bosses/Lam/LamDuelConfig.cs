using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M6-04: numbers of the duel with Lam. 100 Thế, 2 s stagger, -30 for the parried fifth cut and 60 s come from
    /// docs/04 §5; the rest is Đề xuất.
    /// </summary>
    [CreateAssetMenu(fileName = "LamDuelConfig", menuName = "HacHo/Enemies/Lam Duel Config")]
    public class LamDuelConfig : ScriptableObject
    {
        public string displayName = "Lam";

        [Header("Thế")]
        [Min(1)] public int maxStance = 100;
        [Min(0f)] public float staggerSeconds = 2f;
        [Tooltip("Thế lost when Truong parries the fifth cut.")]
        [Min(0)] public int fifthCutParryLoss = 30;
        [Min(0f)] public float heavyFlinchSeconds = 0.3f;

        [Header("Phase 1: five cuts, the fifth is Chớp đỏ")]
        public AttackDef[] swordChain;
        [Min(0.5f)] public float chainStartRange = 1.5f;
        [Tooltip("Step forward with each cut.")]
        [Min(0f)] public float chainStepDistance = 0.5f;
        [Tooltip("Phase 2 also starts after this long without a stagger.")]
        [Min(1f)] public float phaseOneSeconds = 60f;

        [Header("Phase 2: Hắc Hổ quyền")]
        public LamMoveSettings hoXuatSon = new LamMoveSettings { startRange = 3f, lungeDistance = 2f };
        public LamMoveSettings hoViTao = new LamMoveSettings { startRange = 2f, lungeDistance = 0.4f };
        public LamMoveSettings hoTrao = new LamMoveSettings { startRange = 1.8f, lungeDistance = 0.8f };
        [Tooltip("She stands still while she changes stance.")]
        [Min(0f)] public float phaseTwoPauseSeconds = 1f;

        [Header("Phase 2: grab, announced by the drum")]
        [Min(0.5f)] public float grabStartRange = 3f;
        [Min(0f)] public float grabLungeDistance = 3.5f;
        [Min(0.05f)] public float grabLungeSeconds = 0.45f;
        [Min(0.1f)] public float grabContactRangeX = 1.25f;
        [Tooltip("Vertical reach; a jumping Truong is out of it.")]
        [Min(0.1f)] public float grabContactRangeY = 0.9f;
        [Min(0f)] public float grabMissOpenSeconds = 1f;

        [Header("Rhythm")]
        [Tooltip("Fraction of her 4.8 units/s.")]
        [Range(0f, 1f)] public float moveSpeedFactor = 0.8f;
        [Min(0f)] public float restBetweenAttacksSeconds = 0.6f;
        [Min(0f)] public float restAfterGrappleSeconds = 0.8f;
        [Tooltip("Lunges stop this far from Truong's centre.")]
        [Min(0f)] public float minGap = 1.05f;
        [Min(0f)] public float grappleReleaseKnockbackSpeed = 3f;
        [Min(0f)] public float thrownKnockbackSpeed = 4f;

        [Header("End")]
        [Tooltip("Truong lies thrown this long before the duel starts over.")]
        [Min(0f)] public float restartDelaySeconds = 1.5f;
        [Tooltip("Truong's controls stay locked this long after he throws her, then the closing panels take over.")]
        [Min(0f)] public float endLockSeconds = 2f;

        public LamMoveSettings GetMove(LamMoveKind kind)
        {
            switch (kind)
            {
                case LamMoveKind.HoXuatSon: return hoXuatSon;
                case LamMoveKind.HoViTao: return hoViTao;
                case LamMoveKind.HoTrao: return hoTrao;
                default: return null;
            }
        }
    }
}
