using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Renders a clean flat-color debug overlay matching a BoxCollider2D (Hitbox = Do Son, Hurtbox = Xanh La).
    /// Guaranteed to display cleanly in URP 2D without needing legacy GL/OnPostRender hooks.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class DebugBoxOverlay : MonoBehaviour
    {
        [SerializeField] private Sprite pixelSprite;
        [SerializeField] private Color boxColor = new Color(0.71f, 0.27f, 0.16f, 0.45f);
        [SerializeField] private int sortingOrder = 50;
        [SerializeField] private bool hideWhenColliderDisabled = true;

        private BoxCollider2D _collider;
        private SpriteRenderer _renderer;
        private Transform _overlayTransform;

        public void Configure(Sprite sprite, Color color, int order, bool onlyWhenColliderEnabled)
        {
            pixelSprite = sprite;
            boxColor = color;
            sortingOrder = order;
            hideWhenColliderDisabled = onlyWhenColliderEnabled;
        }

        private void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();

            var child = new GameObject("DebugOverlayVisual");
            _overlayTransform = child.transform;
            _overlayTransform.SetParent(transform, false);

            _renderer = child.AddComponent<SpriteRenderer>();
            _renderer.sprite = pixelSprite;
            _renderer.color = boxColor;
            _renderer.sortingOrder = sortingOrder;
            _renderer.enabled = false;
        }

        private void LateUpdate()
        {
            if (_renderer == null || _collider == null) return;

            bool shouldShow = M0DebugState.ShowHitboxes && (!hideWhenColliderDisabled || _collider.enabled);
            _renderer.enabled = shouldShow;
            if (!shouldShow) return;

            _overlayTransform.localPosition = new Vector3(_collider.offset.x, _collider.offset.y, 0f);
            _overlayTransform.localScale = new Vector3(_collider.size.x, _collider.size.y, 1f);
        }
    }
}
