using UnityEngine;

namespace HacHo
{
    /// <summary>M3-05: every pickup number. Values are Đề xuất unless a GDD section is named.</summary>
    [CreateAssetMenu(menuName = "HacHo/Economy/Pickup Config", fileName = "PickupConfig")]
    public class PickupConfig : ScriptableObject
    {
        [Header("Coins")]
        [Min(1)] public int smallCoinValue = 1;
        [Min(1)] public int bigCoinValue = 5;
        [Tooltip("0 = no magnet.")]
        [Min(0f)] public float magnetRadius = 1.8f;
        [Min(0f)] public float magnetSpeed = 12f;
        [Tooltip("Height above the collector's feet that magnetised coins fly to.")]
        public float magnetTargetHeight = 1.2f;
        [Min(0f)] public float magnetCollectDistance = 0.3f;

        [Header("Gói xôi (GDD v2 §11: +15 HP, not sold)")]
        [Min(1)] public int xoiHealAmount = 15;

        [Header("Pickup lifetime and collision")]
        [Tooltip("Seconds before a dropped pickup disappears. 0 = never.")]
        [Min(0f)] public float despawnSeconds = 12f;
        [Tooltip("Seconds after spawning before a pickup can be collected, so the drop is readable.")]
        [Min(0f)] public float collectDelaySeconds = 0.35f;
        [Min(0.05f)] public float pickupRadius = 0.4f;

        [Header("Drop scatter")]
        [Min(0f)] public float scatterSpeedX = 3f;
        [Min(0f)] public float scatterSpeedY = 6f;
        [Min(0f)] public float gravity = 20f;
        [Tooltip("Drops spawn this high above the broken prop's base and land back on the base.")]
        [Min(0f)] public float dropSpawnHeight = 0.8f;

        [Header("Grey-box visuals")]
        public Sprite pickupSprite;
        public Color smallCoinColor = new Color(0.85f, 0.65f, 0.2f);
        public Color bigCoinColor = new Color(1f, 0.82f, 0.3f);
        public Color xoiColor = new Color(0.95f, 0.92f, 0.82f);
        public Vector2 smallCoinSize = new Vector2(0.3f, 0.3f);
        public Vector2 bigCoinSize = new Vector2(0.45f, 0.45f);
        public Vector2 xoiSize = new Vector2(0.6f, 0.4f);
        public int sortingOrder = 6;
    }
}
