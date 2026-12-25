using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M6-02: a stretch of stage the tide floods. Low water: muddy ground, slow. High water: only what stands above
    /// it can be walked on, and Truong is carried back to the last dry place he stood on.
    /// Shows and sounds the warning before every change.
    /// </summary>
    public class TideZone : MonoBehaviour
    {
        private const float SlowRefreshSeconds = 0.1f;

        [SerializeField] private TideDirector director;
        [SerializeField] private PlayerController player;
        [SerializeField] private float minX;
        [SerializeField] private float maxX;
        [SerializeField] private float groundY;
        [SerializeField] private float highSurfaceY = 1.3f;
        [SerializeField] private bool muddy = true;
        [SerializeField] private Vector2 entryPoint;
        [SerializeField] private TideWater water;
        [Tooltip("Blinks at the coming water level during the warning.")]
        [SerializeField] private SpriteRenderer warnLine;
        [SerializeField] private AudioSource audioSource;
        [Tooltip("Tiếng sóng; a temporary one is made when empty.")]
        [SerializeField] private AudioClip waveClip;

        private AudioClip _madeClip;
        private FighterMotor _motor;
        private HealthComponent _health;
        private Vector2 _lastDry;
        private bool _warned;

        /// <summary>Current height of the water, world units.</summary>
        public float SurfaceY => director == null ? groundY : TideRules.SurfaceY(director.Clock.Level, groundY, highSurfaceY);

        public void Configure(TideDirector tide, PlayerController playerRef, float leftX, float rightX, float ground,
            float highWaterY, bool isMud, Vector2 dryEntry, TideWater waterVisual, SpriteRenderer line, AudioSource source)
        {
            director = tide;
            player = playerRef;
            minX = leftX;
            maxX = rightX;
            groundY = ground;
            highSurfaceY = highWaterY;
            muddy = isMud;
            entryPoint = dryEntry;
            water = waterVisual;
            warnLine = line;
            audioSource = source;
        }

        private void Awake()
        {
            _lastDry = entryPoint;
            if (warnLine != null) warnLine.enabled = false;
            if (director == null || player == null)
            {
                Debug.LogError("[TideZone] Missing tide director or player; run M6StageBuilder again", this);
                enabled = false;
                return;
            }

            _motor = player.GetComponent<FighterMotor>();
            _health = player.GetComponent<HealthComponent>();
            if (waveClip == null && audioSource != null) waveClip = _madeClip = WaveSound.Create(director.Settings.warnSeconds);
        }

        private void OnDisable()
        {
            _warned = false;
            if (warnLine != null) warnLine.enabled = false;
            if (audioSource != null) audioSource.Stop();
        }

        private void OnDestroy()
        {
            if (_madeClip != null) Destroy(_madeClip);
        }

        private void Update()
        {
            if (water != null) water.SetSurface(SurfaceY);
            TickWarning();
            TickPlayer();
        }

        private bool ShowsWarning
        {
            get
            {
                if (director.IsPaused || !director.Clock.IsWarning) return false;
                float x = player.transform.position.x;
                float range = director.Settings.warnRange;
                return x >= minX - range && x <= maxX + range;
            }
        }

        private void TickWarning()
        {
            bool warn = ShowsWarning;
            if (warnLine != null) warnLine.enabled = warn && Mathf.Repeat(Time.time, 0.5f) < 0.3f;
            if (audioSource != null && warn != _warned)
            {
                if (warn) audioSource.PlayOneShot(waveClip, director.Settings.warnVolume);
                else if (director.IsPaused) audioSource.Stop();
            }
            _warned = warn;
        }

        private void TickPlayer()
        {
            if (_health.IsDead) return;

            Vector2 feet = _motor.transform.position;
            bool inside = feet.x > minX && feet.x < maxX;
            if (_motor.IsGrounded && inside && TideRules.IsAlwaysDry(feet.y, highSurfaceY)) _lastDry = feet;
            // Just outside, so he is carried back to the side he came in from.
            else if (_motor.IsGrounded && feet.x <= minX && feet.x > minX - 2f) _lastDry = feet;
            else if (_motor.IsGrounded && feet.x >= maxX && feet.x < maxX + 2f) _lastDry = feet;
            if (!inside) return;

            float surface = SurfaceY;
            if (TideRules.IsSweptAway(feet.y, surface, director.Settings.wadeDepth))
            {
                if (GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling) return;
                // TODO(thiết kế): the docs only say the mud cannot be walked at high water; being carried back costs no HP.
                _motor.TeleportTo(_lastDry);
                M0DebugState.PushFrameLog("[Thủy triều] Nước sâu, sóng đưa Trường về chỗ khô");
                return;
            }

            if (TideRules.IsSlowed(feet.y, surface, groundY, muddy))
            {
                _motor.ApplySlow(_motor.Config != null ? _motor.Config.mudSpeedMultiplier : 0.6f, SlowRefreshSeconds);
            }
        }

        private void OnGUI()
        {
            if (player == null || director == null || !ShowsWarning) return;

            string text = director.Clock.Phase == TidePhase.Low ? "Triều sắp lên" : "Triều sắp xuống";
            float y = Screen.height * 0.16f;
            MiniGameGui.Fill(new Rect(Screen.width * 0.5f - 130f, y - 20f, 260f, 40f), DongHoPalette.XanhCham);
            MiniGameGui.Label(y, $"{text}: {Mathf.CeilToInt(director.Clock.SecondsToChange)}", 22, DongHoPalette.TrangDiep);
        }
    }
}
