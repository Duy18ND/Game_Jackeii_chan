using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace HacHo
{
    /// <summary>
    /// Horizontal side-scrolling camera controller with PixelPerfectCamera pixel rounding
    /// and section bounds locking (ready for ArenaSection in M0 Step 9).
    /// </summary>
    public class StageCameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private float fixedY = 4.25f;
        [SerializeField] private float horizontalOffset = 2.0f;
        [SerializeField] private float smoothTime = 0.12f;

        [Header("Stage Bounds (Camera Center X)")]
        [SerializeField] private float stageMinX = 2.0f;
        [SerializeField] private float stageMaxX = 98.0f;

        private PixelPerfectCamera _pixelPerfect;
        private float _baseX;
        private bool _hasBaseX;
        private float _currentVelocityX;
        private bool _isLocked;
        private float _lockMinX;
        private float _lockMaxX;

        // Screen shake (M0-08). Timed in unscaled time so it still plays during hit-stop.
        private float _shakeIntensity;
        private float _shakeDuration;
        private float _shakeEndUnscaled;

        /// <summary>The camera currently driving the stage view (last enabled one).</summary>
        public static StageCameraController Active { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active = null;

        private void Awake()
        {
            _pixelPerfect = GetComponent<PixelPerfectCamera>();
        }

        private void OnEnable() => Active = this;

        private void OnDisable()
        {
            if (Active == this) Active = null;
        }

        /// <summary>
        /// Shake the camera by up to <paramref name="intensity"/> world units, fading out over
        /// <paramref name="duration"/> seconds. A weaker shake never cuts a stronger one short.
        /// </summary>
        public void Shake(float intensity, float duration)
        {
            if (intensity <= 0f || duration <= 0f) return;

            float now = Time.unscaledTime;
            float remaining = Mathf.Max(0f, _shakeEndUnscaled - now);
            float currentStrength = _shakeDuration > 0f ? _shakeIntensity * (remaining / _shakeDuration) : 0f;
            if (intensity < currentStrength) return;

            _shakeIntensity = intensity;
            _shakeDuration = duration;
            _shakeEndUnscaled = now + duration;
        }

        private Vector2 CurrentShakeOffset()
        {
            float remaining = _shakeEndUnscaled - Time.unscaledTime;
            if (remaining <= 0f || _shakeDuration <= 0f) return Vector2.zero;

            float strength = _shakeIntensity * (remaining / _shakeDuration);
            return Random.insideUnitCircle * strength;
        }

        public void Configure(Transform followTarget, float yPos, float minX, float maxX)
        {
            target = followTarget;
            fixedY = yPos;
            stageMinX = minX;
            stageMaxX = maxX;
        }

        public void LockBounds(float minX, float maxX)
        {
            _isLocked = true;
            _lockMinX = minX;
            _lockMaxX = maxX;
        }

        public void UnlockBounds()
        {
            _isLocked = false;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float minX = _isLocked ? _lockMinX : stageMinX;
            float maxX = _isLocked ? _lockMaxX : stageMaxX;

            float desiredX = Mathf.Clamp(target.position.x + horizontalOffset, minX, maxX);
            if (!_hasBaseX)
            {
                _baseX = transform.position.x;
                _hasBaseX = true;
            }

            // Smooth on the un-shaken base position so shake never feeds back into the follow.
            // SmoothDamp with deltaTime 0 (hit-stop freeze) can divide 0/0 into NaN: hold position instead.
            float nextX = Time.deltaTime > 0f
                ? Mathf.SmoothDamp(_baseX, desiredX, ref _currentVelocityX, smoothTime)
                : _baseX;
            _baseX = nextX;

            // Screen shake (M0-08), applied on top of the un-shaken follow position.
            Vector2 shake = CurrentShakeOffset();

            Vector3 nextPos = new Vector3(nextX + shake.x, fixedY + shake.y, transform.position.z);
            if (_pixelPerfect != null)
            {
                nextPos = _pixelPerfect.RoundToPixel(nextPos);
                nextPos.z = transform.position.z;
            }

            transform.position = nextPos;
        }
    }
}
