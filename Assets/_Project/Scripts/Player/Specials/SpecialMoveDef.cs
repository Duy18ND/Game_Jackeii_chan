using UnityEngine;

namespace HacHo
{
    /// <summary>M2-08: one Hắc Hổ quyền move (GDD v2 §7.2).</summary>
    [CreateAssetMenu(fileName = "SpecialMoveDef", menuName = "HacHo/Combat/Special Move Definition")]
    public class SpecialMoveDef : ScriptableObject
    {
        [Header("Identity")]
        public string moveId = "ho_xuat_son";
        public string displayName = "Hổ Xuất Sơn";

        [Header("Cost & Unlock")]
        [Tooltip("Inner-energy segments spent.")]
        [Min(0)] public int costSegments = 1;
        public bool requiresUnlock = true;
        [Tooltip("Trang quyền phổ that unlocks the move (Design/data/trang_quyen_pho.json).")]
        public string unlockPageId = "trang_1";

        [Header("Execution")]
        public SpecialMoveInput input = SpecialMoveInput.Neutral;
        public AttackDef attack;
        [Tooltip("Forward burst speed when the move starts (0 = none).")]
        [Min(0f)] public float lungeSpeed;
        [Tooltip("Counter moves only: how long after the dodge or parry I still counts (60 fps frames).")]
        [Min(1)] public int counterWindowFrames = 20;
    }
}
