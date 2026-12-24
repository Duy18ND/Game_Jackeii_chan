namespace HacHo
{
    public enum DifficultyLevel
    {
        Easy = 0,
        Normal = 1,
        Hard = 2
    }

    public static class DifficultyLevelExtensions
    {
        public static string ToVietnameseName(this DifficultyLevel level)
        {
            switch (level)
            {
                case DifficultyLevel.Easy: return "Dễ";
                case DifficultyLevel.Hard: return "Khó";
                default: return "Thường";
            }
        }

        public static DifficultyLevel Next(this DifficultyLevel level)
        {
            return (DifficultyLevel)(((int)level + 1) % 3);
        }
    }
}
