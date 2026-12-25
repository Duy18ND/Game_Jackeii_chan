using UnityEngine;

namespace HacHo
{
    /// <summary>Grey-box line with the carried potions, bottom left. Hidden while none is carried.</summary>
    [RequireComponent(typeof(PlayerItems))]
    public class PotionHud : MonoBehaviour
    {
        private PlayerItems _items;
        private GUIStyle _style;

        private void Awake()
        {
            useGUILayout = false;
            _items = GetComponent<PlayerItems>();
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;

            int heal = _items.Count(ShopItemIds.ThuocHoiMau);
            int qi = _items.Count(ShopItemIds.ThuocKhi);
            if (heal + qi <= 0) return;

            _style ??= new GUIStyle(GUI.skin.label) { font = GameFont.Get(), fontStyle = FontStyle.Bold, normal = { textColor = DongHoPalette.DenThan } };
            float scale = Screen.height / 720f;
            _style.fontSize = Mathf.RoundToInt(18f * scale);
            GUI.Label(new Rect(16f * scale, Screen.height - 34f * scale, 460f * scale, 28f * scale),
                $"[1] Thuốc hồi máu ×{heal}    [2] Thuốc khí ×{qi}", _style);
        }
    }
}
