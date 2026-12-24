using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// ScriptableObject holding all Guard & Parry anti-spam numbers from GDD v2 §5.
    /// </summary>
    [CreateAssetMenu(fileName = "GuardConfig", menuName = "HacHo/Config/Guard Config")]
    public class GuardConfig : ScriptableObject
    {
        [Header("Damage Reduction & Stamina (GDD v2 §5)")]
        [Range(0f, 1f)] public float damageReduction = 0.8f;
        [Min(1f)] public float maxGuardStamina = 100f;
        [Min(0f)] public float lightHitCost = 10f;
        [Min(0f)] public float heavyHitCost = 25f;

        [Header("Recovery & Break")]
        [Min(0f)] public float regenDelaySeconds = 1.0f;
        [Min(1f)] public float regenPerSecond = 25f;
        [Min(0.1f)] public float guardBreakStunSeconds = 1.0f;

        [Header("Parry Anti-Spam Lockout (60 fps frames)")]
        [Tooltip("Re-pressing L within this many frames of releasing L does NOT open a parry window.")]
        [Min(0)] public int parryRePressLockoutFrames = 20;

        [Header("Parry Result (GDD v2 §5)")]
        [Tooltip("Seconds the attacker is staggered (mất thế) after its hit is parried.")]
        [Min(0f)] public float parryStaggerSeconds = 0.6f;
        [Header("Parry feel (defender side)")]
        [Tooltip("Hit-stop frames (60 fps) on a successful parry.")]
        [Min(0)] public int parryHitstopFrames = 4;
        [Min(0f)] public float parryShakeIntensity = 0.06f;
        [Min(0f)] public float parryShakeSeconds = 0.08f;
    }
}
