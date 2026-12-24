using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Area changes as a cut to black (user 23/12/2026: "cuối map khác sẽ đen"): when the player walks over the
    /// split between two areas of an <see cref="AreaCrossfade"/>, the screen fades to black, the backdrop swaps
    /// to the new area, and the screen fades back in. Gameplay keeps running (unscaled time, no pause).
    /// Follows the Player-tagged object, or the camera in art-review scenes with no player.
    /// The black overlay is one SpriteRenderer on the camera, made once. Zero GC per frame.
    /// </summary>
    [RequireComponent(typeof(AreaCrossfade))]
    public class AreaCutTransition : MonoBehaviour
    {
        [Tooltip("Object whose X decides the area. Empty: the Player tag, else the main camera.")]
        [SerializeField] private Transform target;

        [Min(0f)] [SerializeField] private float fadeOutSeconds = 0.25f;
        [Min(0f)] [SerializeField] private float holdSeconds = 0.15f;
        [Min(0f)] [SerializeField] private float fadeInSeconds = 0.3f;

        [Tooltip("The target must be this far past a split before the area changes (no flicker on the line).")]
        [Min(0f)] [SerializeField] private float switchMargin = 0.75f;

        [Tooltip("Sorting order of the black overlay: above everything in the world.")]
        [SerializeField] private int overlaySortingOrder = 32000;

        private AreaCrossfade _crossfade;
        private AreaCutSequence _sequence;
        private SpriteRenderer _overlay;
        private int _shownArea;
        private float _nextTargetSearch;

        private void Awake()
        {
            _crossfade = GetComponent<AreaCrossfade>();
            _sequence = new AreaCutSequence(fadeOutSeconds, holdSeconds, fadeInSeconds);
        }

        private void Start()
        {
            FindTarget();
            _shownArea = target != null ? _crossfade.AreaIndexAt(target.position.x) : 0;
            _crossfade.ForceArea(_shownArea);
            CreateOverlay();
        }

        private void FindTarget()
        {
            if (target != null) return;
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) target = player.transform;
            else if (Camera.main != null) target = Camera.main.transform;
        }

        private void CreateOverlay()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false) { name = "ManDen" };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            var go = new GameObject("ManDen_ChuyenKhu");
            go.transform.SetParent(cam.transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, 1f);
            float h = cam.orthographicSize * 2f + 2f;
            go.transform.localScale = new Vector3(h * 2f + 4f, h, 1f); // wider than any aspect ratio
            _overlay = go.AddComponent<SpriteRenderer>();
            _overlay.sprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            _overlay.sortingOrder = overlaySortingOrder;
            _overlay.color = new Color(0f, 0f, 0f, 0f);
            _overlay.enabled = false;
        }

        private void Update()
        {
            if (target == null)
            {
                if (Time.unscaledTime < _nextTargetSearch) return;
                _nextTargetSearch = Time.unscaledTime + 1f;
                FindTarget();
                if (target == null) return;
            }

            float x = target.position.x;
            int ahead = _crossfade.AreaIndexAt(x + switchMargin);
            int behind = _crossfade.AreaIndexAt(x - switchMargin);
            int wanted = ahead == behind ? ahead : -1;
            int destination = _sequence.IsRunning ? _sequence.PendingArea : _shownArea;
            if (wanted >= 0 && wanted != destination) _sequence.Request(wanted);

            if (!_sequence.IsRunning) return;
            int swap = _sequence.Tick(Time.unscaledDeltaTime);
            if (swap >= 0)
            {
                _shownArea = swap;
                _crossfade.ForceArea(swap);
            }

            if (_overlay == null) return;
            float a = _sequence.Darkness;
            _overlay.enabled = a > 0.001f;
            _overlay.color = new Color(0f, 0f, 0f, a);
        }
    }
}
