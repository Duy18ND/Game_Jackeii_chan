using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Tiny looping frame animation for scenery (bird wings up/down, dragonfly, banner flutter) without an
    /// Animator. Optional straight drift with wrap-around, for birds crossing the sky. Zero GC.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFlipbook : MonoBehaviour
    {
        [Tooltip("Frames in order. Two frames is enough for a wing flap.")]
        [SerializeField] private Sprite[] frames = new Sprite[0];

        [Tooltip("Frames per second. Pixel art scenery reads best at 6-12.")]
        [Range(1f, 30f)] [SerializeField] private float framesPerSecond = 8f;

        [Tooltip("Drift in units/second (0 = stay in place).")]
        [SerializeField] private Vector2 driftVelocity;

        [Tooltip("With drift: when the sprite moves this far from its start (units), it jumps back.")]
        [Min(0f)] [SerializeField] private float wrapDistance = 40f;

        [Tooltip("Which way the art is drawn. With drift the sprite is flipped so it always faces where it moves.")]
        [SerializeField] private bool artFacesRight = true;
        [Tooltip("Start on a random frame so a flock does not flap in sync.")]
        [SerializeField] private bool randomStartFrame = true;

        private SpriteRenderer _renderer;
        private Vector3 _start;
        private float _clock;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _start = transform.position;
            if (randomStartFrame && frames.Length > 0) _clock = Random.value * frames.Length / framesPerSecond;
            // Face the direction of travel: flip when the drift goes against the way the art is drawn.
            if (driftVelocity.x != 0f) _renderer.flipX = (driftVelocity.x < 0f) == artFacesRight;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _clock += dt;
            if (frames.Length > 0)
            {
                int index = (int)(_clock * framesPerSecond) % frames.Length;
                if (_renderer.sprite != frames[index]) _renderer.sprite = frames[index];
            }

            if (driftVelocity == Vector2.zero) return;
            Vector3 p = transform.position + (Vector3)(driftVelocity * dt);
            if (wrapDistance > 0f && (p - _start).sqrMagnitude > wrapDistance * wrapDistance) p = _start;
            transform.position = p;
        }
    }
}
