namespace HacHo
{
    /// <summary>Pages 1-5 of the first build (GDD v2 §7.2, §14.5; Design/data/trang_quyen_pho.json).</summary>
    public static class PageCatalog
    {
        private static readonly PageInfo[] Pages =
        {
            new PageInfo("trang_1", "ho_xuat_son", "Hổ Xuất Sơn",
                "Đứng và bấm I (tay cầm: RT). Tốn 1 vạch nội khí."),
            new PageInfo("trang_2", "ho_vi_tao", "Hổ Vĩ Tảo",
                "Giữ S rồi bấm I (tay cầm: xuống + RT). Tốn 1 vạch nội khí."),
            new PageInfo("trang_3", "ho_trao", "Hổ Trảo",
                "Giữ hướng tiến rồi bấm I (tay cầm: tiến + RT). Tốn 1 vạch nội khí."),
            new PageInfo("trang_4", "ho_khieu", "Hổ Khiếu",
                "Giữ hướng lùi rồi bấm I (tay cầm: lùi + RT). Tốn 1 vạch nội khí."),
            new PageInfo("trang_5", "ho_phuc", "Hổ Phục",
                "Ngồi né hoặc hóa giải một đòn Cao rồi bấm I ngay. Không tốn nội khí.")
        };

        public static int Count => Pages.Length;

        public static bool TryGet(string pageId, out PageInfo info)
        {
            for (int i = 0; i < Pages.Length; i++)
            {
                if (Pages[i].PageId != pageId) continue;
                info = Pages[i];
                return true;
            }

            info = default;
            return false;
        }
    }
}
