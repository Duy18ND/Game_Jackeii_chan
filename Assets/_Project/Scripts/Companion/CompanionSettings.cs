using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Every number of Chú Kép. Rhythm values are the spec's (Đề xuất). Nhịp lắng's energy rate already
    /// lives in InnerEnergyConfig.nhipLangGainPerSecond.
    /// </summary>
    [Serializable]
    public class CompanionSettings
    {
        [Header("Quest")]
        [Min(1)] public int requiredDrumsticks = 3;
        [Min(0.5f)] public float talkRadius = 1.8f;
        [Min(1f)] public float dialogueSeconds = 4.5f;

        [Header("Follow")]
        [Min(0f)] public float followDistance = 1.8f;
        [Min(0f)] public float followSpeed = 7.5f;
        [Min(0f)] public float stopTolerance = 0.15f;
        [Min(1f)] public float teleportDistance = 10f;
        [Min(1f)] public float teleportHeight = 4f;

        [Header("Nhịp hội")]
        [Min(1f)] public float hoiAttackSpeed = 1.2f;
        [Min(1f)] public float hoiSeconds = 15f;

        [Header("Nhịp dồn")]
        [Min(1f)] public float donGrappleAdvantage = 1.3f;
        [Min(0f)] public float donSapNgaBonusSeconds = 0.15f;
        [Min(1f)] public float donSeconds = 15f;

        [Header("Nhịp lắng")]
        [Min(1f)] public float langSeconds = 10f;

        [Header("Choosing")]
        [Tooltip("Shortest time a fighting rhythm plays before switching to the other one.")]
        [Min(0f)] public float minSwitchSeconds = 2f;
        [Tooltip("Enemies within this distance of Truong count as the current fight.")]
        [Min(1f)] public float senseRadius = 12f;
        [Min(0.05f)] public float senseIntervalSeconds = 0.25f;

        [Header("Interrupted by enemies")]
        [Min(0f)] public float interruptSeconds = 5f;
        [Min(0f)] public float interruptRadius = 1.5f;

        [Header("Audio")]
        [Range(0f, 1f)] public float loopVolume = 0.4f;
        [Tooltip("Volume while a wrestling drum cue plays or Truong grapples.")]
        [Range(0f, 1f)] public float duckedVolume = 0.08f;
        [Min(0.1f)] public float volumeRecoverPerSecond = 0.8f;
    }
}
