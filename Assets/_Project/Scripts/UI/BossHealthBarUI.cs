using UnityEngine;

namespace HacHo
{
    /// <summary>M2-03: boss HP bar at the bottom of the screen with one notch per phase threshold.</summary>
    public class BossHealthBarUI : MonoBehaviour
    {
        [SerializeField] private BossPhaseController boss;

        private GUIStyle _nameStyle;
        private Font _font;

        public void SetBoss(BossPhaseController controller) => boss = controller;

        private void Awake()
        {
            _font = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Tahoma", "Arial" }, 16);
        }

        private void OnGUI()
        {
            if (boss == null || !boss.isActiveAndEnabled || boss.Def == null) return;
            HealthComponent health = boss.Health;
            if (health == null || health.IsDead) return;

            if (_nameStyle == null)
            {
                _nameStyle = new GUIStyle(GUI.skin.label)
                {
                    font = _font,
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = DongHoPalette.DenThan }
                };
            }

            float width = Mathf.Min(560f, Screen.width - 80f);
            var bar = new Rect((Screen.width - width) * 0.5f, Screen.height - 60f, width, 16f);
            float ratio = health.MaxHealth > 0 ? Mathf.Clamp01((float)health.CurrentHealth / health.MaxHealth) : 0f;

            GUI.Label(new Rect(bar.x, bar.y - 24f, bar.width, 22f), boss.Def.displayName, _nameStyle);
            Fill(bar, DongHoPalette.DenThan);
            Fill(new Rect(bar.x + 2f, bar.y + 2f, (bar.width - 4f) * ratio, bar.height - 4f), DongHoPalette.DoSon);

            BossPhase[] phases = boss.Def.phases;
            if (phases == null) return;
            for (int i = 1; i < phases.Length; i++)
            {
                float x = bar.x + 2f + (bar.width - 4f) * phases[i].startHpRatio;
                Fill(new Rect(x - 1.5f, bar.y - 3f, 3f, bar.height + 6f), DongHoPalette.VangHoaHoe);
            }
        }

        private static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
