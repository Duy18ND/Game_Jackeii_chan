using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M5-03: Thủy Xà. Phase 1: chain attacks from his own boat; a parried straight chain drags him next to Truong.
    /// Phase 2: he stands on Truong's boat and tilts it, and pulls whoever is on his side into the water.
    /// ThuyXaArenaSection starts, restarts and ends the fight.
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(BossPhaseController))]
    public class ThuyXaBrain : MonoBehaviour, IGrappleTarget, IHitReactionModifier, IGrappleThrowOutcome, IBoatPassenger
    {
        private const float KneelHeightScale = 0.55f;

        [SerializeField] private ThuyXaConfig config;
        [SerializeField] private PlayerController player;
        [SerializeField] private BoatRow2D water;
        [SerializeField] private RockingBoat2D truongBoat;
        [SerializeField] private RockingBoat2D ownBoat;
        [SerializeField] private Hitbox2D hitbox;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer telegraph;
        [SerializeField] private SpriteRenderer chainVisual;

        private readonly ChainAttackPicker _picker = new ChainAttackPicker(n => UnityEngine.Random.Range(0, n));

        private FighterMotor _motor;
        private HealthComponent _health;
        private BossPhaseController _phases;
        private FighterMotor _playerMotor;
        private HealthComponent _playerHealth;
        private Collider2D _hurtbox;

        private ThuyXaState _state = ThuyXaState.Dormant;
        private ThuyXaFlight _flight;
        private Vector2 _flightFrom;
        private Vector2 _flightTo;
        private float _flightSeconds;
        private float _homeX;
        private ChainAttackKind _attackKind;
        private AttackDef _attack;
        private float _stateTimer;
        private float _lostStanceTimer;
        private float _parryStaggerSeconds;
        private bool _touchedTruong;
        private bool _onTruongBoat;
        private GrappleThrowOutcome _throwOutcome = GrappleThrowOutcome.NotFinished;
        private Vector3 _standingScale = Vector3.one;

        public ThuyXaConfig Config => config;
        public ThuyXaState State => _state;
        public bool IsPhase2 { get; private set; }

        public bool IsFighting => _state != ThuyXaState.Dormant && _state != ThuyXaState.Kneeling && _state != ThuyXaState.Dead;

        /// <summary>Raised once when he loses. Arg: true when thrown (spared), false when knocked out.</summary>
        public event Action<bool> OnDefeated;

        // IGrappleTarget
        public Transform Transform => transform;
        public HealthComponent Health => _health;
        public float BodyHalfWidth => _motor != null && _motor.Config != null ? _motor.Config.standingWidth * 0.5f : 0.5f;
        public bool IsAttackActive => ThuyXaRules.IsAttackActive(_state);
        /// <summary>"Mất thế" only: a missed attack gives no +30% advantage (SPEC_M2 §1.2).</summary>
        public bool IsStaggered => _lostStanceTimer > 0f && ThuyXaRules.IsOpen(_state);
        public bool CanBeGrappled => ThuyXaRules.IsOpen(_state) && _health != null && !_health.IsDead && _motor.IsGrounded;

        // IHitReactionModifier
        public bool IgnoresHits => ThuyXaRules.IgnoresHits(_state);

        // IBoatPassenger
        /// <summary>
        /// Chốt: he makes the boat rock in phase 2. Dragged over in phase 1 he weighs nothing, so parrying near the
        /// edge does not throw Truong into the water as a reward.
        /// </summary>
        public float BoatWeight
        {
            get
            {
                if (!IsFighting) return 0f;
                if (!_onTruongBoat) return 1f;
                return IsPhase2 ? config.boatWeight : 0f;
            }
        }

        public void Configure(ThuyXaConfig bossConfig, PlayerController target, BoatRow2D boatWater, RockingBoat2D boatOfTruong,
            RockingBoat2D bossBoat, Hitbox2D hitboxRef, Transform visual, SpriteRenderer telegraphIcon, SpriteRenderer chain)
        {
            config = bossConfig;
            player = target;
            water = boatWater;
            truongBoat = boatOfTruong;
            ownBoat = bossBoat;
            hitbox = hitboxRef;
            visualRoot = visual;
            telegraph = telegraphIcon;
            chainVisual = chain;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            _phases = GetComponent<BossPhaseController>();
            var hurtbox = GetComponentInChildren<Hurtbox2D>();
            if (hurtbox != null) _hurtbox = hurtbox.GetComponent<Collider2D>();
            if (player != null)
            {
                _playerHealth = player.GetComponent<HealthComponent>();
                _playerMotor = player.GetComponent<FighterMotor>();
            }
            if (visualRoot != null)
            {
                Vector3 scale = visualRoot.localScale;
                _standingScale = new Vector3(Mathf.Abs(scale.x), scale.y, scale.z);
            }
            BossTelegraph.Hide(telegraph);

            if (config == null || player == null || water == null || truongBoat == null || ownBoat == null)
            {
                Debug.LogError("[ThuyXaBrain] Missing config, player or boats; run M5BossBuilder again", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _health.OnDamaged += HandleDamaged;
            _health.OnDied += HandleDied;
            _health.OnStaggered += HandleStaggered;
            if (_playerHealth == null) return;
            _playerHealth.OnDamaged += HandleTruongTouched;
            _playerHealth.OnParried += HandleTruongParried;
        }

        private void OnDisable()
        {
            StopFight();
            _health.OnDamaged -= HandleDamaged;
            _health.OnDied -= HandleDied;
            _health.OnStaggered -= HandleStaggered;
            if (_playerHealth == null) return;
            _playerHealth.OnDamaged -= HandleTruongTouched;
            _playerHealth.OnParried -= HandleTruongParried;
        }

        // --- Called by ThuyXaArenaSection ---

        /// <summary>New fight: phase 1 on his own boat, full HP.</summary>
        public void BeginFight(float homeX)
        {
            StopFight();
            _phases.ResetEncounter();
            StandUpAtHome(homeX);
            _picker.Reset(withPull: false);
            EnterRest();
        }

        /// <summary>After Truong dies: back to the start of the current phase (SPEC_M2 §1.4).</summary>
        public void RestartCurrentPhase(float homeX)
        {
            StopFight();
            _phases.RestartCurrentPhase();
            StandUpAtHome(homeX);
            _picker.Reset(withPull: false);
            if (_phases.PhaseIndex >= 1) EnterPhase2(); // shows the jump onto Truong's boat again
            else EnterRest();
        }

        /// <summary>Freezes him with every hitbox, icon, jump and grapple switched off. A lost fight stays lost.</summary>
        public void StopFight()
        {
            ReleaseTruong();
            CancelAttack();
            _motor.enabled = true;
            if (_state != ThuyXaState.Kneeling && _state != ThuyXaState.Dead) _state = ThuyXaState.Dormant;
        }

        private void StandUpAtHome(float homeX)
        {
            _homeX = homeX;
            _state = ThuyXaState.Dormant;
            IsPhase2 = false;
            _lostStanceTimer = 0f;
            _throwOutcome = GrappleThrowOutcome.NotFinished;
            if (_hurtbox != null) _hurtbox.enabled = true;
            if (chainVisual != null) chainVisual.enabled = true;
            _motor.ClearSlow();
            LandOn(ownBoat, homeX);
            FaceTruong();
            SetPose(1f, 0f);
        }

        // --- IHitReactionModifier (SPEC_M2 §1.3) ---

        public HitReaction ModifyHitReaction(in HitInfo hit, HitReaction normal)
        {
            return EliteRules.ResolvePoise(normal, IsHeavy(hit), ThuyXaRules.IsOpen(_state), _stateTimer,
                IsAttackActive, config.heavyFlinchSeconds);
        }

        private static bool IsHeavy(in HitInfo hit) => hit.Attack.isHeavy || hit.Attack.breaksGuard;

        // --- IGrappleThrowOutcome (SPEC_M2 §1.2) ---

        public GrappleThrowOutcome ResolveThrowOutcome()
        {
            // TODO(thiết kế): no throw threshold is given for Thủy Xà; 25% as for Gã Đầu Lĩnh.
            _throwOutcome = ThuyXaRules.ResolveThrow(_health.CurrentHealth, _health.MaxHealth, config.finishRatio);
            return _throwOutcome;
        }

        // --- IGrappleTarget ---

        public void OnGrappleEntered(Transform grappler)
        {
            CancelAttack();
            _state = ThuyXaState.Grappled;
            _lostStanceTimer = 0f;
            _motor.SetFacingDirection(grappler.position.x >= transform.position.x ? 1 : -1);
            Hold();
        }

        public void OnGrappleLostThrownByPlayer(int throwDirection)
        {
            if (_state != ThuyXaState.Grappled) return;
            CancelAttack();
            Hold();
            int direction = throwDirection >= 0 ? 1 : -1;

            if (_throwOutcome == GrappleThrowOutcome.NotFinished)
            {
                _state = ThuyXaState.KnockedDown;
                _stateTimer = config.knockdownSeconds;
                SetPose(1f, 90f);
                _health.ApplyDirectDamage(EliteRules.ClampThrowDamage(_health.CurrentHealth, config.throwDamage),
                    direction * config.thrownKnockbackSpeed, 0f, false);
                return;
            }

            _state = ThuyXaState.Kneeling;
            if (_hurtbox != null) _hurtbox.enabled = false;
            _motor.ApplyKnockback(direction * config.thrownKnockbackSpeed);
            SetPose(KneelHeightScale, 0f);
            Lose(spared: true);
        }

        public void OnGrappleWonAgainstPlayer(int pushDirection)
        {
            if (_state == ThuyXaState.Grappled) ReturnToPost();
        }

        public void OnGrappleReleased(bool staggerEnemy, float staggerSeconds, int pushDirection)
        {
            if (_state != ThuyXaState.Grappled) return;
            ReturnToPost();
        }

        // --- Hit reactions ---

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parried)
        {
            // Only a heavy hit breaks a wind-up; the flinch itself comes from ModifyHitReaction.
            bool windingUp = _state == ThuyXaState.Startup || _state == ThuyXaState.PullWarning;
            if (windingUp && IsHeavy(hit)) EnterRest();
        }

        private void HandleStaggered(float seconds)
        {
            if (!ThuyXaRules.CanBeInterrupted(_state)) return;
            _lostStanceTimer = Mathf.Max(_lostStanceTimer, seconds);
            _parryStaggerSeconds = seconds;
            // Already open: keep the current opening unless losing his stance lasts longer.
            if (ThuyXaRules.IsOpen(_state) && _stateTimer >= seconds) return;
            EnterOpening(ThuyXaState.LostStance, Mathf.Max(seconds, config.parryOpenSeconds));
        }

        private void HandleTruongTouched(HitInfo hit, int finalDamage, bool guarded, bool parried)
        {
            if (hit.Attacker == gameObject) _touchedTruong = true;
        }

        /// <summary>Comes right after HandleStaggered for the same parry.</summary>
        private void HandleTruongParried(HitInfo hit)
        {
            if (hit.Attacker != gameObject || IsPhase2 || _state != ThuyXaState.LostStance || _onTruongBoat) return;

            float bodyDistance = BodyHalfWidth * 2f + config.pulledGap;
            float x = ThuyXaRules.PulledX(player.transform.position.x, transform.position.x, bodyDistance,
                truongBoat.MinX + BodyHalfWidth, truongBoat.MaxX - BodyHalfWidth);
            M0DebugState.PushFrameLog("[Thủy Xà] Xích quấn tay Trường -> bị kéo ngược lại!");
            Fly(ThuyXaFlight.PulledToTruong, new Vector2(x, truongBoat.DeckY), config.pulledFlightSeconds);
        }

        private void HandleDied()
        {
            if (_state == ThuyXaState.Dead) return;
            ReleaseTruong();
            CancelAttack();
            _state = ThuyXaState.Dead;
            if (_hurtbox != null) _hurtbox.enabled = false;
            Hold();
            SetPose(1f, 90f);
            Lose(spared: false);
        }

        private void Lose(bool spared)
        {
            if (chainVisual != null) chainVisual.enabled = false; // the arena leaves the xích as a pickup instead
            M0DebugState.PushFrameLog(spared ? "[Thủy Xà] Quỳ chịu thua" : "[Thủy Xà] Bị đánh gục");
            OnDefeated?.Invoke(spared);
        }

        // --- Update ---

        private void Update()
        {
            if (!IsFighting) return;
            float dt = Time.deltaTime;

            if (_state == ThuyXaState.Grappled) return;
            if (_state == ThuyXaState.Flying)
            {
                TickFlight(dt);
                return;
            }

            if (_lostStanceTimer > 0f) _lostStanceTimer -= dt;
            Hold(); // he only ever moves by jumping
            if (!IsPhase2 && _phases.PhaseIndex >= 1 && ThuyXaRules.CanBeInterrupted(_state))
            {
                EnterPhase2();
                return;
            }

            // A heavy hit freezes the recovery for its flinch; openings and wind-ups keep running.
            if ((_state == ThuyXaState.Recovery || _state == ThuyXaState.Rest) && _health.IsInHitstun) return;

            _stateTimer -= dt;
            if (_state == ThuyXaState.PullActive && TryPullTruong()) return;
            if (_stateTimer <= 0f) FinishState();
        }

        private void FinishState()
        {
            switch (_state)
            {
                case ThuyXaState.Rest:
                    TryStartAttack();
                    break;
                case ThuyXaState.Startup:
                    EnterActive();
                    break;
                case ThuyXaState.Active:
                    CancelAttack();
                    // On his own boat nobody can use the opening, so he just recovers.
                    if (IsPhase2 && !_touchedTruong) EnterOpening(ThuyXaState.Missed, config.missOpenSeconds);
                    else EnterRecovery(_attack.RecoverySeconds);
                    break;
                case ThuyXaState.PullWarning:
                    BossTelegraph.Hide(telegraph);
                    _state = ThuyXaState.PullActive;
                    _stateTimer = config.pullActiveSeconds;
                    break;
                case ThuyXaState.PullActive:
                    EnterOpening(ThuyXaState.Missed, config.missOpenSeconds);
                    break;
                default: // Recovery, openings and the knock-down
                    ReturnToPost();
                    break;
            }
        }

        // --- Attacks ---

        private void EnterRest()
        {
            CancelAttack();
            SetPose(1f, 0f);
            _lostStanceTimer = 0f;
            _state = ThuyXaState.Rest;
            _stateTimer = config.restBetweenAttacksSeconds;
            Hold();
        }

        private void TryStartAttack()
        {
            if (_playerHealth.IsDead) return;
            FaceTruong();
            _attackKind = _picker.Next();
            _touchedTruong = false;

            if (_attackKind == ChainAttackKind.KeoXuongNuoc)
            {
                _state = ThuyXaState.PullWarning;
                _stateTimer = GrappleCalculator.GetEnemyGrabWarningSeconds(M0DebugState.CurrentDifficultySettings);
                BossTelegraph.ShowAttack(telegraph, AttackHeight.Nam);
                if (DrumCueService.Active != null) DrumCueService.Active.TriggerCue(DrumCueType.VaoThe, transform, _stateTimer);
                return;
            }

            _attack = config.GetAttack(_attackKind);
            if (_attack == null)
            {
                Debug.LogError($"[ThuyXaBrain] ThuyXaConfig has no AttackDef for {_attackKind}", this);
                EnterRest();
                return;
            }
            _state = ThuyXaState.Startup;
            _stateTimer = _attack.StartupSeconds;
            BossTelegraph.ShowAttack(telegraph, _attack.height);
        }

        private void EnterActive()
        {
            BossTelegraph.Hide(telegraph);
            _state = ThuyXaState.Active;
            _stateTimer = _attack.ActiveSeconds;
            // Last: a parry inside Activate already changes the state.
            if (hitbox != null) hitbox.Activate(_attack, gameObject, _motor.FacingDirection, isFromEnemy: true);
        }

        private void EnterRecovery(float seconds)
        {
            _state = ThuyXaState.Recovery;
            _stateTimer = seconds;
        }

        /// <summary>
        /// TODO(thiết kế): concept says the wrong side means being pulled into the water, so there is no wrestling
        /// escape once caught; the drum warning, a jump, a crouch or the other side are the ways out.
        /// </summary>
        private bool TryPullTruong()
        {
            bool wrongSide = ThuyXaRules.IsOnWrongSide(player.transform.position.x, transform.position.x,
                truongBoat.CenterX, config.safeHalfWidth);
            if (_playerHealth.IsDead || !ThuyXaRules.PullCatches(wrongSide, _playerMotor.IsGrounded, _playerMotor.IsCrouching,
                    _playerHealth.IsInvulnerable))
            {
                return false;
            }

            M0DebugState.PushFrameLog("[Thủy Xà] Trường đứng sai bên -> bị kéo xuống nước!");
            CancelAttack();
            EnterRecovery(config.pullRecoverySeconds);
            water.DropIntoWater(_playerMotor);
            return true;
        }

        private void EnterOpening(ThuyXaState state, float seconds)
        {
            CancelAttack();
            _state = state;
            _stateTimer = seconds;
            Hold();
            SetPose(1f, 0f);
            BossTelegraph.ShowOpening(telegraph);
        }

        // --- Moving between boats ---

        private void EnterPhase2()
        {
            IsPhase2 = true;
            _picker.Reset(withPull: true);
            FlyToPerch();
        }

        /// <summary>Back to where this phase is fought from, then the next attack.</summary>
        private void ReturnToPost()
        {
            if (!IsPhase2 && _phases.PhaseIndex >= 1)
            {
                EnterPhase2();
                return;
            }

            if (!IsPhase2)
            {
                if (_onTruongBoat) Fly(ThuyXaFlight.BackToOwnBoat, new Vector2(_homeX, ownBoat.DeckY), config.leapSeconds);
                else EnterRest();
                return;
            }

            float perch = truongBoat.HalfWidth * config.perchFraction;
            float distance = Mathf.Abs(Mathf.Abs(transform.position.x - truongBoat.CenterX) - perch);
            if (distance > config.perchTolerance) FlyToPerch();
            else EnterRest();
        }

        private void FlyToPerch()
        {
            float x = ThuyXaRules.PerchX(truongBoat.CenterX, truongBoat.HalfWidth, config.perchFraction, player.transform.position.x);
            Fly(ThuyXaFlight.ToPerch, new Vector2(x, truongBoat.DeckY), config.leapSeconds);
        }

        private void Fly(ThuyXaFlight flight, Vector2 destination, float seconds)
        {
            CancelAttack();
            SetPose(1f, 0f);
            _lostStanceTimer = 0f;
            _state = ThuyXaState.Flying;
            _flight = flight;
            _flightFrom = transform.position;
            _flightTo = destination;
            _flightSeconds = Mathf.Max(0.05f, seconds);
            _stateTimer = _flightSeconds;
            _motor.enabled = false; // no gravity and no walls until he lands
        }

        private void TickFlight(float dt)
        {
            _stateTimer -= dt;
            float t = Mathf.Clamp01(1f - _stateTimer / _flightSeconds);
            Vector2 position = Vector2.Lerp(_flightFrom, _flightTo, t);
            position.y += 4f * t * (1f - t) * config.leapHeight;
            _motor.TeleportTo(position);
            if (t < 1f) return;

            LandOn(_flight == ThuyXaFlight.BackToOwnBoat ? ownBoat : truongBoat, _flightTo.x);
            FaceTruong();
            if (_flight != ThuyXaFlight.PulledToTruong)
            {
                EnterRest();
                return;
            }
            EnterOpening(ThuyXaState.Pulled, config.pulledSeconds);
            _lostStanceTimer = _parryStaggerSeconds;
        }

        private void LandOn(RockingBoat2D boat, float x)
        {
            _onTruongBoat = boat == truongBoat;
            _motor.enabled = true;
            boat.Confine(_motor);
            _motor.TeleportTo(new Vector2(x, boat.DeckY));
        }

        // --- Shared clean-up ---

        /// <summary>Switches off everything an attack may have left on, whatever interrupted it.</summary>
        private void CancelAttack()
        {
            if (hitbox != null) hitbox.Deactivate();
            BossTelegraph.Hide(telegraph);
            if (DrumCueService.Active != null) DrumCueService.Active.CancelCue(transform);
        }

        /// <summary>Ends a grapple he is part of so Truong is not left locked in it.</summary>
        private void ReleaseTruong()
        {
            if (_state != ThuyXaState.Grappled) return;
            _state = ThuyXaState.Dormant; // the grapple callbacks below must not restart him
            GrappleSystem grapple = GrappleSystem.Active;
            if (grapple != null && ReferenceEquals(grapple.ActiveTarget, this)) grapple.CancelGrapple(staggerEnemy: false);
        }

        private void FaceTruong()
        {
            _motor.SetFacingDirection(player.transform.position.x >= transform.position.x ? 1 : -1);
        }

        private void Hold()
        {
            _motor.SetHorizontalInput(0f);
            _motor.SetMovementLocked(true);
        }

        private void SetPose(float heightScale, float angle)
        {
            if (visualRoot == null) return;
            visualRoot.localScale = new Vector3(_standingScale.x * _motor.FacingDirection, _standingScale.y * heightScale, _standingScale.z);
            visualRoot.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
