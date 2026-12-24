using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Horizontal parallax layer driven by camera X movement. Zero per-frame GC allocations.
    /// - parallaxFactor: 0 = fixed to world (ground, mid props), 1 = locked to camera (sky).
    /// - loopWidth > 0: endless horizontal repeat for a seamless (tileable) far-background sprite.
    ///   The layer jumps by whole loopWidth steps to stay under the camera, which is invisible because
    ///   the art repeats. The sprite must be at least loopWidth + one screen wide (e.g. SpriteRenderer
    ///   Draw Mode = Tiled, width = 2 * loopWidth + 24 units).
    /// - snapToPixel: rounds the layer to the 1/PPU pixel grid like the Pixel Perfect Camera does,
    ///   so slow layers do not shimmer while walking.
    /// - autoScrollSpeed: units per second the layer drifts on its own (clouds, far boats, river surface).
    ///   Uses game time, so it pauses during hit-stop. Wraps by loopWidth so the offset never grows.
    /// - anchored: the layer sits exactly where it was placed when the camera X equals the layer's own start X
    ///   + anchorOffsetX, instead of "where the camera was at Start". Needed for layers of an area far along a
    ///   long level (a mid-tree layer of an area 300 units in would otherwise drift 0.3 * 300 = 90 units away).
    ///   Relative to the layer itself, so it works the same inside a prefab placed anywhere.
    /// </summary>
    public class ParallaxLayer : MonoBehaviour
    {
        [Tooltip("Camera transform driving parallax. Defaults to Camera.main if left unset.")]
        [SerializeField] private Transform cameraTransform;

        [Tooltip("0 = fixed to world, 1 = locked to camera (very far sky/horizon).")]
        [Range(0f, 1f)] [SerializeField] private float parallaxFactor = 0.25f;

        [Tooltip("World width of one repeat of a seamless background. 0 = no looping.")]
        [Min(0f)] [SerializeField] private float loopWidth;

        [Tooltip("Self drift in units/second (+ = right). Clouds ~0.2, river surface ~0.6. 0 = off.")]
        [SerializeField] private float autoScrollSpeed;

        [Tooltip("Snap the layer to the pixel grid (keep on for pixel art).")]
        [SerializeField] private bool snapToPixel = true;

        [Tooltip("Pixels per unit of the project's art (GDD: 16).")]
        [Min(1f)] [SerializeField] private float pixelsPerUnit = 16f;

        [Tooltip("Place the layer relative to its own position (start X + anchorOffsetX) instead of the camera's start.")]
        [SerializeField] private bool anchored;

        [Tooltip("Camera X, relative to this layer's start X, at which the layer is exactly where it was placed " +
                 "(usually the centre of its area).")]
        [SerializeField] private float anchorOffsetX;

        private Vector3 _initialLayerPosition;
        private float _initialCameraX;
        private bool _initialized;
        private float _scrollOffset;

        public void Configure(Transform cam, float factor, float loopWorldWidth = 0f, float driftSpeed = 0f)
        {
            cameraTransform = cam;
            parallaxFactor = Mathf.Clamp01(factor);
            loopWidth = Mathf.Max(0f, loopWorldWidth);
            autoScrollSpeed = driftSpeed;
        }

        /// <summary>Anchor the layer to its own position: at camera X = start X + offsetX it is where it was placed.</summary>
        public void SetAnchor(float offsetX)
        {
            anchored = true;
            anchorOffsetX = offsetX;
        }

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            if (cameraTransform == null) return;

            _initialLayerPosition = transform.position;
            _initialCameraX = anchored ? _initialLayerPosition.x + anchorOffsetX : cameraTransform.position.x;
            _initialized = true;
        }

        private void LateUpdate()
        {
            if (!_initialized || cameraTransform == null) return;

            float cameraX = cameraTransform.position.x;
            if (autoScrollSpeed != 0f)
            {
                _scrollOffset += autoScrollSpeed * Time.deltaTime;
                if (loopWidth > 0f) _scrollOffset = Mathf.Repeat(_scrollOffset, loopWidth);
            }

            float x = _initialLayerPosition.x + (cameraX - _initialCameraX) * parallaxFactor + _scrollOffset;

            if (loopWidth > 0f)
            {
                // Keep the layer centred under the camera by whole repeats of the seamless art.
                x += Mathf.Round((cameraX - x) / loopWidth) * loopWidth;
            }

            if (snapToPixel)
            {
                x = Mathf.Round(x * pixelsPerUnit) / pixelsPerUnit;
            }

            transform.position = new Vector3(x, _initialLayerPosition.y, _initialLayerPosition.z);
        }
    }
}
