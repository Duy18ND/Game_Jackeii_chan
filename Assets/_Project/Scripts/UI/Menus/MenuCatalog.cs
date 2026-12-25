namespace HacHo
{
    /// <summary>Ids listed by the menus, in display order (GDD v2 §7, §14; Design/data).</summary>
    public static class MenuCatalog
    {
        /// <summary>Nine moves; page N unlocks move N. The first five are in this release.</summary>
        public static readonly string[] MoveIds =
        {
            "ho_xuat_son", "ho_vi_tao", "ho_trao", "ho_khieu", "ho_phuc",
            "ho_duoc_gian", "ho_bao_son", "hac_ho_lien_hoan", "ho_quy_son"
        };

        public const int FirstReleaseMoves = 5;

        public static readonly string[] GrappleIds = { "ngang_chan", "ghi_vai", "gong_thoat", "dung_tan_vung" };

        public static readonly string[] CharacterIds =
        {
            "truong", "lam", "ong_hac_ho", "chu_kep_trong", "ba_lang", "dan_chai_ca_kheo",
            "ga_dau_linh", "thuy_xa", "lao_ca_kheo", "linh_bong"
        };

        public static string PageId(int number) => "trang_" + number;

        /// <summary>Page numbers hidden in a stage (GDD v2 §14.5).</summary>
        public static int[] PagesOfStage(string stageId)
        {
            switch (stageId)
            {
                case "man2_ben_van": return new[] { 1, 2 };
                case "hoi_tuong_lam": return new[] { 3 };
                case "man3_con_muoi": return new[] { 4, 5 };
                default: return System.Array.Empty<int>();
            }
        }

        public static string SceneOfStage(string stageId)
        {
            switch (stageId)
            {
                case "man1_ha_de": return "Man1_HaDe";
                case "man2_ben_van": return "Man2_BenVan";
                case "hoi_tuong_lam": return "HoiTuong_Lam";
                case "man3_con_muoi": return "Man3_ConMuoi";
                default: return null;
            }
        }

        public const string MainMenuScene = "MainMenu";
    }
}
