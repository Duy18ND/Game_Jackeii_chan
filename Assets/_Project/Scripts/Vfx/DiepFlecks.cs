using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M4-05: shimmering giấy điệp flecks for menu screens. Menus are OnGUI, so the flecks are drawn there,
    /// in unscaled time. Add it to a menu object and disable it together with the menu.
    /// </summary>
    public class DiepFlecks : MonoBehaviour
    {
        [SerializeField] private VfxLibrary library;
        [SerializeField, Range(1, 64)] private int count = 18;
        [Tooltip("Screen area in 0..1 (x, y from the top left).")]
        [SerializeField] private Rect area = new Rect(0f, 0f, 1f, 1f);
        [Tooltip("Fleck size as a fraction of screen height.")]
        [SerializeField] private float size = 0.03f;
        [SerializeField] private float twinkleSeconds = 1.4f;
        [SerializeField] private int guiDepth;

        public void Configure(VfxLibrary vfxLibrary)
        {
            library = vfxLibrary;
        }

        private void OnGUI()
        {
            if (library == null || Event.current.type != EventType.Repaint) return;
            VfxDef def = library.Find(VfxKind.DiepFleck);
            if (def == null || def.frames == null || def.frames.Length == 0) return;

            bool calm = VfxSettings.Resolve(library.reducedFlashingDefault);
            GUI.depth = guiDepth;
            Color previous = GUI.color;
            for (int i = 0; i < count; i++)
            {
                float phase = calm ? 0.5f : FleckLayout.Phase(Time.unscaledTime, twinkleSeconds, i);
                float glow = FleckLayout.Glow(phase);
                int frame = calm ? def.frames.Length / 2 : Mathf.Min(def.frames.Length - 1, (int)(glow * def.frames.Length));
                Sprite sprite = def.frames[frame];
                if (sprite == null) continue;

                float px = size * Screen.height;
                var at = new Rect(
                    (area.x + area.width * FleckLayout.Hash(i, 1)) * Screen.width - px * 0.5f,
                    (area.y + area.height * FleckLayout.Hash(i, 2)) * Screen.height - px * 0.5f,
                    px, px);
                Texture2D texture = sprite.texture;
                Rect r = sprite.rect;
                var uv = new Rect(r.x / texture.width, r.y / texture.height, r.width / texture.width, r.height / texture.height);
                GUI.color = new Color(1f, 1f, 1f, calm ? def.alpha * 0.5f : def.alpha * glow);
                GUI.DrawTextureWithTexCoords(at, texture, uv);
            }
            GUI.color = previous;
        }
    }
}
