using UnityEngine;

namespace HacHo
{
    /// <summary>First values of Attack_lck_bo_con.asset. Height ChopDo is from GDD v2 §13.3; the numbers are Đề xuất.</summary>
    public static class LaoCaKheoAttackSpecs
    {
        /// <summary>
        /// Wide blow from above: too tall to jump, cannot be guarded, can be parried. The box starts a little in front
        /// of the stilts, so the place to sweep them from is not perfectly safe.
        /// </summary>
        public static readonly StaffAttackSpec BoCon = new StaffAttackSpec("lck_bo_con", "Bổ côn từ trên cao",
            AttackHeight.ChopDo, 20, 44, 6, 40, true, 7f, 0.45f, new Vector2(3.4f, 3.6f), new Vector2(2.6f, 1.9f));
    }
}
