namespace HacHo
{
    /// <summary>
    /// Four official wrestling festival drum cues from Design/data/tin_hieu_trong.json & GDD v2 §6.
    /// </summary>
    public enum DrumCueType
    {
        None = 0,
        VaoThe = 1,
        QuaNguy = 2,
        SapNga = 3,
        PhanThangBai = 4
    }

    public static class DrumCueTypeExtensions
    {
        public static string ToCueId(this DrumCueType cue)
        {
            switch (cue)
            {
                case DrumCueType.VaoThe: return "vao_the";
                case DrumCueType.QuaNguy: return "qua_nguy";
                case DrumCueType.SapNga: return "sap_nga";
                case DrumCueType.PhanThangBai: return "phan_thang_bai";
                default: return string.Empty;
            }
        }

        public static string ToVietnameseName(this DrumCueType cue)
        {
            switch (cue)
            {
                case DrumCueType.VaoThe: return "Trống nhanh (Vào thế)";
                case DrumCueType.QuaNguy: return "Trống chậm (Qua nguy)";
                case DrumCueType.SapNga: return "Trống dồn (Sắp ngã!)";
                case DrumCueType.PhanThangBai: return "Một tiếng (Phân thắng bại)";
                default: return string.Empty;
            }
        }

        public static string ToShortBanner(this DrumCueType cue)
        {
            switch (cue)
            {
                case DrumCueType.VaoThe: return "VÀO THẾ!";
                case DrumCueType.QuaNguy: return "QUA NGUY";
                case DrumCueType.SapNga: return "TRỐNG DỒN — SẮP NGÃ!";
                case DrumCueType.PhanThangBai: return "PHÂN THẮNG BẠI!";
                default: return string.Empty;
            }
        }
    }
}
