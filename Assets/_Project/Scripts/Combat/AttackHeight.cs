namespace HacHo
{
    /// <summary>
    /// Attack height classification from GDD v2 §4.2 governing crouch dodge, guard, and parry rules.
    /// </summary>
    public enum AttackHeight
    {
        Cao = 0,
        Giua = 1,
        Thap = 2,
        Nam = 3,
        ChopDo = 4
    }

    public static class AttackHeightExtensions
    {
        public static string ToVietnameseName(this AttackHeight height)
        {
            switch (height)
            {
                case AttackHeight.Cao: return "Cao";
                case AttackHeight.Thap: return "Thấp";
                case AttackHeight.Nam: return "Nắm";
                case AttackHeight.ChopDo: return "Chớp đỏ";
                default: return "Giữa";
            }
        }
    }
}
