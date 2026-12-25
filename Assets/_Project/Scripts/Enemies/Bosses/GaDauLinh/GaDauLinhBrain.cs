using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M2-04: Gã Đầu Lĩnh (SPEC_M2 §2). Phase 1: rounds of three staff attacks, then a breath. Phase 2: the same
    /// plus Lính Bóng called in. Under 25% HP: staff thrown away, only drum-announced grabs.
    /// BossArenaSection starts, restarts and ends the fight.
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(BossPhaseController))]
    public class GaDauLinhBrain : MonoBehaviour, IGrappleTarget, IHitReactionModifier, IGrappleThrowOutcome
    {
        private const float KneelHeightScale = 0.55f;

        [SerializeField] private GaDauLinhConfig config;
        [SerializeField] private PlayerController player;
        [SerializeField] private BossMinionSquad squad;
        [SerializeField] private Hitbox2D hitbox;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer telegraph;
        [SerializeField] private SpriteRenderer staffVisual;

        private readonly StaffAttackPicker _picker = new StaffAttackPicker(n => UnityEngine.Random.Range(0, n));
        private readonly MinionWaveTimer _waves = new MinionWaveTimer();
        private readonly MinionAttackGate _minionGate = new MinionAttackGate();

        private FighterMotor _motor;
        private HealthComponent _health;
        private BossPhaseController _phases;
        private HealthComponent _playerHealth;
        private Collider2D _hurtbox;

        private GaDauLinhState _state = GaDauLinhState.Dormant;
        private StaffAttackKind _attackKind;
        private AttackDef _attack;
        private float _stateTimer;
        private float _restTimer;
        private float _lostStanceTimer;
        private GrappleThrowOutcome _throwOutcome = GrappleThrowOutcome.NotFinished;
        private Vector3 _standingScale = Vector3.one;
        private Vector3 _staffPosition;
        private Vector3 _staffScale = Vector3.one;

        public GaDauLinhConfig Config => config;
        public GaDauLinhState State => _state;
        public GaDauLinhStage Stage { get; private set; }

        public bool IsFighting => _state != GaDauLinhState.Dormant && _state != GaDauLinhState.Kneeling
            && _state != GaDauLinhState.Dead;

        /// <summary>Raised once when he loses. Arg: true when thrown (spared), false when knocked out.</summary>
        public event Action<bool> OnDefeated;

        // IGrappleTarget
        public Transform Transform => transform;
        public HealthComponent Health => _health;
        public float BodyHalfWidth => _motor != null && _motor.Config != null ? _motor.Config.standingWidth * 0.5f : 0.5f;
        public bool IsAttackActive => GaDauLinhRules.IsAttackActive(_state);
        /// <summary>"Mất thế" only: breathing and a missed grab give no +30% advantage (SPEC_M2 §1.2).</summary>
        public bool IsStaggered => _lostStanceTimer > 0f && GaDauLinhRules.IsOpen(_state);
        public bool CanBeGrappled => GaDauLinhRules.IsOpen(_state) && _health != null && !_health.IsDead && _motor.IsGrounded;

        // IHitReactionModifier
        public bool IgnoresHits => GaDauLinhRules.IgnoresHits(_state);

        private bool HoldsStaff => Stage != GaDauLinhStage.StaffThrown;

        public void Configure(GaDauLinhConfig bossConfig, PlayerController target, BossMinionSquad minionSquad,
            Hitbox2D hitboxRef, Transform visual, SpriteRenderer telegraphIcon, SpriteRenderer staff)
        {
            config = bossConfig;
            player = target;
            squad = minionSquad;
            hitbox = hitboxRef;
            visualRoot = visual;
            telegraph = telegraphIcon;
            staffVisual = staff;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            _phases = GetComponent<BossPhaseController>();
            var hurtbox = GetComponentInChildren<Hurtbox2D>();
            if (hurtbox != null) _hurtbox = hurtbox.GetComponent<Collider2D>();
            if (player != null) _playerHealth = player.GetComponent<HealthComponent>();
            if (visualRoot != null)
            {
                Vector3 scale = visualRoot.localScale;
                _standingScale = new Vector3(Mathf.Abs(scale.x), scale.y, scale.z);
            }
            if (staffVisual != null)
            {
                _staffPosition = staffVisual.transform.localPosition;
                _staffScale = staffVisual.transform.localScale;
            }
            BossTelegraph.Hide(telegraph);

            if (config == null || player == null)
            {
                Debug.LogError("[GaDauLinhBrain] Missing config or player; run M2BossBuilder again", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _health.OnDamaged += HandleDamaged;
            _health.OnDied += HandleDied;
            _health.OnStaggered += HandleStaggered;
        }

        private void OnDisable()
        {
            StopFight();
            _health.OnDamaged -= HandleDamaged;
            _health.OnDied -= HandleDied;
            _health.OnStaggered -= HandleStaggered;
        }

        // --- Called by BossArenaSection ---

        /// <summary>New fight: phase 1, full HP.</summary>
        public void BeginFight(Vector2 spawnPosition)
        {
            StopFight();
            _phases.ResetEncounter();
            StandUpAt(spawnPosition);
            EnterApproach(config.restBetweenAttacksSeconds);
        }

        /// <summary>After Truong dies: back to the start of the current phase, staff in hand (SPEC_M2 §1.4).</summary>
        public void RestartCurrentPhase(Vector2 spawnPosition)
        {
            StopFight();
            _phases.RestartCurrentPhase();
            StandUpAt(spawnPosition);
            Stage = GaDauLinhRules.StageAtPhaseStart(_phases.PhaseIndex);
            if (Stage == GaDauLinhStage.Phase2) EnterPhase2();
            else EnterApproach(config.restBetweenAttacksSeconds);
        }

        /// <summary>Freezes him with every hitbox, icon and grapple switched off. A lost fight stays lost.</summary>
        public void StopFight()
        {
            ReleaseTruong();
            CancelAttack();
            if (_state != GaDauLinhState.Kneeling && _state != GaDauLinhState.Dead) _state = GaDauLinhState.Dormant;
        }

        private void StandUpAt(Vector2 position)
        {
            Stage = GaDauLinhStage.Phase1;
            _lostStanceTimer = 0f;
            _throwOutcome = GrappleThrowOutcome.NotFinished;
            _picker.Reset();
            _minionGate.Reset();
            SetPose(1f, 0f);
            if (_hurtbox != null) _hurtbox.enabled = true;
            if (staffVisual != null)
            {
                staffVisual.transform.localPosition = _staffPosition;
                staffVisual.transform.localScale = _staffScale;
                staffVisual.transform.localRotation = Quaternion.identity;
                staffVisual.enabled = true;
            }
            _motor.ClearSlow();
            _motor.TeleportTo(position);
        }

        // --- IHitReactionModifier (SPEC_M2 §1.3) ---

        public HitReaction ModifyHitReaction(in HitInfo hit, HitReaction normal)
        {
            return EliteRules.ResolvePoise(normal, IsHeavy(hit), GaDauLinhRules.IsOpen(_state), _stateTimer,
                IsAttackActive, config.heavyFlinchSeconds);
        }

        private static bool IsHeavy(in HitInfo hit) => hit.Attack.isHeavy || hit.Attack.breaksGuard;

        // --- IGrappleThrowOutcome (SPEC_M2 §1.2) ---

        public GrappleThrowOutcome ResolveThrowOutcome()
        {
            _throwOutcome = GaDauLinhRules.ResolveThrow(_health.CurrentHealth, _health.MaxHealth, config.finishRatio);
            return _throwOutcome;
        }

        // --- IGrappleTarget ---

        public void OnGrappleEntered(Transform grappler)
        {
            CancelAttack();
            _state = GaDauLinhState.Grappled;
            _lostStanceTimer = 0f;
            _motor.SetFacingDirection(grappler.position.x >= transform.position.x ? 1 : -1);
            Hold();
        }

        public void OnGrappleLostThrownByPlayer(int throwDirection)
        {
            if (_state != GaDauLinhState.Grappled) return;
            CancelAttack();
            Hold();
            int direction = throwDirection >= 0 ? 1 : -1;

            if (_throwOutcome == GrappleThrowOutcome.NotFinished)
            {
                _state = GaDauLinhState.KnockedDown;
                _stateTimer = config.knockdownSeconds;
                SetPose(1f, 90f);
                _health.ApplyDirectDamage(EliteRules.ClampThrowDamage(_health.CurrentHealth, config.throwDamage),
                    direction * config.thrownKnockbackSpeed, 0f, false);
                return;
            }

            _state = GaDauLinhState.Kneeling;
            if (_hurtbox != null) _hurtbox.enabled = false;
            _motor.ApplyKnockback(direction * config.thrownKnockbackSpeed);
            SetPose(KneelHeightScale, 0f);
            Lose(spared: true);
        }

        public void OnGrappleWonAgainstPlayer(int pushDirection)
        {
            if (_state == GaDauLinhState.Grappled) EnterApproach(config.restAfterGrappleSeconds);
        }

        public void OnGrappleReleased(bool staggerEnemy, float staggerSeconds, int pushDirection)
        {
            if (_state != GaDauLinhState.Grappled) return;
            EnterApproach(config.restAfterGrappleSeconds);
            _motor.ApplyKnockback(pushDirection * config.grappleReleaseKnockbackSpeed);
            if (staggerEnemy) _health.ApplyStagger(staggerSeconds);
        }

        // --- Hit reactions ---

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parried)
        {
            // Only a heavy hit breaks a wind-up; the flinch itself comes from ModifyHitReaction.
            bool windingUp = _state == GaDauLinhState.Startup || _state == GaDauLinhState.GrabWarning;
            if (windingUp && IsHeavy(hit)) EnterApproach(config.restBetweenAttacksSeconds);
        }

        private void HandleStaggered(float seconds)
        {
            if (!GaDauLinhRules.CanBeInterrupted(_state)) return;
            _lostStanceTimer = Mathf.Max(_lostStanceTimer, seconds);
            // Already open: keep the current opening unless losing his stance lasts longer.
            if (GaDauLinhRules.IsOpen(_state) && _stateTimer >= seconds) return;
            EnterOpening(GaDauLinhState.LostStance, seconds);
        }

        private void HandleDied()
        {
            if (_state == GaDauLinhState.Dead) return;
            ReleaseTruong();
            CancelAttack();
            _state = GaDauLinhState.Dead;
            if (_hurtbox != null) _hurtbox.enabled = false;
            Hold();
            SetPose(1f, 90f);
            Lose(spared: false);
        }

        private void Lose(bool spared)
        {
            if (staffVisual != null) staffVisual.enabled = false; // the arena leaves the côn as a pickup instead
            M0DebugState.PushFrameLog(spared ? "[Gã Đầu Lĩnh] Quỳ chịu thua" : "[Gã Đầu Lĩnh] Bị đánh gục");
            OnDefeated?.Invoke(spared);
        }

        // --- Update ---

        private void Update()
        {
            if (!IsFighting) return;
            float dt = Time.deltaTime;

            if (_lostStanceTimer > 0f) _lostStanceTimer -= dt;
            _minionGate.Tick(dt, squad != null && squad.AnyAttackActive);
            TickSummons(dt);

            if (_state == GaDauLinhState.Grappled) return;
            if (GaDauLinhRules.CanBeInterrupted(_state) && TryAdvanceStage()) return;

            if (_state == GaDauLinhState.Approach)
            {
                TickApproach(dt);
                return;
            }

            // A heavy hit freezes the recovery for its flinch; openings and wind-ups keep running.
            if (_state == GaDauLinhState.Recovery && _health.IsInHitstun) return;

            _stateTimer -= dt;
            TickMotion();
            Hold(); // dashes and knockback are not affected by the movement lock
            if (_stateTimer <= 0f) FinishState();
        }

        private void TickSummons(float dt)
        {
            if (squad == null || Stage != GaDauLinhStage.Phase2 || _state == GaDauLinhState.Shouting) return;
            int count = _waves.Tick(dt, squad.PresentCount, config.minionIntervalSeconds, config.minionsPerWave, config.maxMinions);
            if (count > 0) squad.Spawn(count);
        }

        private bool TryAdvanceStage()
        {
            GaDauLinhStage next = GaDauLinhRules.NextStage(Stage, _phases.PhaseIndex, _health.CurrentHealth,
                _health.MaxHealth, config.finishRatio);
            if (next == Stage) return false;

            Stage = next;
            if (next == GaDauLinhStage.Phase2) EnterPhase2();
            else EnterStaffThrow();
            return true;
        }

        /// <summary>Per-frame movement of the timed states.</summary>
        private void TickMotion()
        {
            switch (_state)
            {
                case GaDauLinhState.Active:
                    if (_attackKind == StaffAttackKind.DamLao) Dash(config.thrustDistance, _attack.ActiveSeconds);
                    break;
                case GaDauLinhState.GrabLunge:
                    TickGrabLunge();
                    break;
                case GaDauLinhState.ThrowingStaff:
                    TickStaffFlight();
                    break;
            }
        }

        private void FinishState()
        {
            switch (_state)
            {
                case GaDauLinhState.Shouting:
                case GaDauLinhState.ThrowingStaff:
                case GaDauLinhState.GrabMissed:
                case GaDauLinhState.LostStance:
                case GaDauLinhState.KnockedDown:
                case GaDauLinhState.Breathing:
                    EnterApproach(config.restBetweenAttacksSeconds);
                    break;
                case GaDauLinhState.Startup:
                    EnterActive();
                    break;
                case GaDauLinhState.Active:
                    CancelAttack();
                    _state = GaDauLinhState.Recovery;
                    _stateTimer = _attack.RecoverySeconds;
                    break;
                case GaDauLinhState.Recovery:
                    if (_picker.IsRoundComplete(config.attacksPerRound)) EnterOpening(GaDauLinhState.Breathing, config.breathSeconds);
                    else EnterApproach(config.restBetweenAttacksSeconds);
                    break;
                case GaDauLinhState.GrabWarning:
                    BossTelegraph.Hide(telegraph);
                    _state = GaDauLinhState.GrabLunge;
                    _stateTimer = config.grabLungeSeconds;
                    Dash(config.grabLungeDistance, config.grabLungeSeconds);
                    break;
                case GaDauLinhState.GrabLunge:
                    EnterOpening(GaDauLinhState.GrabMissed, config.grabMissOpenSeconds);
                    break;
            }
        }

        // --- Approach and attacks ---

        private void EnterApproach(float restSeconds)
        {
            CancelAttack();
            SetPose(1f, 0f);
            _lostStanceTimer = 0f;
            _state = GaDauLinhState.Approach;
            _restTimer = restSeconds;
        }

        private void TickApproach(float dt)
        {
            _restTimer -= dt;
            if (_health.IsInHitstun || _playerHealth.IsDead)
            {
                Hold();
                return;
            }

            // The third attack of a round was interrupted: he still has to catch his breath.
            if (HoldsStaff && _picker.IsRoundComplete(config.attacksPerRound))
            {
                EnterOpening(GaDauLinhState.Breathing, config.breathSeconds);
                return;
            }

            float dx = player.transform.position.x - transform.position.x;
            int direction = dx >= 0f ? 1 : -1;
            if (Mathf.Abs(dx) > (HoldsStaff ? config.approachRange : config.grabStartRange))
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(direction * config.moveSpeedFactor);
                return;
            }

            _motor.SetFacingDirection(direction);
            Hold();
            if (_restTimer > 0f || !_minionGate.CanBossAttack(config.pauseAfterMinionAttackSeconds)) return;
            // GDD v2 §6.5 allows one other attacker during a grapple; that place is left to the other minion.
            if (GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling) return;

            if (HoldsStaff) StartStaffAttack();
            else StartGrabWarning();
        }

        private void StartStaffAttack()
        {
            _attackKind = _picker.Next();
            _attack = config.GetAttack(_attackKind);
            if (_attack == null)
            {
                Debug.LogError($"[GaDauLinhBrain] GaDauLinhConfig has no AttackDef for {_attackKind}", this);
                EnterApproach(config.restBetweenAttacksSeconds);
                return;
            }

            _state = GaDauLinhState.Startup;
            _stateTimer = _attack.StartupSeconds;
            BossTelegraph.ShowAttack(telegraph, _attack.height);
        }

        private void EnterActive()
        {
            BossTelegraph.Hide(telegraph);
            _state = GaDauLinhState.Active;
            _stateTimer = _attack.ActiveSeconds;
            if (_attackKind == StaffAttackKind.DamLao) Dash(config.thrustDistance, _stateTimer);
            // Last: a parry inside Activate already moves him to LostStance.
            if (hitbox != null) hitbox.Activate(_attack, gameObject, _motor.FacingDirection, isFromEnemy: true);
        }

        /// <summary>Re-applied every frame because the motor makes knockback speed decay.</summary>
        private void Dash(float distance, float seconds)
        {
            _motor.ApplyKnockback(_motor.FacingDirection * distance / Mathf.Max(0.01f, seconds));
        }

        // --- Openings ---

        private void EnterOpening(GaDauLinhState state, float seconds)
        {
            CancelAttack();
            if (state == GaDauLinhState.Breathing) _picker.StartRound();
            _state = state;
            _stateTimer = seconds;
            Hold();
            SetPose(1f, state == GaDauLinhState.Breathing ? -_motor.FacingDirection * config.breathLeanDegrees : 0f);
            BossTelegraph.ShowOpening(telegraph);
        }

        // --- Phase 2 and the staff ---

        private void EnterPhase2()
        {
            CancelAttack();
            SetPose(1f, 0f);
            _lostStanceTimer = 0f;
            _picker.StartRound();
            _waves.Restart(); // TODO(thiết kế): the first two minions come right after the shout, then every 15 s.
            _state = GaDauLinhState.Shouting;
            _stateTimer = config.shoutSeconds;
            Hold();
            BossTelegraph.ShowShout(telegraph);
        }

        private void EnterStaffThrow()
        {
            CancelAttack();
            SetPose(1f, 0f);
            _lostStanceTimer = 0f;
            _state = GaDauLinhState.ThrowingStaff;
            _stateTimer = config.staffThrowSeconds;
            Hold();
        }

        private void TickStaffFlight()
        {
            if (staffVisual == null) return;
            float t = Mathf.Clamp01(1f - _stateTimer / Mathf.Max(0.01f, config.staffThrowSeconds));
            Transform staff = staffVisual.transform;
            staff.localPosition = _staffPosition + (Vector3)(config.staffThrowOffset * t);
            staff.localScale = _staffScale * (1f - t); // shrinks into the background
            staff.localRotation = Quaternion.Euler(0f, 0f, 540f * t);
            if (t >= 1f) staffVisual.enabled = false;
        }

        // --- Grab ---

        private void StartGrabWarning()
        {
            _state = GaDauLinhState.GrabWarning;
            _stateTimer = GrappleCalculator.GetEnemyGrabWarningSeconds(M0DebugState.CurrentDifficultySettings);
            BossTelegraph.ShowAttack(telegraph, AttackHeight.Nam);
            if (DrumCueService.Active != null) DrumCueService.Active.TriggerCue(DrumCueType.VaoThe, transform, _stateTimer);
        }

        private void TickGrabLunge()
        {
            Dash(config.grabLungeDistance, config.grabLungeSeconds);

            Vector3 delta = player.transform.position - transform.position;
            if (Mathf.Abs(delta.x) > config.grabContactRangeX || Mathf.Abs(delta.y) > config.grabContactRangeY) return;
            // On success OnGrappleEntered has already changed the state.
            if (GrappleSystem.Active != null) GrappleSystem.Active.TryStartEnemyGrab(this);
        }

        // --- Shared clean-up ---

        /// <summary>Switches off everything an attack may have left on, whatever interrupted it.</summary>
        private void CancelAttack()
        {
            if (hitbox != null) hitbox.Deactivate();
            BossTelegraph.Hide(telegraph);
            if (DrumCueService.Active != null) DrumCueService.Active.CancelCue(transform);
            if (IsAttackActive) _motor.ApplyKnockback(0f); // stop a dash
        }

        /// <summary>Ends a grapple he is part of so Truong is not left locked in it.</summary>
        private void ReleaseTruong()
        {
            if (_state != GaDauLinhState.Grappled) return;
            _state = GaDauLinhState.Dormant; // the grapple callbacks below must not restart him
            GrappleSystem grapple = GrappleSystem.Active;
            if (grapple != null && ReferenceEquals(grapple.ActiveTarget, this)) grapple.CancelGrapple(staggerEnemy: false);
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
