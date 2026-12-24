using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1-02 accessibility icon above a fighter's head for the 4 drum cues (for muted/deaf players, [Chốt]).
    /// Uses distinct Dong Ho shapes + colors so each cue is readable even without color or sound.
    /// </summary>
    public class DrumCueOverheadIcon : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer bgOutline;
        [SerializeField] private SpriteRenderer primaryShape;
        [SerializeField] private SpriteRenderer secondaryShape;

        private DrumCueType _currentCue = DrumCueType.None;
        private float _timer;
        private Vector3 _baseLocalPos;

        public DrumCueType CurrentCue => _currentCue;
        public bool IsShowing => _currentCue != DrumCueType.None && _timer > 0f;

        public void Configure(Sprite pixelSprite, Vector3 localOffset)
        {
            transform.localPosition = localOffset;
            _baseLocalPos = localOffset;

            if (pixelSprite == null) return;
            bgOutline = CreatePart("Cue_Outline", pixelSprite, new Vector2(0.85f, 0.85f), DongHoPalette.DenThan, 34);
            primaryShape = CreatePart("Cue_Primary", pixelSprite, new Vector2(0.68f, 0.68f), DongHoPalette.VangHoaHoe, 35);
            secondaryShape = CreatePart("Cue_Secondary", pixelSprite, new Vector2(0.28f, 0.52f), DongHoPalette.DoSon, 36);
            SetVisible(false);
        }

        private void Awake()
        {
            _baseLocalPos = transform.localPosition;
            SetVisible(false);
        }

        public void ShowCue(DrumCueType cue, float durationSeconds)
        {
            if (cue == DrumCueType.None)
            {
                Hide();
                return;
            }

            _currentCue = cue;
            _timer = Mathf.Max(0.15f, durationSeconds);
            ApplyShapeForCue(cue);
            SetVisible(true);
        }

        public void Hide()
        {
            _currentCue = DrumCueType.None;
            _timer = 0f;
            SetVisible(false);
        }

        private void Update()
        {
            if (_currentCue == DrumCueType.None) return;

            _timer -= Time.unscaledDeltaTime;
            if (_timer <= 0f)
            {
                Hide();
                return;
            }

            // Subtle pulse for SapNga so the urgent timing window pops visually
            float pulse = _currentCue == DrumCueType.SapNga
                ? 1f + 0.18f * Mathf.Sin(Time.unscaledTime * 28f)
                : 1f;
            transform.localScale = Vector3.one * pulse;
            transform.localPosition = _baseLocalPos + new Vector3(0f, Mathf.Sin(Time.unscaledTime * 10f) * 0.04f, 0f);
        }

        private void ApplyShapeForCue(DrumCueType cue)
        {
            if (bgOutline == null || primaryShape == null || secondaryShape == null) return;

            transform.localRotation = Quaternion.identity;
            bgOutline.transform.localRotation = Quaternion.identity;
            primaryShape.transform.localRotation = Quaternion.identity;
            secondaryShape.transform.localRotation = Quaternion.identity;

            switch (cue)
            {
                case DrumCueType.VaoThe:
                    // Double rapid bars (||) in Vàng Hoa Hòe
                    bgOutline.transform.localScale = new Vector3(0.75f, 0.62f, 1f);
                    primaryShape.transform.localPosition = new Vector3(-0.15f, 0f, 0f);
                    primaryShape.transform.localScale = new Vector3(0.18f, 0.46f, 1f);
                    primaryShape.color = DongHoPalette.VangHoaHoe;
                    secondaryShape.transform.localPosition = new Vector3(0.15f, 0f, 0f);
                    secondaryShape.transform.localScale = new Vector3(0.18f, 0.46f, 1f);
                    secondaryShape.color = DongHoPalette.VangHoaHoe;
                    secondaryShape.enabled = true;
                    break;

                case DrumCueType.QuaNguy:
                    // Wide calm horizontal bar (—) in Xanh Lá
                    bgOutline.transform.localScale = new Vector3(0.95f, 0.36f, 1f);
                    primaryShape.transform.localPosition = Vector3.zero;
                    primaryShape.transform.localScale = new Vector3(0.78f, 0.20f, 1f);
                    primaryShape.color = DongHoPalette.XanhLa;
                    secondaryShape.enabled = false;
                    break;

                case DrumCueType.SapNga:
                    // Pulsing urgent diamond (◆) in Đỏ Son + white center dot
                    bgOutline.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
                    bgOutline.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    primaryShape.transform.localPosition = Vector3.zero;
                    primaryShape.transform.localScale = new Vector3(0.56f, 0.56f, 1f);
                    primaryShape.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    primaryShape.color = DongHoPalette.DoSon;
                    secondaryShape.transform.localPosition = Vector3.zero;
                    secondaryShape.transform.localScale = new Vector3(0.22f, 0.22f, 1f);
                    secondaryShape.color = DongHoPalette.TrangDiep;
                    secondaryShape.enabled = true;
                    break;

                case DrumCueType.PhanThangBai:
                    // Bold vermilion & gold stamp square (■)
                    bgOutline.transform.localScale = new Vector3(0.86f, 0.86f, 1f);
                    primaryShape.transform.localPosition = Vector3.zero;
                    primaryShape.transform.localScale = new Vector3(0.68f, 0.68f, 1f);
                    primaryShape.color = DongHoPalette.DoSon;
                    secondaryShape.transform.localPosition = Vector3.zero;
                    secondaryShape.transform.localScale = new Vector3(0.34f, 0.34f, 1f);
                    secondaryShape.color = DongHoPalette.VangHoaHoe;
                    secondaryShape.enabled = true;
                    break;
            }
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
            if (bgOutline != null) bgOutline.enabled = visible;
            if (primaryShape != null) primaryShape.enabled = visible;
            if (secondaryShape != null) secondaryShape.enabled = visible && _currentCue != DrumCueType.QuaNguy;
        }
    }
}
