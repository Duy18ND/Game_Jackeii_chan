using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Chú Kép Trống: quest giver, then a follower that drums. He has no collider, so he cannot be hurt and never
    /// blocks anyone. Buffs are only applied while this component is enabled.
    /// </summary>
    public class ChuKep : MonoBehaviour
    {
        // TODO(thiết kế): all lines are temporary.
        private const string AskLine = "Chú Kép: Ba cái dùi trống của chú bị cướp mất rồi. Cháu tìm giúp chú nhé! (tạm)";
        private const string ProgressLine = "Chú Kép: Mới được {0}/{1} dùi thôi, cháu ạ. (tạm)";
        private const string JoinLine = "Chú Kép: Đủ dùi rồi! Cháu cứ đi, chú đánh trống theo. (tạm)";

        [SerializeField] private CompanionConfig config;
        [SerializeField] private Transform visual;

        private readonly Collider2D[] _scan = new Collider2D[128];
        private readonly List<EnemyBrain> _enemies = new List<EnemyBrain>(16);
        private readonly AudioClip[] _loops = new AudioClip[4];

        private CompanionSettings _settings;
        private DrumstickQuest _quest;
        private RhythmDirector _director;
        private SaveService _service;
        private AudioSource _audio;
        private DrumRhythm _playing;

        private PlayerController _player;
        private FighterMotor _motor;
        private HealthComponent _health;
        private ComboRunner _combo;
        private InnerEnergy _energy;
        private GrappleSystem _grapple;

        private bool _inTalkRange;
        private bool _wrestlerPresent;
        private float _senseTimer;
        private string _message;
        private float _messageTimer;

        public static ChuKep Active { get; private set; }

        public DrumstickQuest Quest => _quest ??= new DrumstickQuest(Settings.requiredDrumsticks);
        public bool IsFollowing => Quest.IsCompleted;
        public DrumRhythm CurrentRhythm => _director != null ? _director.Current : DrumRhythm.None;

        /// <summary>1 unless Nhịp dồn plays. Read by the grapple system once the integrator wires it.</summary>
        public float GrappleAdvantageMultiplier =>
            isActiveAndEnabled && _director != null ? _director.GrappleAdvantageMultiplier : 1f;

        public float SapNgaBonusSeconds =>
            isActiveAndEnabled && _director != null ? _director.SapNgaBonusSeconds : 0f;

        private CompanionSettings Settings =>
            _settings ??= config != null ? config.settings : new CompanionSettings();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active = null;

        public void Configure(CompanionConfig companionConfig, Transform visualRoot)
        {
            config = companionConfig;
            visual = visualRoot;
        }

        public void CollectStick(string stickId)
        {
            if (!Quest.Collect(stickId)) return;
            Say($"Nhặt được dùi trống ({Quest.Found}/{Quest.Required})");
            if (_service != null && _service.Session != null) Quest.CaptureInto(_service.Session);
        }

        private void Awake()
        {
            _director = new RhythmDirector(Settings);
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.loop = true;
            _audio.spatialBlend = 0f;
        }

        private void OnEnable()
        {
            Active = this;
            Bind(SaveService.Active);
        }

        private void Start()
        {
            Bind(SaveService.Active);
            // A scene loaded without ApplySession still shows the progress of the running session.
            if (_service != null && _service.Session != null) HandleApply(_service.Session);
        }

        private void OnDisable()
        {
            StopDrumming();
            SetPlayer(null);
            Bind(null);
            if (Active == this) Active = null;
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _loops.Length; i++)
            {
                if (_loops[i] != null) Destroy(_loops[i]);
            }
        }

        private void Update()
        {
            if (!ReferenceEquals(_service, SaveService.Active)) Bind(SaveService.Active);
            if (_messageTimer > 0f) _messageTimer -= Time.deltaTime;

            if (_player == null)
            {
                GameObject found = GameObject.FindWithTag("Player");
                if (found != null) SetPlayer(found.GetComponent<PlayerController>());
            }
            if (_player == null) return;

            if (!IsFollowing)
            {
                UpdateTalk();
                return;
            }

            if (_health != null && _health.IsDead)
            {
                StopDrumming();
                return;
            }

            Follow();
            Drum(Time.deltaTime);
        }

        private void UpdateTalk()
        {
            bool near = ((Vector2)(_player.transform.position - transform.position)).sqrMagnitude
                <= Settings.talkRadius * Settings.talkRadius;
            bool arrived = near && !_inTalkRange;
            _inTalkRange = near;
            if (!near) return;

            // TODO(thiết kế): no Interact action exists; walking up to him is the talk.
            if (Quest.TryComplete())
            {
                Say(JoinLine);
                if (_service != null && _service.Session != null) Quest.CaptureInto(_service.Session);
            }
            else if (arrived)
            {
                Say(Quest.Found == 0 ? AskLine : string.Format(ProgressLine, Quest.Found, Quest.Required));
            }
        }

        private void Follow()
        {
            int facing = _motor != null ? _motor.FacingDirection : 1;
            bool grounded = _motor == null || _motor.IsGrounded;
            Vector2 next = CompanionFollowRules.Step(transform.position, _player.transform.position, facing,
                grounded, Time.deltaTime, Settings, out _);
            transform.position = new Vector3(next.x, next.y, transform.position.z);

            if (visual == null) return;
            Vector3 scale = visual.localScale;
            scale.x = Mathf.Abs(scale.x) * (_player.transform.position.x >= next.x ? 1f : -1f);
            visual.localScale = scale;
        }

        private void Drum(float dt)
        {
            if (dt <= 0f) return;

            _senseTimer -= dt;
            if (_senseTimer <= 0f) Sense();

            int count = 0;
            bool hit = false;
            for (int i = 0; i < _enemies.Count; i++)
            {
                EnemyBrain enemy = _enemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled || enemy.IsDefeated) continue;
                count++;
                // TODO(thiết kế): "địch đánh chú" = an enemy swing is live right next to him.
                if (enemy.IsAttackActive && ((Vector2)(enemy.transform.position - transform.position)).sqrMagnitude
                    <= Settings.interruptRadius * Settings.interruptRadius) hit = true;
            }

            if (hit && _director.SilencedSeconds <= 0f)
            {
                _director.Interrupt();
                M0DebugState.PushFrameLog("[Chú Kép] Bị địch đánh, ngừng trống");
            }

            DrumRhythm rhythm = _director.Tick(dt, count, _wrestlerPresent);
            if (_combo != null) _combo.AttackSpeedMultiplier = _director.AttackSpeedMultiplier;
            if (rhythm == DrumRhythm.Lang && _energy != null) _energy.AddFromNhipLang(dt);
            UpdateAudio(rhythm);
        }

        private void Sense()
        {
            _senseTimer = Settings.senseIntervalSeconds;
            _enemies.Clear();
            _wrestlerPresent = false;

            var filter = new ContactFilter2D { useTriggers = true };
            int hits = Physics2D.OverlapCircle(_player.transform.position, Settings.senseRadius, filter, _scan);
            for (int i = 0; i < hits; i++)
            {
                EnemyBrain enemy = _scan[i] != null ? _scan[i].GetComponentInParent<EnemyBrain>() : null;
                if (enemy == null || enemy.IsDefeated || _enemies.Contains(enemy)) continue;
                _enemies.Add(enemy);
                if (enemy.Def != null && enemy.Def.archetype == EnemyArchetype.Vat) _wrestlerPresent = true;
            }
        }

        private void UpdateAudio(DrumRhythm rhythm)
        {
            bool duck = (DrumCueService.Active != null && DrumCueService.Active.ActiveCue != DrumCueType.None)
                || (_grapple != null && _grapple.IsGrappling);
            float target = duck ? Settings.duckedVolume : Settings.loopVolume;
            // Down at once so a cue is never covered, back up gently.
            _audio.volume = target < _audio.volume
                ? target
                : Mathf.MoveTowards(_audio.volume, target, Settings.volumeRecoverPerSecond * Time.unscaledDeltaTime);

            if (rhythm == _playing) return;
            _playing = rhythm;
            _audio.Stop();
            if (rhythm == DrumRhythm.None) return;

            int index = (int)rhythm;
            if (_loops[index] == null) _loops[index] = DrumLoops.Create(rhythm);
            _audio.clip = _loops[index];
            _audio.volume = target;
            _audio.Play();
            M0DebugState.PushFrameLog($"[Chú Kép] {rhythm.ToVietnameseName()}");
        }

        private void StopDrumming()
        {
            _director?.Reset();
            _playing = DrumRhythm.None;
            if (_audio != null) _audio.Stop();
            if (_combo != null) _combo.AttackSpeedMultiplier = 1f;
            _enemies.Clear();
            _senseTimer = 0f;
        }

        private void SetPlayer(PlayerController player)
        {
            if (!ReferenceEquals(_player, null)) _player.OnPlayerRespawned -= HandleRespawn;
            _player = player;
            if (player == null) return;

            player.OnPlayerRespawned += HandleRespawn;
            _motor = player.GetComponent<FighterMotor>();
            _health = player.GetComponent<HealthComponent>();
            _combo = player.GetComponent<ComboRunner>();
            _energy = player.GetComponent<InnerEnergy>();
            _grapple = player.GetComponent<GrappleSystem>();
        }

        private void HandleRespawn() => StopDrumming();

        private void Say(string message)
        {
            _message = message;
            _messageTimer = Settings.dialogueSeconds;
        }

        private void OnGUI()
        {
            if (_messageTimer > 0f) MiniGameGui.Label(Screen.height * 0.78f, _message, 18, DongHoPalette.DenThan);
            if (CurrentRhythm != DrumRhythm.None)
            {
                MiniGameGui.Label(Screen.height - 24f, CurrentRhythm.ToVietnameseName(), 16, DongHoPalette.DoSon);
            }
        }

        private void Bind(SaveService service)
        {
            if (ReferenceEquals(_service, service)) return;

            if (!ReferenceEquals(_service, null))
            {
                _service.OnCapture -= HandleCapture;
                _service.OnApply -= HandleApply;
            }

            _service = service;
            if (ReferenceEquals(_service, null)) return;

            _service.OnCapture += HandleCapture;
            _service.OnApply += HandleApply;
        }

        private void HandleCapture(SaveData data) => Quest.CaptureInto(data);

        private void HandleApply(SaveData data)
        {
            Quest.Reset(data);
            StopDrumming();
            _inTalkRange = false;
        }
    }
}
