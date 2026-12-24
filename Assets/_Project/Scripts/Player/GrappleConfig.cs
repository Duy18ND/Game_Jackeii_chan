using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// ScriptableObject holding all wrestling/grapple balance numbers from GDD v2 §6.
    /// </summary>
    [CreateAssetMenu(fileName = "GrappleConfig", menuName = "HacHo/Config/Grapple Config")]
    public class GrappleConfig : ScriptableObject
    {
        [Header("Grab Range (GDD v2 §6.1: 0.8u edge-to-edge reach)")]
        [Min(0.1f)] public float grabRange = 0.8f;
        [Min(0.2f)] public float grappleSeparation = 1.05f;

        [Tooltip("Max vertical offset between Truong and a target for the grab to connect.")]
        [Min(0f)] public float grabMaxVerticalOffset = 1.35f;
        [Tooltip("How far behind Truong's facing direction (units) a target may still be grabbed.")]
        [Min(0f)] public float grabBehindTolerance = 0.35f;
        [Tooltip("Extra radius on top of grab range + half width for the broad-phase target search.")]
        [Min(0f)] public float probeRadiusPadding = 1.2f;
        [Tooltip("Search circle centre offset from Truong's feet; X is mirrored by facing direction.")]
        public Vector2 probeCenterOffset = new Vector2(0.4f, 1.4f);

        [Header("Struggle Phase (GDD v2 §6.2: 1.0 - 2.0s)")]
        [Min(0.2f)] public float struggleMinSeconds = 1.0f;
        [Min(0.2f)] public float struggleMaxSeconds = 2.0f;
        [Range(0f, 1f)] public float baseStartingAdvantage = 0.5f;
        [Range(0f, 0.5f)] public float staggerAdvantageBonus = 0.3f;
        [Min(0.01f)] public float playerMashGain = 0.08f;
        [Min(0f)] public float enemyPushRatePerSecond = 0.16f;
        [Tooltip("Subtracted from the base starting advantage when the enemy initiates the grab.")]
        [Range(0f, 1f)] public float enemyGrabAdvantagePenalty = 0.1f;

        [Header("Sắp Ngã Resolution (GDD v2 §6.3 - §6.4)")]
        [Range(0f, 1f)] public float wrongInputPenalty = 0.35f;
        [Range(0f, 1f)] public float lowAdvantageThrowThreshold = 0.35f;
        [Min(1)] public int maxStruggleRounds = 2;

        [Header("Damage & Feedback")]
        [Min(0)] public int playerFailedThrowDamage = 12;
        [Min(0)] public int enemyGrabThrowDamage = 15;
        [Min(0f)] public float throwKnockbackSpeed = 6.5f;
        [Min(0)] public int throwHitstopFrames = 8;
        [Min(0f)] public float throwScreenShakeIntensity = 0.15f;
        [Min(0.1f)] public float escapeEnemyStaggerSeconds = 0.8f;
        [Tooltip("Screen shake duration when Truong throws an enemy.")]
        [Min(0f)] public float throwScreenShakeSeconds = 0.16f;
        [Tooltip("Hitstun Truong takes when he is thrown.")]
        [Min(0f)] public float thrownHitstunSeconds = 0.45f;
        [Tooltip("Screen shake intensity when Truong is thrown.")]
        [Min(0f)] public float thrownScreenShakeIntensity = 0.12f;
        [Tooltip("Screen shake duration when Truong is thrown.")]
        [Min(0f)] public float thrownScreenShakeSeconds = 0.14f;
    }
}
