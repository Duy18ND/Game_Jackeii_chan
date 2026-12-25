using UnityEngine;

namespace HacHo
{
    /// <summary>Thế bar at the bottom of the screen, in the place of a boss HP bar.</summary>
    public class LamStanceBarUI : MonoBehaviour
    {
        private const string Title = "{0} · Thế";
        private const string GrabHint = "Lam loạng choạng: K để vật!";

        [SerializeField] private LamBossBrain lam;

        private string _title;

        public void Configure(LamBossBrain brain) => lam = brain;

        private void Awake() => useGUILayout = false;

        private void OnGUI()
        {
            if (lam == null || !lam.IsFighting) return;
            _title ??= string.Format(Title, lam.Config.displayName);

            float width = Mathf.Min(560f, Screen.width - 80f);
            var bar = new Rect((Screen.width - width) * 0.5f, Screen.height - 60f, width, 16f);
            MiniGameGui.Label(bar.y - 14f, _title, 16, DongHoPalette.DenThan);
            MiniGameGui.Fill(bar, DongHoPalette.DenThan);
            MiniGameGui.Fill(new Rect(bar.x + 2f, bar.y + 2f, (bar.width - 4f) * lam.Duel.StanceRatio, bar.height - 4f),
                DongHoPalette.VangHoaHoe);
            if (lam.State == LamBossState.Staggered) MiniGameGui.Label(bar.y - 46f, GrabHint, 22, DongHoPalette.DoSon);
        }
    }
}
