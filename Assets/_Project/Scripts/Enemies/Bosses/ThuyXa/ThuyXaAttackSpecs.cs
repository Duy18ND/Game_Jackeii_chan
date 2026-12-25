using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Defaults used by M5BossBuilder to create missing Attack_tx_*.asset files. Heights come from GDD v2 §13.3
    /// (docs/04 calls the sweep "cao", the GDD makes it Thấp: both are dodged by jumping). Numbers are Đề xuất.
    /// The pull has no AttackDef: it deals the water damage.
    /// </summary>
    public static class ThuyXaAttackSpecs
    {
        /// <summary>A crouching Truong is 1.8 tall and docs/04 lets him duck the straight chain.</summary>
        public const float StraightMinBottom = 1.9f;
        /// <summary>A Low attack must stay below this for a jump to clear it.</summary>
        public const float LowMaxTop = 0.8f;

        // Both reach from his own boat to the far edge of Truong's boat, so there is no safe spot in phase 1.
        public static readonly StaffAttackSpec XichThang = new StaffAttackSpec("tx_xich_thang", "Xích thẳng", AttackHeight.Giua,
            12, 36, 8, 30, false, 4f, 0.3f, new Vector2(14.4f, 0.45f), new Vector2(7.6f, 2.2f));

        public static readonly StaffAttackSpec XichVong = new StaffAttackSpec("tx_xich_vong", "Xích vòng", AttackHeight.Thap,
            14, 40, 10, 32, false, 4f, 0.3f, new Vector2(14.4f, 0.5f), new Vector2(7.6f, 0.45f));
    }
}
