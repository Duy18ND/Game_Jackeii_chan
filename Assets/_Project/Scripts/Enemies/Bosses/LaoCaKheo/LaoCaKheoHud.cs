using UnityEngine;

namespace HacHo
{
    /// <summary>Vững gauge above the HP bar, and one line saying what works in the current phase.</summary>
    public class LaoCaKheoHud : MonoBehaviour
    {
        [SerializeField] private LaoCaKheoBrain boss;

        public void Configure(LaoCaKheoBrain bossBrain) => boss = bossBrain;

        private void OnGUI()
        {
            if (boss == null || !boss.IsFighting || boss.Fight == null) return;

            // BossHealthBarUI draws the name at height - 84 and the HP bar at height - 60.
            float width = Mathf.Min(560f, Screen.width - 80f);
            var bar = new Rect((Screen.width - width) * 0.5f, Screen.height - 98f, width, 10f);
            MiniGameGui.Fill(bar, DongHoPalette.DenThan);
            float fill = (bar.width - 4f) * boss.Fight.BalanceNormalized;
            MiniGameGui.Fill(new Rect(bar.x + 2f, bar.y + 2f, fill, bar.height - 4f), DongHoPalette.VangHoaHoe);
            MiniGameGui.Label(bar.y - 14f, "Vững", 14, DongHoPalette.DenThan);

            string hint = GetHint();
            if (hint == null) return;
            var box = new Rect(Screen.width * 0.5f - 240f, bar.y - 60f, 480f, 32f);
            MiniGameGui.Fill(box, DongHoPalette.DenThan);
            MiniGameGui.Label(box.center.y, hint, 18, DongHoPalette.TrangDiep);
        }

        private string GetHint()
        {
            if (!boss.IsOffBalance) return boss.StiltsWereHit ? null : "S + J: quét vào cà kheo";
            bool armed = GrappleSystem.Active != null && GrappleSystem.Active.IsHoldingWeapon;
            string action = armed ? "Q: cất binh khí để vật" : "K: vào thế vật";
            return $"Lão chới với! {action} ({Mathf.CeilToInt(boss.Fight.OffBalanceSecondsLeft)})";
        }
    }
}
