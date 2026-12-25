namespace HacHo
{
    // TODO(thiết kế): move these into the string table once the lines are approved.
    public static class FlashbackText
    {
        public const string CopyPrompt = "Giữ L để chép trang quyền";
        public const string CopyDone = "Đã chép xong trang 3: Hổ Trảo";

        public const string TrialPrompt = "Nhấn L: chém hết hình nộm trong {0:F0} giây";
        public const string TrialTeach = "J: chém nhanh   K hoặc giữ J: hai kiếm chéo   W, W: nhảy hai lần";
        public const string TrialStatus = "Hình nộm {0}/{1}   Còn {2:F0} giây";
        public const string TrialWon = "Xong! {0:F1} giây";
        public const string TrialTimedOut = "Hết giờ. Nhấn L ở cọc cờ để thử lại";

        public const string MockPrompt = "Nhấn L: đánh trận giả bằng que với lũ trẻ";
        public const string MockStatus = "Còn {0} đứa   Lam được chạm thêm {1} lần";
        public const string MockLamWon = "Lũ trẻ: Chị Lam giỏi quá! Chơi nữa đi! (tạm)";
        public const string MockChildrenWon = "Lũ trẻ: Chạm được chị Lam rồi nhé! (tạm)";

        public static string Objective(FlashbackStep step)
        {
            switch (step)
            {
                case FlashbackStep.CopyPage: return "Sân nhà: chép lén trang quyền";
                case FlashbackStep.StrawTrial: return "Bờ ao: chém hình nộm rơm";
                case FlashbackStep.MockFight: return "Bờ ao: đánh trận giả với lũ trẻ";
                default: return string.Empty;
            }
        }
    }
}
