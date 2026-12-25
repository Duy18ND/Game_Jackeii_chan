using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// SPEC_M2 §2.1 defaults used by M2BossBuilder to create missing Attack_gdl_*.asset files.
    /// Damage, frames and reach come from the spec; knockback, hitstun and exact boxes are Đề xuất.
    /// The grab (gdl_nam) has no AttackDef: a lost grab deals GrappleConfig.enemyGrabThrowDamage (15).
    /// </summary>
    public static class GaDauLinhAttackSpecs
    {
        /// <summary>A crouching Truong is 1.8 tall, so a High attack must stay above this.</summary>
        public const float HighMinBottom = 2.0f;
        /// <summary>A Low attack must stay below this for a jump to clear it.</summary>
        public const float LowMaxTop = 0.8f;

        public static readonly StaffAttackSpec QuetCon = new StaffAttackSpec("gdl_quet_con", "Quét côn", AttackHeight.Cao,
            14, 28, 6, 24, false, 5f, 0.3f, new Vector2(2.6f, 0.8f), new Vector2(1.7f, 2.5f));

        public static readonly StaffAttackSpec BoCon = new StaffAttackSpec("gdl_bo_con", "Bổ côn", AttackHeight.Giua,
            18, 34, 5, 30, true, 7f, 0.45f, new Vector2(2.0f, 1.8f), new Vector2(1.4f, 1.7f));

        /// <summary>The dash itself is GaDauLinhConfig.thrustDistance; this box only covers the staff in front of him.</summary>
        public static readonly StaffAttackSpec DamLao = new StaffAttackSpec("gdl_dam_lao", "Đâm lao", AttackHeight.Thap,
            12, 30, 14, 28, false, 5f, 0.3f, new Vector2(1.6f, 0.6f), new Vector2(0.9f, 0.4f));
    }
}
