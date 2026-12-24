using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1-04: Placeholder Dong Ho vermilion seal (dấu son đỏ #B5452A) shown when Truong lands a Parry.
    /// Zero runtime GC: reuses pre-built SpriteRenderer children and animates in unscaled time so it stays crisp through hitstop.
    /// </summary>
    public class ParrySealEffect : MonoBehaviour
    {
        [SerializeField] private float durationSeconds = 0.36f;
        [SerializeField] private float startScale = 0.45f;
        [SerializeField] private float peakScale = 1.25f;
        [SerializeField] private SpriteRenderer outerFrameRenderer;
        [SerializeField] private SpriteRenderer innerSealRenderer;
        [SerializeField] private SpriteRenderer accentCrossRenderer;

        private float _timer;
        private bool _playing;

        public bool IsPlaying => _playing;

        public void Configure(Sprite pixelSprite)
        {
            if (pixelSprite == null) return;

            outerFrameRenderer = CreatePart("Seal_OuterOutline", pixelSprite, new Vector2(1.05f, 1.05f), DongHoPalette.DenThan, 30);
            innerSealRenderer = CreatePart("Seal_DoSon", pixelSprite, new Vector2(0.88f, 0.88f), DongHoPalette.DoSon, 31);
            accentCrossRenderer = CreatePart("Seal_InnerStamp", pixelSprite, new Vector2(0.42f, 0.42f), DongHoPalette.TrangDiep, 32);
            SetVisible(false);
        }

        private void Awake()
        {
            SetVisible(false);
        }

        public void TriggerAt(Vector3 worldPosition)
        {
            transform.position = worldPosition;
            transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            transform.localScale = Vector3.one * startScale;
            _timer = durationSeconds;
            _playing = true;
            SetVisible(true);
            SetAlpha(1f);
        }

        private void Update()
        {
            if (!_playing) return;

            _timer -= Time.unscaledDeltaTime;
            if (_timer <= 0f)
            {
                _playing = false;
                SetVisible(false);
                return;
            }

            float progress = 1f - Mathf.Clamp01(_timer / Mathf.Max(0.01f, durationSeconds));
            float scaleT = Mathf.Clamp01(progress * 3.5f);
            float scale = Mathf.Lerp(startScale, peakScale, 1f - (1f - scaleT) * (1f - scaleT));
            transform.localScale = Vector3.one * scale;

            float alpha = progress < 0.55f ? 1f : Mathf.Lerp(1f, 0f, (progress - 0.55f) / 0.45f);
            SetAlpha(alpha);
        }

        private SpriteRenderer CreatePart(string partName, Sprite sprite, Vector2 size, Color color, int sortingOrder)
        {
            var go = new GameObject(partName);
            go.transform.SetParent(transform, false);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            return sr;
        }

        private void SetVisible(bool visible)
        {
            if (outerFrameRenderer != null) outerFrameRenderer.enabled = visible;
            if (innerSealRenderer != null) innerSealRenderer.enabled = visible;
            if (accentCrossRenderer != null) accentCrossRenderer.enabled = visible;
        }

        private void SetAlpha(float alpha)
        {
            ApplyAlpha(outerFrameRenderer, DongHoPalette.DenThan, alpha);
            ApplyAlpha(innerSealRenderer, DongHoPalette.DoSon, alpha);
            ApplyAlpha(accentCrossRenderer, DongHoPalette.TrangDiep, alpha);
        }

        private static void ApplyAlpha(SpriteRenderer sr, Color baseColor, float alpha)
        {
            if (sr == null) return;
            sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
        }
    }
}
