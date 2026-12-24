using UnityEngine;

namespace HacHo
{
    /// <summary>M3-05: one breakable prop type (chum sành, sạp chợ, bù nhìn rơm) and its drop table.</summary>
    [CreateAssetMenu(menuName = "HacHo/Economy/Breakable", fileName = "Breakable")]
    public class BreakableDef : ScriptableObject
    {
        public string id;
        public string displayName;

        [Header("Toughness")]
        [Tooltip("Light hits needed to break the prop.")]
        [Min(1)] public int hitPoints = 2;
        [Tooltip("How many hits one heavy attack counts as.")]
        [Min(1)] public int heavyHitWeight = 2;

        [Header("Drop table")]
        [Min(0)] public int coinsMin = 3;
        [Min(0)] public int coinsMax = 6;
        [Range(0f, 1f)] public float xoiChance = 0.15f;

        [Header("Hurtbox (local space, pivot at the base)")]
        public Vector2 hurtboxSize = new Vector2(1f, 1.2f);
        public Vector2 hurtboxOffset = new Vector2(0f, 0.6f);
    }
}
