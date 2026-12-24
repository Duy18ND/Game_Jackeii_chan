namespace HacHo
{
    /// <summary>
    /// Ending selection logic matching Design/data/ket_cuc.json.
    /// </summary>
    public static class EndingEvaluator
    {
        public const string DongCuaVoDuong = "dong_cua_vo_duong";
        public const string HaiNgaDuong = "hai_nga_duong";
        public const string TruyenQuyen = "truyen_quyen";

        public static bool CanUnlockHiddenPhase(int collectedScrollPages, TamTier tamTier)
        {
            return collectedScrollPages >= 9 && tamTier == TamTier.High;
        }

        public static string Evaluate(int collectedScrollPages, TamTier tamTier, bool clearedHiddenPhaseParryOnly)
        {
            // Step 1: 9 pages + High Tâm -> hidden phase Hổ Quy Sơn
            if (CanUnlockHiddenPhase(collectedScrollPages, tamTier))
            {
                return clearedHiddenPhaseParryOnly ? TruyenQuyen : HaiNgaDuong;
            }

            // Step 2: Low Tâm -> Đóng Cửa Võ Đường
            if (tamTier == TamTier.Low)
            {
                return DongCuaVoDuong;
            }

            // Step 3: Otherwise -> Hai Ngả Đường
            return HaiNgaDuong;
        }
    }
}
