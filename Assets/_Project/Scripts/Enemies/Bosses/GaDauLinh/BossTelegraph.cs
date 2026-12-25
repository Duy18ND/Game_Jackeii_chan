using UnityEngine;

namespace HacHo
{
    /// <summary>Grey-box icons above the boss: same shapes and colours per attack height as Lính Bóng (GDD v2 §4.2).</summary>
    public static class BossTelegraph
    {
        public static void ShowAttack(SpriteRenderer icon, AttackHeight height)
        {
            switch (height)
            {
                case AttackHeight.Cao: Show(icon, new Vector2(1.2f, 0.24f), DongHoPalette.VangHoaHoe); break;
                case AttackHeight.Thap: Show(icon, new Vector2(0.24f, 0.9f), DongHoPalette.XanhLa); break;
                case AttackHeight.Nam: Show(icon, new Vector2(0.85f, 0.45f), DongHoPalette.DoSon); break;
                default: Show(icon, new Vector2(0.5f, 0.5f), DongHoPalette.VangHoaHoe); break;
            }
        }

        /// <summary>Breathing or caught off balance: hit or grab him now.</summary>
        public static void ShowOpening(SpriteRenderer icon) => Show(icon, new Vector2(0.9f, 0.15f), DongHoPalette.TrangDiep);

        public static void ShowShout(SpriteRenderer icon) => Show(icon, new Vector2(1.4f, 0.6f), DongHoPalette.DoSon);

        public static void Hide(SpriteRenderer icon)
        {
            if (icon != null) icon.enabled = false;
        }

        private static void Show(SpriteRenderer icon, Vector2 size, Color color)
        {
            if (icon == null) return;
            icon.transform.localScale = new Vector3(size.x, size.y, 1f);
            icon.color = color;
            icon.enabled = true;
        }
    }
}
