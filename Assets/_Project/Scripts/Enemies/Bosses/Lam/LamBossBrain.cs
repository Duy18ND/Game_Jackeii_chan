using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M6-04: Lam in the salt store (docs/04 §5, GDD v2 §13.3). Truong's hits only lower her Thế; at 0 she staggers
    /// and can be thrown, which is the only way to win. HealthComponent is just the hit receiver: it is refilled after
    /// every hit, so she cannot be knocked out. LamDuelArena starts, restarts and ends the duel.
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    public class LamBossBrain : MonoBehaviour, IGrappleTarget, IHitReactionModifier, IGrappleThrowOutcome
    {
        private const float RedFlashPeriodSeconds = 0.16f;

        [SerializeField] private LamDuelConfig config;
        [SerializeField] private PlayerController player;
        [SerializeField] private Hitbox2D hitbox;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer telegraph;
        [Tooltip("Drawn over her body; blinks before a Chớp đỏ attack.")]
        [SerializeField] private SpriteRenderer redFlash;
        [SerializeField] private GameObject swordsVisual;

        private readonly LamMovePicker _picker = new LamMovePicker(n => UnityEngine.Random.Range(0, n));
        private readonly AttackDef[] _singleMove = new AttackDef[1];

        private FighterMotor _motor;
        private HealthComponent _health;
        private HealthComponent _playerHealth;
        private Vector3 _standingScale = Vector3.one;

        private LamBossState _state = LamBossState.Dormant;
        private LamMoveKind _nextMove;
        private AttackDef[] _sequence;
        private int _sequenceIndex;
        private float _lunge;
        private float _dashSpeed;
        private float _stateTimer;
        private float _restTimer;
        private bool _lamGrabbed;
        private int _playerHealthBeforeGrapple;

        public LamDuelConfig Config => config;
        public LamDuelProgress Duel { get; private set; }
        public LamBossState State => _state;
        public bool IsFighting => _state != LamBossState.Dormant && _state != LamBossState.Thrown;
        /// <summary>The throw also took the last of Truong's HP: the whole duel restarts, not just the phase.</summary>
        public bool TruongDiedInThrow { get; private set; }

        /// <summary>Truong threw her: the duel is won.</summary>
        public event Action OnThrown;
        /// <summary>She threw Truong and he is still alive: the duel starts over.</summary>
        public event Action OnTruongThrown;

        // IGrappleTarget
        public Transform Transform => transform;
        public HealthComponent Health => _health;
        public float BodyHalfWidth => _motor != null && _motor.Config != null ? _motor.Config.standingWidth * 0.5f : 0.5f;
        public bool IsAttackActive => LamDuelRules.IsAttackActive(_state);
        public bool IsStaggered => _state == LamBossState.Staggered;
        public bool CanBeGrappled => LamDuelRules.CanBeGrabbed(_state) && _motor.IsGrounded;

        // IHitReactionModifier
        public bool IgnoresHits => LamDuelRules.IgnoresHits(_state);

        public void Configure(LamDuelConfig duelConfig, PlayerController target, Hitbox2D hitboxRef, Transform visual,
            SpriteRenderer telegraphIcon, SpriteRenderer redFlashOverlay, GameObject swords)
        {
            config = duelConfig;
            player = target;
            hitbox = hitboxRef;
            visualRoot = visual;
            telegraph = telegraphIcon;
            redFlash = redFlashOverlay;
            swordsVisual = swords;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            if (visualRoot != null)
            {
                Vector3 scale = visualRoot.localScale;
                _standingScale = new Vector3(Mathf.Abs(scale.x), scale.y, scale.z);
            }
            HideTelegraph();

            if (!HasAllReferences())
            {
                Debug.LogError("[LamBossBrain] Missing config, attack or player; run M6LamBuilder again", this);
                enabled = false;
                return;
            }

            _playerHealth = player.GetComponent<HealthComponent>();
            Duel = new LamDuelProgress(config.maxStance, config.phaseOneSeconds);
        }

        private bool HasAllReferences()
        {
            if (config == null || player == null || hitbox == null) return false;
            if (config.swordChain == null || config.swordChain.Length == 0 || Array.IndexOf(config.swordChain, null) >= 0) return false;
            return config.hoXuatSon.attack != null && config.hoViTao.attack != null && config.hoTrao.attack != null;
        }

        private void OnEnable()
        {
            _health.OnDamaged += HandleDamaged;
            _health.OnStaggered += HandleStaggered;
            if (_playerHealth != null) _playerHealth.OnParried += HandleTruongParried;
        }

        private void OnDisable()
        {
            StopFight();
            _health.OnDamaged -= HandleDamaged;
            _health.OnStaggered -= HandleStaggered;
            if (_playerHealth != null) _playerHealth.OnParried -= HandleTruongParried;
        }

        // --- Called by LamDuelArena ---

        /// <summary>The whole duel from phase 1.</summary>
        public void BeginFight(Vector2 spawnPosition)
        {
            StopFight();
            Duel.ResetFight();
            StandUpAt(spawnPosition);
            EnterApproach(config.restBetweenAttacksSeconds);
        }

        /// <summary>After Truong runs out of HP.</summary>
        public void RestartCurrentPhase(Vector2 spawnPosition)
        {
            StopFight();
            Duel.RestartPhase();
            StandUpAt(spawnPosition);
            EnterApproach(config.restBetweenAttacksSeconds);
        }

        /// <summary>Freezes her with every hitbox, icon and grapple switched off. A lost duel stays lost.</summary>
        public void StopFight()
        {
            ReleaseTruong();
            CancelAttack();
            if (_state != LamBossState.Thrown) _state = LamBossState.Dormant;
        }

        /// <summary>After the duel she gets up again and stands there; the closing panels tell the rest.</summary>
        public void GetUp() => SetPose(0f);

        private void StandUpAt(Vector2 position)
        {
            _health.HealFull();
            TruongDiedInThrow = false;
            _lamGrabbed = false;
            _picker.Reset();
            _nextMove = _picker.Next();
            SetPose(0f);
            ShowSwords(Duel.Phase == 1);
            _motor.ClearSlow();
            _motor.TeleportTo(position);
        }

        // --- Hits ---

        public HitReaction ModifyHitReaction(in HitInfo hit, HitReaction normal)
        {
            // Pushing her away while she staggers would take her out of grab range.
            if (_state == LamBossState.Staggered) return new HitReaction(0f, 0f);
            return EliteRules.ResolvePoise(normal, IsHeavy(hit), LamDuelRules.IsOpen(_state), _stateTimer, IsAttackActive,
                config.heavyFlinchSeconds);
        }

        private static bool IsHeavy(in HitInfo hit) => hit.Attack.isHeavy || hit.Attack.breaksGuard;

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parried)
        {
            _health.SetCurrentHealth(_health.MaxHealth);
            if (TakeStanceLoss(finalDamage)) return;

            bool windingUp = _state == LamBossState.Startup || _state == LamBossState.GrabWarning;
            if (windingUp && IsHeavy(hit)) EnterApproach(config.restBetweenAttacksSeconds);
        }

        private void HandleTruongParried(HitInfo hit)
        {
            if (hit.Attacker != gameObject || !IsFighting) return;
            // The 0.6 s lost stance of every parry has already come in through HandleStaggered.
            AttackDef fifthCut = config.swordChain[config.swordChain.Length - 1];
            if (hit.Attack == fifthCut) TakeStanceLoss(config.fifthCutParryLoss);
        }

        /// <summary>True when the gauge just ran out and she staggers.</summary>
        private bool TakeStanceLoss(int amount)
        {
            if (!LamDuelRules.CanBeInterrupted(_state) || !Duel.LoseStance(amount)) return false;
            M0DebugState.PushFrameLog("[Lam] Thế về 0 -> loạng choạng, bấm K để vật");
            EnterOpening(LamBossState.Staggered, config.staggerSeconds);
            return true;
        }

        private void HandleStaggered(float seconds)
        {
            if (LamDuelRules.CanBeInterrupted(_state)) EnterOpening(LamBossState.LostStance, seconds);
        }

        // --- Grapples ---

        /// <summary>
        /// NotFinished is the outcome without Tâm: this duel adds and removes none (docs/04 §5). The win itself is
        /// decided in OnGrappleLostThrownByPlayer.
        /// </summary>
        public GrappleThrowOutcome ResolveThrowOutcome() => GrappleThrowOutcome.NotFinished;

        public void OnGrappleEntered(Transform grappler)
        {
            CancelAttack();
            _state = LamBossState.Grappled;
            _playerHealthBeforeGrapple = _playerHealth.CurrentHealth;
            _motor.SetFacingDirection(grappler.position.x >= transform.position.x ? 1 : -1);
            Hold();
        }

        public void OnGrappleLostThrownByPlayer(int throwDirection)
        {
            if (_state != LamBossState.Grappled) return;
            CancelAttack();
            Hold();
            _state = LamBossState.Thrown;
            _motor.ApplyKnockback((throwDirection >= 0 ? 1 : -1) * config.thrownKnockbackSpeed);
            SetPose(90f);
            M0DebugState.PushFrameLog("[Lam] Bị quật ngửa -> trận đấu dừng");
            OnThrown?.Invoke();
        }

        public void OnGrappleWonAgainstPlayer(int pushDirection)
        {
            if (_state != LamBossState.Grappled) return;
            if (!LamDuelRules.TruongWasThrown(_lamGrabbed, _playerHealthBeforeGrapple, _playerHealth.CurrentHealth))
            {
                AfterGrapple();
                return;
            }

            _state = LamBossState.Dormant;
            OnTruongThrown?.Invoke();
        }

        public void OnGrappleReleased(bool staggerEnemy, float staggerSeconds, int pushDirection)
        {
            if (_state != LamBossState.Grappled) return;
            TruongDiedInThrow = _playerHealth.IsDead; // nothing but a throw can hurt him in here
            AfterGrapple();
            _motor.ApplyKnockback(pushDirection * config.grappleReleaseKnockbackSpeed);
            if (staggerEnemy) _health.ApplyStagger(staggerSeconds);
        }

        private void AfterGrapple()
        {
            // Truong grabs her only while she staggers: that chance is gone now.
            if (_lamGrabbed) EnterApproach(config.restAfterGrappleSeconds);
            else SurviveStagger();
            _lamGrabbed = false;
        }

        // --- Update ---

        private void Update()
        {
            if (!IsFighting || _state == LamBossState.Grappled) return;
            float dt = Time.deltaTime;

            if (_state != LamBossState.Staggered) Duel.Tick(dt);
            if (_state == LamBossState.Approach)
            {
                TickApproach(dt);
                return;
            }

            // A heavy hit freezes the recovery for its flinch; openings and wind-ups keep running.
            if (_state == LamBossState.Recovery && _health.IsInHitstun) return;

            _stateTimer -= dt;
            if (_state == LamBossState.Startup) BlinkRed();
            if (IsAttackActive) _motor.ApplyKnockback(_dashSpeed); // re-applied because the motor makes it decay
            if (_state == LamBossState.GrabLunge) TryGrab();
            Hold();
            if (_stateTimer <= 0f) FinishState();
        }

        private void FinishState()
        {
            switch (_state)
            {
                case LamBossState.Startup:
                    EnterActive();
                    break;
                case LamBossState.Active:
                    CancelAttack();
                    _state = LamBossState.Recovery;
                    _stateTimer = CurrentAttack.RecoverySeconds;
                    break;
                case LamBossState.Recovery:
                    if (_sequenceIndex + 1 < _sequence.Length) StartHit(_sequenceIndex + 1);
                    else EnterApproach(config.restBetweenAttacksSeconds);
                    break;
                case LamBossState.GrabWarning:
                    HideTelegraph();
                    _state = LamBossState.GrabLunge;
                    _stateTimer = config.grabLungeSeconds;
                    _dashSpeed = _motor.FacingDirection * config.grabLungeDistance / Mathf.Max(0.01f, config.grabLungeSeconds);
                    break;
                case LamBossState.GrabLunge:
                    EnterOpening(LamBossState.GrabMissed, config.grabMissOpenSeconds);
                    break;
                case LamBossState.Staggered:
                    SurviveStagger();
                    break;
                case LamBossState.LostStance:
                case LamBossState.GrabMissed:
                    EnterApproach(config.restBetweenAttacksSeconds);
                    break;
            }
        }

        // --- Phases ---

        private void SurviveStagger()
        {
            bool isPhaseChange = Duel.Phase == 1;
            Duel.SurviveStagger();
            if (isPhaseChange) ShowPhaseTwo();
            EnterApproach(isPhaseChange ? config.phaseTwoPauseSeconds : config.restBetweenAttacksSeconds);
        }

        private void ShowPhaseTwo()
        {
            // TODO(thiết kế): she puts the swords away, because the moves and the grab need free hands.
            ShowSwords(false);
            M0DebugState.PushFrameLog("[Lam] Pha 2: Hắc Hổ quyền học lén");
        }

        // --- Approach and attacks ---

        private void EnterApproach(float restSeconds)
        {
            CancelAttack();
            SetPose(0f);
            _state = LamBossState.Approach;
            _restTimer = restSeconds;
        }

        private void TickApproach(float dt)
        {
            if (Duel.PhaseOneTimedOut)
            {
                Duel.EnterPhaseTwo();
                ShowPhaseTwo();
                _restTimer = config.phaseTwoPauseSeconds;
            }

            _restTimer -= dt;
            if (_health.IsInHitstun || _playerHealth.IsDead)
            {
                Hold();
                return;
            }

            float dx = player.transform.position.x - transform.position.x;
            int direction = dx >= 0f ? 1 : -1;
            if (Mathf.Abs(dx) > StartRange)
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(direction * config.moveSpeedFactor);
                return;
            }

            _motor.SetFacingDirection(direction);
            Hold();
            if (_restTimer <= 0f) StartAttack();
        }

        private AttackDef CurrentAttack => _sequence[_sequenceIndex];

        private float StartRange
        {
            get
            {
                if (Duel.Phase == 1) return config.chainStartRange;
                return _nextMove == LamMoveKind.Nam ? config.grabStartRange : config.GetMove(_nextMove).startRange;
            }
        }

        private void StartAttack()
        {
            if (Duel.Phase == 1)
            {
                _sequence = config.swordChain;
                _lunge = config.chainStepDistance;
                StartHit(0);
                return;
            }

            LamMoveKind move = _nextMove;
            _nextMove = _picker.Next();
            if (move == LamMoveKind.Nam)
            {
                StartGrabWarning();
                return;
            }

            LamMoveSettings settings = config.GetMove(move);
            _singleMove[0] = settings.attack;
            _sequence = _singleMove;
            _lunge = settings.lungeDistance;
            StartHit(0);
        }

        private void StartHit(int index)
        {
            _sequenceIndex = index;
            _state = LamBossState.Startup;
            _stateTimer = CurrentAttack.StartupSeconds;

            // The quick cuts in the middle of the chain follow the first icon; Chớp đỏ always gets its own.
            if (CurrentAttack.height == AttackHeight.ChopDo) ShowRedTelegraph();
            else if (index == 0) BossTelegraph.ShowAttack(telegraph, CurrentAttack.height);
        }

        private void EnterActive()
        {
            HideTelegraph();
            _state = LamBossState.Active;
            _stateTimer = CurrentAttack.ActiveSeconds;
            float distance = Mathf.Abs(player.transform.position.x - transform.position.x);
            float step = LamDuelRules.ClampStep(distance, config.minGap, _lunge);
            _dashSpeed = _motor.FacingDirection * step / Mathf.Max(0.01f, _stateTimer);
            _motor.ApplyKnockback(_dashSpeed);
            // Last: a parry inside Activate already moves her to LostStance or Staggered.
            hitbox.Activate(CurrentAttack, gameObject, _motor.FacingDirection, isFromEnemy: true);
        }

        private void EnterOpening(LamBossState state, float seconds)
        {
            CancelAttack();
            _state = state;
            _stateTimer = seconds;
            Hold();
            SetPose(state == LamBossState.Staggered ? _motor.FacingDirection * 12f : 0f); // rocked back on her heels
            BossTelegraph.ShowOpening(telegraph);
        }

        private void StartGrabWarning()
        {
            _state = LamBossState.GrabWarning;
            _stateTimer = GrappleCalculator.GetEnemyGrabWarningSeconds(M0DebugState.CurrentDifficultySettings);
            BossTelegraph.ShowAttack(telegraph, AttackHeight.Nam);
            if (DrumCueService.Active != null) DrumCueService.Active.TriggerCue(DrumCueType.VaoThe, transform, _stateTimer);
        }

        private void TryGrab()
        {
            Vector3 delta = player.transform.position - transform.position;
            if (Mathf.Abs(delta.x) > config.grabContactRangeX || Mathf.Abs(delta.y) > config.grabContactRangeY) return;
            if (GrappleSystem.Active != null) _lamGrabbed = GrappleSystem.Active.TryStartEnemyGrab(this);
        }

        // --- Telegraphs ---

        private void ShowRedTelegraph()
        {
            if (telegraph == null) return;
            telegraph.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
            telegraph.transform.localRotation = Quaternion.Euler(0f, 0f, 45f); // a diamond: readable without the colour
            telegraph.color = DongHoPalette.DoSon;
            telegraph.enabled = true;
        }

        private void BlinkRed()
        {
            if (redFlash == null || CurrentAttack.height != AttackHeight.ChopDo) return;
            redFlash.enabled = Mathf.Repeat(_stateTimer, RedFlashPeriodSeconds) < RedFlashPeriodSeconds * 0.5f;
        }

        private void HideTelegraph()
        {
            BossTelegraph.Hide(telegraph);
            if (telegraph != null) telegraph.transform.localRotation = Quaternion.identity;
            if (redFlash != null) redFlash.enabled = false;
        }

        // --- Shared clean-up ---

        /// <summary>Switches off everything an attack may have left on, whatever interrupted it.</summary>
        private void CancelAttack()
        {
            if (hitbox != null) hitbox.Deactivate();
            HideTelegraph();
            if (DrumCueService.Active != null) DrumCueService.Active.CancelCue(transform);
            if (IsAttackActive) _motor.ApplyKnockback(0f); // stop a dash
        }

        /// <summary>Ends a grapple she is part of so Truong is not left locked in it.</summary>
        private void ReleaseTruong()
        {
            if (_state != LamBossState.Grappled) return;
            _state = LamBossState.Dormant; // the grapple callbacks below must not restart her
            GrappleSystem grapple = GrappleSystem.Active;
            if (grapple != null && ReferenceEquals(grapple.ActiveTarget, this)) grapple.CancelGrapple(staggerEnemy: false);
        }

        private void Hold()
        {
            _motor.SetHorizontalInput(0f);
            _motor.SetMovementLocked(true);
        }

        private void ShowSwords(bool visible)
        {
            if (swordsVisual != null) swordsVisual.SetActive(visible);
        }

        private void SetPose(float angle)
        {
            if (visualRoot == null) return;
            visualRoot.localScale = new Vector3(_standingScale.x * _motor.FacingDirection, _standingScale.y, _standingScale.z);
            visualRoot.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
