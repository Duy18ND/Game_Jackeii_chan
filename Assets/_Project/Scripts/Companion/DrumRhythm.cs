namespace HacHo
{
    /// <summary>The three chèo rhythms of Chú Kép (Design/docs/03_LOI_CHOI_CACH_CHOI.md §13).</summary>
    public enum DrumRhythm
    {
        None = 0,
        Hoi = 1,
        Don = 2,
        Lang = 3
    }

    public static class DrumRhythmExtensions
    {
        public static string ToRhythmId(this DrumRhythm rhythm)
        {
            switch (rhythm)
            {
                case DrumRhythm.Hoi: return "nhip_hoi";
                case DrumRhythm.Don: return "nhip_don";
                case DrumRhythm.Lang: return "nhip_lang";
                default: return string.Empty;
            }
        }

        public static string ToVietnameseName(this DrumRhythm rhythm)
        {
            switch (rhythm)
            {
                case DrumRhythm.Hoi: return "Nhịp hội (đánh nhanh hơn)";
                case DrumRhythm.Don: return "Nhịp dồn (tăng sức vật)";
                case DrumRhythm.Lang: return "Nhịp lắng (hồi nội khí)";
                default: return string.Empty;
            }
        }
    }
}
