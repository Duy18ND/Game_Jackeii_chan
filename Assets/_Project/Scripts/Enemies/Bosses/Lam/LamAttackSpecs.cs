using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// First values of the Attack_lam_*.asset files. Heights: GDD v2 §13.3 (cuts Giữa, fifth Chớp đỏ, Hổ Vĩ Tảo Thấp).
    /// TODO(thiết kế): the GDD gives no height for Hổ Xuất Sơn and Hổ Trảo; both are Giữa. Damage and frames: Đề xuất.
    /// </summary>
    public static class LamAttackSpecs
    {
        private static readonly Vector2 CutSize = new Vector2(0.9f, 0.9f); // twin swords reach 1.1 (GDD v2 §8)
        private static readonly Vector2 CutOffset = new Vector2(0.65f, 1.7f);

        /// <summary>
        /// Four quick cuts, then a held fifth: long enough to let go of L, wait out the 20-frame parry lockout and
        /// press again.
        /// </summary>
        public static readonly StaffAttackSpec[] SwordChain =
        {
            Cut(1, 16, 4, 6), Cut(2, 7, 4, 3), Cut(3, 7, 4, 3), Cut(4, 7, 5, 3),
            new StaffAttackSpec("lam_kiem_5", "Lam: nhát thứ năm", AttackHeight.ChopDo,
                12, 40, 4, 30, true, 6f, 0.4f, CutSize, CutOffset)
        };

        public static readonly StaffAttackSpec HoXuatSon = new StaffAttackSpec("lam_ho_xuat_son", "Lam: Hổ Xuất Sơn", AttackHeight.Giua,
            14, 28, 6, 28, true, 8f, 0.5f, new Vector2(1.6f, 1.1f), new Vector2(1.1f, 1.7f));

        public static readonly StaffAttackSpec HoViTao = new StaffAttackSpec("lam_ho_vi_tao", "Lam: Hổ Vĩ Tảo", AttackHeight.Thap,
            10, 26, 5, 26, false, 4f, 0.4f, new Vector2(2.0f, 0.6f), new Vector2(1.1f, 0.4f));

        public static readonly StaffAttackSpec HoTrao = new StaffAttackSpec("lam_ho_trao", "Lam: Hổ Trảo", AttackHeight.Giua,
            12, 22, 4, 24, true, 5f, 0.4f, new Vector2(1.2f, 1.0f), new Vector2(0.9f, 1.8f));

        private static StaffAttackSpec Cut(int number, int startup, int damage, int recovery)
        {
            return new StaffAttackSpec($"lam_kiem_{number}", $"Lam: song kiếm {number}", AttackHeight.Giua,
                damage, startup, 3, recovery, false, 1.5f, 0.2f, CutSize, CutOffset);
        }
    }
}
