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

        [Header("M4-05: woodcut seal strip (replaces the three squares when set)")]
        [SerializeField] private Sprite[] sealFrames;
        [SerializeField] private float sealScale = 0.7f;
        [SerializeField, Range(0f, 1f)] private float reducedFlashingAlpha = 0.7f;

        private SpriteRenderer _sealRenderer;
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
            EnsureSealRenderer();
            SetVisible(false);
        }

        /// <summary>M4-05: use the carved seal sprite strip instead of the placeholder squares.</summary>
        public void SetSealFrames(Sprite[] frames)
        {
            sealFrames = frames;
            if (!Application.isPlaying) return;
            EnsureSealRenderer();
            SetVisible(_playing);
        }

        private bool UsesSeal => _sealRenderer != null && sealFrames != null && sealFrames.Length > 0;

        private void EnsureSealRenderer()
        {
            if (_sealRenderer != null || sealFrames == null || sealFrames.Length == 0) return;
            _sealRenderer = CreatePart("Seal_Woodcut", sealFrames[0], Vector2.one, Color.white, 32);
            _sealRenderer.enabled = false;
        }

        private void AnimateSeal(float progress)
        {
            bool calm = VfxPlayer.Active != null ? VfxPlayer.Active.ReducedFlashing : VfxSettings.ReducedFlashing;
            int index = Mathf.Min(sealFrames.Length - 1, (int)(progress * sealFrames.Length));
            _sealRenderer.sprite = sealFrames[calm ? Mathf.Min(1, sealFrames.Length - 1) : index];
            transform.localRotation = Quaternion.identity;
            // Stamped down: starts large and settles.
            float press = Mathf.Clamp01(progress * 6f);
            transform.localScale = Vector3.one * (sealScale * (calm ? 1f : Mathf.Lerp(1.35f, 1f, press)));
            float alpha = progress < 0.6f ? 1f : Mathf.Lerp(1f, 0f, (progress - 0.6f) / 0.4f);
            _sealRenderer.color = new Color(1f, 1f, 1f, alpha * (calm ? reducedFlashingAlpha : 1f));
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
            if (UsesSeal) AnimateSeal(0f);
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
            if (UsesSeal)
            {
                AnimateSeal(progress);
                return;
            }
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
            bool squares = visible && !UsesSeal;
            if (outerFrameRenderer != null) outerFrameRenderer.enabled = squares;
            if (innerSealRenderer != null) innerSealRenderer.enabled = squares;
            if (accentCrossRenderer != null) accentCrossRenderer.enabled = squares;
            if (_sealRenderer != null) _sealRenderer.enabled = visible && UsesSeal;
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
