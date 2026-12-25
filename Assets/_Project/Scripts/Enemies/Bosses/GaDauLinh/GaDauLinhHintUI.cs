using UnityEngine;

namespace HacHo
{
    /// <summary>SPEC_M2 §2.4: reminds a player with a drawn weapon that wrestling needs bare hands.</summary>
    public class GaDauLinhHintUI : MonoBehaviour
    {
        private const string Hint = "Q: cất binh khí để vật";

        [SerializeField] private GaDauLinhBrain boss;

        private GUIStyle _style;
        private Font _font;

        public void Configure(GaDauLinhBrain bossBrain) => boss = bossBrain;

        private void Awake()
        {
            useGUILayout = false;
            _font = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Tahoma", "Arial" }, 18);
        }

        private void OnGUI()
        {
            if (boss == null || !boss.IsFighting || boss.Stage != GaDauLinhStage.StaffThrown) return;
            if (GrappleSystem.Active == null || !GrappleSystem.Active.IsHoldingWeapon) return;

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label)
                {
                    font = _font,
                    fontSize = 18,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = DongHoPalette.TrangDiep }
                };
            }

            // Right above the boss name and HP bar.
            var box = new Rect(Screen.width * 0.5f - 150f, Screen.height - 122f, 300f, 30f);
            Color previous = GUI.color;
            GUI.color = DongHoPalette.DenThan;
            GUI.DrawTexture(box, Texture2D.whiteTexture);
            GUI.color = previous;
            GUI.Label(box, Hint, _style);
        }
    }
}
