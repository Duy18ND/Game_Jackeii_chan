using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// ScriptableObject holding all Nội khí (Inner Energy) parameters from GDD v2 §7.1.
    /// </summary>
    [CreateAssetMenu(fileName = "InnerEnergyConfig", menuName = "HacHo/Config/Inner Energy Config")]
    public class InnerEnergyConfig : ScriptableObject
    {
        [Header("Capacity (GDD v2 §7.1: 3 segments x 100)")]
        [Min(1)] public int segmentCount = 3;
        [Min(1f)] public float pointsPerSegment = 100f;

        [Header("Gain Sources (GDD v2 §7.1)")]
        [Min(0f)] public float parryGain = 35f;
        [Min(0f)] public float normalGuardGain = 2f;
        [Min(0f)] public float grappleWinGain = 60f;
        [Min(0f)] public float normalAttackHitGain = 0f;
        [Min(0f)] public float nhipLangGainPerSecond = 10f;
        [Min(0f)] public float qiPotionGain = 100f;

        [Header("Qi Potion Boost (Thuốc khí)")]
        [Tooltip("Multiplier on all Nội khí gains while the potion boost is active.")]
        [Min(1f)] public float qiPotionBoostMultiplier = 1.5f;
        [Tooltip("Duration of the potion gain boost in seconds.")]
        [Min(0f)] public float qiPotionBoostSeconds = 30f;

        public float MaxPoints => Mathf.Max(1, segmentCount) * Mathf.Max(1f, pointsPerSegment);
    }
}
