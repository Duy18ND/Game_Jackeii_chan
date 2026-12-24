using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Official 8-color Dong Ho woodblock palette from Design/data/bang_mau.json.
    /// </summary>
    public static class DongHoPalette
    {
        public static readonly Color DenThan = Parse("#1E1B18");     // Viền, bóng
        public static readonly Color DoSon = Parse("#B5452A");       // Hiệu ứng chiêu, cờ hội
        public static readonly Color NauDat = Parse("#A4553A");      // Áo cánh, mái ngói, Trường (M0)
        public static readonly Color VangHoaHoe = Parse("#D9A441");  // Ánh nắng, chữ, phần thưởng
        public static readonly Color XanhCham = Parse("#2F4A6B");    // Đêm, nước lũ, Lính Bóng (M0)
        public static readonly Color XanhLa = Parse("#5E7A3A");      // Đồng chiêm, tre
        public static readonly Color NauBun = Parse("#7A5236");      // Ruộng bùn, thân đê
        public static readonly Color TrangDiep = Parse("#EFE6D2");   // Giấy, ruộng muối, nền chữ

        private static Color Parse(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;
        }
    }
}
