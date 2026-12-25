using System;
using UnityEngine;

namespace HacHo
{
    public enum EnemyBrainState
    {
        IdleOrMove = 0,
        Guarding = 1,
        FeintOpened = 2,
        Startup = 3,
        Active = 4,
        Recovery = 5,
        GrabWarning = 6,
        GrabLunge = 7,
        Grappled = 8,
        SurrenderedKneeling = 9,
        Fleeing = 10,
        Dead = 11,
        /// <summary>Sub-boss resting after its pattern: open to hits and grabs.</summary>
        Breathing = 12,
        /// <summary>Sub-boss thrown while still too healthy to lose.</summary>
        KnockedDown = 13
    }

    /// <summary>
    /// M1-06, M1-07 & M1-08: Unified Lính Bóng AI brain driving all 5 variants via EnemyDef ScriptableObject:
    /// - linh_bong_tay_khong: 2-hit punch (Giua), guards light attacks, bites on Feint (Đòn nhử -> 0.5s open stance)
    /// - linh_bong_dao: fast forward lunge thrust (Giua) -> teaches Parry
    /// - linh_bong_gay: long-range horizontal sweep (Cao) -> teaches Crouch Dodge
    /// - linh_bong_nem_bun: keeps distance & throws mud ball (Giua, 40% slow 1s) -> teaches Guard/Approach
    /// - linh_bong_vat: telegraphed grab (Nam + VaoThe drum early warning) -> teaches Jump/Backstep & Escape
    /// Integrates with EnemyDirector (3/4/5 max attackers, 1 during grapple), GrappleSystem, and TamService (kneel 3s).
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyBrain : MonoBehaviour, IGrappleTarget, IProtectedHitTarget, IEnemyGuardProvider,
        IHitReactionModifier, IGrappleThrowOutcome
    {
        [Header("Definition (ScriptableObject)")]
        [SerializeField] private EnemyDef def;

        [Header("Combat References")]
        [SerializeField] private Hitbox2D hitbox;
        [SerializeField] private MudProjectile2D mudProjectile;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer telegraphIndicator;
        [SerializeField] private SpriteRenderer guardShieldVisual;
        [SerializeField] private Transform playerTarget;

        private static readonly EnemyBrainTuning DefaultTuning = new EnemyBrainTuning();
        private EnemyBrainTuning Tuning => def != null && def.tuning != null ? def.tuning : DefaultTuning;

        private FighterMotor _motor;
        private HealthComponent _health;
        private Collider2D _hurtboxCollider;

        private EnemyBrainState _state = EnemyBrainState.IdleOrMove;
        private AttackDef _currentAttack;
        private bool _inSecondComboHit;
        private float _stateTimer;
        private float _cooldownTimer;
        private float _fleeTimer;
        private int _fleeDirection = 1;
        private bool _hasAttackSlot;
        private bool _defeatReported;
        private readonly AttackPatternCursor _pattern = new AttackPatternCursor();
        private float _lostStanceTimer;
        private bool _breathPending;
        private int _grabsDone;
        private int _throwsWon;
        private bool _dodgeNotified;

        // Sub-boss chains are timed against Truong's 36-frame invulnerability, so frame rounding must not add up:
        // the overshoot of one attack state is taken off the next. Normal enemies keep their old timing.
        private float TimerEpsilon => IsElite ? 0.001f : 0f;
        private float TimerCarry => IsElite && _state != EnemyBrainState.IdleOrMove ? Mathf.Clamp(_stateTimer, -0.05f, 0f) : 0f;
        private GrappleThrowOutcome _throwOutcome;
        private WeaponPickup2D _droppedWeapon;

        private bool IsElite => def != null && def.elite != null && def.elite.enabled;
        private bool IsEliteWrestler => IsElite && def.archetype == EnemyArchetype.Vat;
        private bool HasPattern => IsElite && def.elite.pattern != null && def.elite.pattern.Length > 0;
        private Vector3 StandingScale => IsElite ? Vector3.one * def.elite.visualScale : Vector3.one;

        public EnemyDef Def => def;
        public EnemyBrainState State => _state;
        public bool IsCombatActive => _state != EnemyBrainState.Dead && _state != EnemyBrainState.SurrenderedKneeling && _state != EnemyBrainState.Fleeing && _state != EnemyBrainState.Grappled;
        public bool IsDefeated => _state == EnemyBrainState.Dead || _state == EnemyBrainState.SurrenderedKneeling || _state == EnemyBrainState.Fleeing;
        public bool IsGuarding => _state == EnemyBrainState.Guarding;

        // IGrappleTarget
        public Transform Transform => transform;
        public HealthComponent Health => _health;
        public float BodyHalfWidth => _motor != null && _motor.Config != null ? _motor.Config.standingWidth * 0.5f : 0.5f;
        public bool IsAttackActive => _state == EnemyBrainState.Active || _state == EnemyBrainState.GrabLunge;
        public bool IsStaggered => IsElite
            ? _lostStanceTimer > 0f
            : (_health != null && _health.IsInHitstun) || _state == EnemyBrainState.FeintOpened;
        public bool CanBeGrappled => IsCombatActive && _health != null && !_health.IsDead && (_motor == null || _motor.IsGrounded)
            && (!IsElite || _state == EnemyBrainState.Breathing || _state == EnemyBrainState.FeintOpened || _lostStanceTimer > 0f);

        // IHitReactionModifier (SPEC_M2 §1.3)
        public bool IgnoresHits => _state == EnemyBrainState.KnockedDown;

        public HitReaction ModifyHitReaction(in HitInfo hit, HitReaction normal)
        {
            if (!IsElite || _state == EnemyBrainState.SurrenderedKneeling) return normal;
            return EliteRules.ResolvePoise(normal, hit.Attack.isHeavy || hit.Attack.breaksGuard, _state == EnemyBrainState.Breathing,
                _stateTimer, IsAttackActive, def.elite.heavyFlinchSeconds);
        }

        // IGrappleThrowOutcome (SPEC_M2 §1.2)
        public GrappleThrowOutcome ResolveThrowOutcome()
        {
            bool finished = !IsElite || def.elite.IsThrowFinishing(_throwsWon, _health.CurrentHealth, _health.MaxHealth);
            _throwOutcome = finished ? GrappleThrowOutcome.SpareEnemy : GrappleThrowOutcome.NotFinished;
            return _throwOutcome;
        }

        // IProtectedHitTarget (GDD v2 §12)
        public bool IsProtectedFromUnfairHits => _state == EnemyBrainState.SurrenderedKneeling;

        /// <summary>Raised once when this enemy is KO'd OR surrenders after being thrown.</summary>
        public event Action<EnemyBrain> OnEnemyDefeated;

        public void Configure(
            EnemyDef enemyDef,
            Hitbox2D hitboxRef,
            MudProjectile2D mudProjectileRef,
            Transform visual,
            SpriteRenderer telegraph,
            SpriteRenderer guardShield,
            Transform target)
        {
            def = enemyDef;
            hitbox = hitboxRef;
            mudProjectile = mudProjectileRef;
            visualRoot = visual;
            telegraphIndicator = telegraph;
            guardShieldVisual = guardShield;
            playerTarget = target;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            var hurtbox = GetComponentInChildren<Hurtbox2D>();
            if (hurtbox != null) _hurtboxCollider = hurtbox.GetComponent<Collider2D>();
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (guardShieldVisual != null) guardShieldVisual.enabled = false;
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
                _health.OnDied += HandleDied;
                _health.OnStaggered += HandleStaggered;
            }
            ComboRunner.OnFeintTriggered += HandlePlayerFeint;
        }

        private void OnDisable()
        {
            ReleaseSlot();
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnDied -= HandleDied;
                _health.OnStaggered -= HandleStaggered;
            }
            ComboRunner.OnFeintTriggered -= HandlePlayerFeint;
        }

        public void ResetEnemy(Vector2 spawnPos)
        {
            gameObject.SetActive(true);
            ReleaseSlot();
            _state = EnemyBrainState.IdleOrMove;
            _currentAttack = null;
            _inSecondComboHit = false;
            _cooldownTimer = UnityEngine.Random.Range(Tuning.minSpawnCooldownSeconds, Tuning.maxSpawnCooldownSeconds);
            _stateTimer = 0f;
            _fleeTimer = 0f;
            _defeatReported = false;
            _lostStanceTimer = 0f;
            _throwOutcome = GrappleThrowOutcome.SpareEnemy;
            _pattern.Reset();
            _breathPending = false;
            _grabsDone = 0;
            _throwsWon = 0;
            // A respawned wave takes back what it dropped, so dying does not multiply weapons.
            if (_droppedWeapon != null) _droppedWeapon.Consume();
            _droppedWeapon = null;

            if (hitbox != null) hitbox.Deactivate();
            if (mudProjectile != null) mudProjectile.Despawn();
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (guardShieldVisual != null) guardShieldVisual.enabled = false;
            if (visualRoot != null)
            {
                visualRoot.localRotation = Quaternion.identity;
                visualRoot.localScale = StandingScale;
            }
            if (_hurtboxCollider != null) _hurtboxCollider.enabled = true;
            if (_health != null) _health.HealFull();
            if (_motor != null)
            {
                _motor.ClearSlow();
                _motor.SetCrouch(false);
                _motor.SetMovementLocked(false);
                _motor.TeleportTo(spawnPos);
            }
        }

        /// <summary>True while this enemy holds a committed attack (wind-up, active frames or grab telegraph/lunge).</summary>
        public bool IsCommittedToAttack =>
            _state == EnemyBrainState.Startup || _state == EnemyBrainState.Active ||
            _state == EnemyBrainState.GrabWarning || _state == EnemyBrainState.GrabLunge;

        /// <summary>Called by EnemyDirector when the attacker cap shrinks (Truong enters a grapple).</summary>
        public void AbortAttackForDirector()
        {
            if (IsCommittedToAttack)
            {
                CancelActiveAttack();
                _state = EnemyBrainState.IdleOrMove;
                _cooldownTimer = Mathf.Max(_cooldownTimer, Tuning.interruptedCooldownSeconds);
            }
            ReleaseSlot();
        }

        /// <summary>
        /// The boss this enemy served has lost: run away with no Tâm change and no weapon drop (SPEC_M2 §1.4).
        /// The caller ends a running grapple first.
        /// </summary>
        public void FleeFromBattle(int direction)
        {
            if (!isActiveAndEnabled || _state == EnemyBrainState.Dead || _state == EnemyBrainState.Fleeing) return;

            _defeatReported = true;
            _fleeDirection = direction >= 0 ? 1 : -1;
            ReleaseSlot();
            CancelActiveAttack();
            EnterFleeState();
        }

        // --- IGrappleTarget ---

        public void OnGrappleEntered(Transform grappler)
        {
            // Truong grabbing him ends his run of grabs; only his own lunge keeps the count.
            if (_state != EnemyBrainState.GrabLunge) _grabsDone = 0;
            ReleaseSlot();
            CancelActiveAttack();
            _state = EnemyBrainState.Grappled;
            if (_motor != null)
            {
                int faceToPlayer = grappler.position.x >= transform.position.x ? 1 : -1;
                _motor.SetFacingDirection(faceToPlayer);
                _motor.SetMovementLocked(true);
                _motor.SetHorizontalInput(0f);
            }
        }

        public void OnGrappleLostThrownByPlayer(int throwDirection)
        {
            ReleaseSlot();
            CancelActiveAttack();
            _lostStanceTimer = 0f;
            _grabsDone = 0;

            if (_throwOutcome == GrappleThrowOutcome.NotFinished)
            {
                _throwsWon++;
                _throwOutcome = GrappleThrowOutcome.SpareEnemy;
                EnterKnockedDown(throwDirection);
                return;
            }

            _state = EnemyBrainState.SurrenderedKneeling;
            _stateTimer = def != null ? def.kneelDurationSeconds : 3.0f;
            _fleeDirection = throwDirection >= 0 ? 1 : -1;

            if (_motor != null)
            {
                _motor.SetMovementLocked(true);
                _motor.SetHorizontalInput(0f);
                _motor.ApplyKnockback(throwDirection * Tuning.thrownKnockbackSpeed);
            }

            // Kneel pose (lower height visually, stays hittable ONLY by DirectMelee per GDD v2 §12)
            if (visualRoot != null)
            {
                visualRoot.localRotation = Quaternion.identity;
                visualRoot.localScale = new Vector3(Mathf.Sign(visualRoot.localScale.x == 0f ? 1f : visualRoot.localScale.x) * StandingScale.x, 0.55f * StandingScale.y, 1f);
            }

            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Chịu thua — quỳ {_stateTimer:F1}s (đừng đánh để giữ Tâm!)");
            ReportDefeatedOnce();
        }

        public void OnGrappleWonAgainstPlayer(int pushDirection)
        {
            ReleaseSlot();
            _state = EnemyBrainState.IdleOrMove;
            _cooldownTimer = def != null ? def.attackCooldownSeconds : 1.5f;
            if (_motor != null)
            {
                _motor.SetMovementLocked(false);
            }
            if (IsEliteWrestler) EndGrabAttempt();
        }

        public void OnGrappleReleased(bool staggerEnemy, float staggerSeconds, int pushDirection)
        {
            ReleaseSlot();
            _state = EnemyBrainState.IdleOrMove;
            _cooldownTimer = Tuning.grappleReleaseCooldownSeconds;
            if (_motor != null)
            {
                _motor.SetMovementLocked(false);
                _motor.ApplyKnockback(pushDirection * Tuning.grappleReleaseKnockbackSpeed);
            }
            if (staggerEnemy && _health != null && staggerSeconds > 0f)
            {
                _health.ApplyStagger(staggerSeconds);
            }
            if (IsEliteWrestler) EndGrabAttempt();
        }

        // --- IProtectedHitTarget (GDD v2 §12) ---

        public void OnDirectMeleeHitWhileProtected(in HitInfo hit)
        {
            if (_state != EnemyBrainState.SurrenderedKneeling) return;

            AttackDeliveryKind kind = hit.Attack != null ? hit.Attack.deliveryKind : AttackDeliveryKind.DirectMelee;
            if (TamService.Active != null)
            {
                TamService.Active.TryRecordHitSurrendered(kind);
            }

            // Overkill knock-out (enemy no longer flees peacefully)
            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Bị đánh lúc đang quỳ -> Trừ Tâm!");
            _health.ApplyDirectDamage(_health.CurrentHealth, hit.KnockbackDirection * Tuning.surrenderedHitKnockbackSpeed, Tuning.surrenderedHitHitstunSeconds, false);
        }

        // --- Combat Reactions ---

        private void HandlePlayerFeint(Vector2 playerPos, int playerFacing)
        {
            if (def == null || !def.canGuard) return;
            if (_state != EnemyBrainState.IdleOrMove && _state != EnemyBrainState.Guarding) return;

            float dx = transform.position.x - playerPos.x;
            if (Mathf.Abs(dx) > Tuning.feintReactionRange) return;
            if (dx * playerFacing < -Tuning.feintBehindTolerance) return;

            // GDD v2 §4.1: Guarding enemy bites on Feint -> raises guard early then opens stance for 0.5s!
            ReleaseSlot();
            CancelActiveAttack();
            _state = EnemyBrainState.FeintOpened;
            _stateTimer = def.feintOpenSeconds;
            if (telegraphIndicator != null)
            {
                telegraphIndicator.enabled = true;
                telegraphIndicator.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                telegraphIndicator.color = DongHoPalette.VangHoaHoe;
            }
            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Mắc đòn nhử -> Mở thế {_stateTimer:F1}s!");
        }

        // --- IEnemyGuardProvider ---

        public bool TryEvaluateEnemyGuard(in HitInfo hit, int defenderFacing, out float damageReduction, out bool guardBroken)
        {
            damageReduction = 0f;
            guardBroken = false;

            if (_state != EnemyBrainState.Guarding || hit.Attack == null) return false;
            if (!CombatCalculator.IsHitFromFront(defenderFacing, hit.FacingDirection)) return false;
            if (!CombatCalculator.CanNormalGuardHeight(hit.Attack.height)) return false;

            if (hit.Attack.breaksGuard || hit.Attack.isHeavy)
            {
                guardBroken = true;
                damageReduction = 0f;
                _state = EnemyBrainState.IdleOrMove;
                if (guardShieldVisual != null) guardShieldVisual.enabled = false;
                M0DebugState.PushFrameLog($"[{GetDisplayName()}] Bị phá thế đỡ!");
                return true;
            }

            damageReduction = Tuning.guardDamageReduction;
            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Đỡ đòn nhẹ! (Giữ J tụ lực phá đỡ, Nhử bằng L, hoặc bấm K vật)");
            return true;
        }

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parryWindow)
        {
            if (_state == EnemyBrainState.Dead || _state == EnemyBrainState.SurrenderedKneeling) return;

            // TODO(thiết kế): "phải vật thắng 2 keo": strikes cannot finish him (restored before OnDied is raised).
            if (IsElite && def.elite.throwsToWin > 0 && _health.IsDead) _health.SetCurrentHealth(1);

            if (guarded && _state == EnemyBrainState.Guarding)
            {
                return;
            }

            if (_state == EnemyBrainState.Startup || _state == EnemyBrainState.Active || _state == EnemyBrainState.GrabWarning || _state == EnemyBrainState.GrabLunge)
            {
                // A sub-boss only loses an attack that is still winding up, and only to a heavy hit.
                bool keepsAttacking = IsElite && !(_state == EnemyBrainState.Startup && (hit.Attack.isHeavy || hit.Attack.breaksGuard));
                if (!keepsAttacking)
                {
                    CancelActiveAttack();
                    ReleaseSlot();
                    _state = EnemyBrainState.IdleOrMove;
                    _cooldownTimer = Mathf.Max(_cooldownTimer, Tuning.interruptedCooldownSeconds);
                    SkipInterruptedChain();
                }
            }
            else if (_state == EnemyBrainState.IdleOrMove && def != null && def.canGuard && !guarded
                     && !hit.Attack.breaksGuard && !hit.Attack.isHeavy && !_health.IsDead)
            {
                // Chance to raise guard after taking a light jab so player learns to Charge / Feint / Grab
                if (UnityEngine.Random.value <= def.guardChance)
                {
                    EnterGuardState();
                }
            }

            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Trúng {hit.Attack.displayName} (-{finalDamage}, còn {_health.CurrentHealth}/{_health.MaxHealth})");
        }

        private void HandleStaggered(float seconds)
        {
            _lostStanceTimer = Mathf.Max(_lostStanceTimer, seconds);
            if (_state == EnemyBrainState.Breathing) return;
            bool wasAttacking = _state == EnemyBrainState.Startup || _state == EnemyBrainState.Active;
            CancelActiveAttack();
            ReleaseSlot();
            if (IsCombatActive)
            {
                _state = EnemyBrainState.IdleOrMove;
                _cooldownTimer = Mathf.Max(_cooldownTimer, Tuning.staggeredCooldownSeconds);
                if (wasAttacking) SkipInterruptedChain();
            }
            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Mất thế {seconds:F1}s — bấm K để vật (+30% lợi thế)!");
        }

        private void HandleDied()
        {
            ReleaseSlot();
            CancelActiveAttack();
            _state = EnemyBrainState.Dead;
            if (_hurtboxCollider != null) _hurtboxCollider.enabled = false;
            if (_motor != null)
            {
                _motor.SetHorizontalInput(0f);
                _motor.SetMovementLocked(true);
            }
            if (visualRoot != null)
            {
                visualRoot.localScale = StandingScale;
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
            ReportDefeatedOnce();
        }

        private void Update()
        {
            if (_state == EnemyBrainState.Dead || _state == EnemyBrainState.Grappled) return;

            float dt = Time.deltaTime;
            if (_lostStanceTimer > 0f) _lostStanceTimer -= dt;

            // Runs through hitstun: being hit must not make the rest or the fall longer (SPEC_M2 §1.3).
            if (_state == EnemyBrainState.Breathing || _state == EnemyBrainState.KnockedDown)
            {
                TickRest(dt);
                return;
            }

            // M1-08: Surrendered kneeling (3s) -> Leave unharmed (+1 Tâm) -> Flee off-screen
            if (_state == EnemyBrainState.SurrenderedKneeling)
            {
                _stateTimer -= dt;
                if (_stateTimer <= 0f)
                {
                    if (TamService.Active != null)
                    {
                        TamService.Active.RecordLeaveSurrendered();
                    }
                    EnterFleeState();
                    M0DebugState.PushFrameLog($"[{GetDisplayName()}] Đứng dậy bỏ chạy (+1 Tâm)!");
                }
                return;
            }

            if (_state == EnemyBrainState.Fleeing)
            {
                _fleeTimer -= dt;
                float fleeSpeed = def != null ? def.fleeSpeedFactor : 1.15f;
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(_fleeDirection * fleeSpeed);
                if (_fleeTimer <= 0f)
                {
                    gameObject.SetActive(false);
                }
                return;
            }

            if (playerTarget == null)
            {
                GameObject playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null) playerTarget = playerObj.transform;
                else return;
            }

            if (_health.IsInHitstun)
            {
                _motor.SetMovementLocked(true);
                _motor.SetHorizontalInput(0f);
                return;
            }

            if (_cooldownTimer > 0f) _cooldownTimer -= dt;

            switch (_state)
            {
                case EnemyBrainState.IdleOrMove:
                    TickIdleOrMove();
                    break;

                case EnemyBrainState.Guarding:
                    _motor.SetMovementLocked(true);
                    _motor.SetHorizontalInput(0f);
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        if (guardShieldVisual != null) guardShieldVisual.enabled = false;
                        _state = EnemyBrainState.IdleOrMove;
                    }
                    break;

                case EnemyBrainState.FeintOpened:
                    _motor.SetMovementLocked(true);
                    _motor.SetHorizontalInput(0f);
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        if (telegraphIndicator != null) telegraphIndicator.enabled = false;
                        _state = EnemyBrainState.IdleOrMove;
                    }
                    break;

                case EnemyBrainState.Startup:
                    _stateTimer -= dt;
                    if (_stateTimer <= TimerEpsilon)
                    {
                        EnterActivePhase();
                    }
                    break;

                case EnemyBrainState.Active:
                    ProbeCrouchDodge();
                    _stateTimer -= dt;
                    if (_stateTimer <= TimerEpsilon)
                    {
                        EnterRecoveryPhase();
                    }
                    break;

                case EnemyBrainState.Recovery:
                    _stateTimer -= dt;
                    if (_stateTimer <= TimerEpsilon)
                    {
                        if (HasPattern)
                        {
                            FinishPatternStep();
                        }
                        else if (IsEliteWrestler)
                        {
                            // Recovery of a lunge that never latched on.
                            ReleaseSlot();
                            _state = EnemyBrainState.IdleOrMove;
                            EndGrabAttempt();
                        }
                        else if (!_inSecondComboHit && def != null && def.archetype == EnemyArchetype.TayKhong && def.secondaryAttack != null)
                        {
                            _inSecondComboHit = true;
                            StartMeleeAttack(def.secondaryAttack);
                        }
                        else
                        {
                            _inSecondComboHit = false;
                            ReleaseSlot();
                            _state = EnemyBrainState.IdleOrMove;
                            _cooldownTimer = def != null ? def.attackCooldownSeconds : 1.6f;
                        }
                    }
                    break;

                case EnemyBrainState.GrabWarning:
                    _motor.SetMovementLocked(true);
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        EnterGrabLunge();
                    }
                    break;

                case EnemyBrainState.GrabLunge:
                    TickGrabLunge(dt);
                    break;
            }
        }

        private void TickIdleOrMove()
        {
            if (def == null) return;
            if (_breathPending)
            {
                EnterBreathing();
                return;
            }

            float dx = playerTarget.position.x - transform.position.x;
            float absDx = Mathf.Abs(dx);
            int dir = dx >= 0f ? 1 : -1;

            if (absDx > def.detectRange)
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(0f);
                return;
            }

            // Ranged mud thrower retreats if Truong closes in too tightly
            if (def.retreatRange > 0f && absDx < def.retreatRange)
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(-dir * def.moveSpeedFactor * Tuning.retreatSpeedScale);
                return;
            }

            float engageDist = def.archetype == EnemyArchetype.Vat ? def.grabLungeRange : def.attackRange;
            bool inAttackRange = absDx <= engageDist;

            // If outside preferred range, move closer; if waiting for attack slot, hold readable perimeter spacing
            if (!inAttackRange)
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(dir * def.moveSpeedFactor);
                return;
            }

            _motor.SetFacingDirection(dir);
            _motor.SetHorizontalInput(0f);
            _motor.SetMovementLocked(true);

            if (_cooldownTimer > 0f) return;

            // Respect EnemyDirector simultaneous attacker limit (3/4/5 normally, 1 while Truong is grappling)
            if (EnemyDirector.Active != null && !EnemyDirector.Active.TryAcquireAttackSlot(this))
            {
                // Hold perimeter patiently without piling on
                if (absDx < def.preferredRange + Tuning.waitSlotSpacingPadding)
                {
                    _motor.SetMovementLocked(false);
                    _motor.SetHorizontalInput(-dir * def.moveSpeedFactor * Tuning.waitSlotBackOffScale);
                }
                return;
            }
            _hasAttackSlot = true;

            if (def.archetype == EnemyArchetype.Vat)
            {
                StartGrabWarning();
            }
            else if (HasPattern)
            {
                StartPatternStep();
            }
            else if (def.primaryAttack != null)
            {
                _inSecondComboHit = false;
                StartMeleeAttack(def.primaryAttack);
            }
        }

        // --- Sub-boss (SPEC_M2 §1 and §3) ---

        /// <summary>After one grab of a wrestler sub-boss: grab again, or breathe once the run is over.</summary>
        private void EndGrabAttempt()
        {
            if (_grabsDone <= 0) return;
            if (def.elite.NeedsAnotherGrab(_grabsDone))
            {
                _cooldownTimer = def.elite.nextGrabDelaySeconds;
                return;
            }
            _grabsDone = 0;
            _cooldownTimer = def.attackCooldownSeconds;
            _breathPending = true;
        }

        private void StartPatternStep()
        {
            AttackDef attack = def.elite.pattern[_pattern.Index].attack;
            if (attack == null)
            {
                Debug.LogError($"[{GetDisplayName()}] Pattern step {_pattern.Index} has no AttackDef", this);
                FinishPatternStep();
                return;
            }
            StartMeleeAttack(attack);
        }

        private void FinishPatternStep()
        {
            bool chain = def.elite.pattern[_pattern.Index].chainNext;
            bool wrapped = _pattern.Advance(def.elite.pattern.Length);
            if (chain && !wrapped)
            {
                StartPatternStep();
                return;
            }

            ReleaseSlot();
            _cooldownTimer = def.attackCooldownSeconds;
            if (wrapped) EnterBreathing();
            else _state = EnemyBrainState.IdleOrMove;
        }

        private void SkipInterruptedChain()
        {
            // Cut off on the last attack: he still owes the breath, taken once the stagger ends.
            if (HasPattern && _pattern.SkipChain(def.elite.pattern)) _breathPending = true;
        }

        private void EnterBreathing()
        {
            _breathPending = false;
            _state = EnemyBrainState.Breathing;
            _stateTimer = def.elite.breathSeconds;
            if (telegraphIndicator != null)
            {
                telegraphIndicator.enabled = true;
                telegraphIndicator.transform.localRotation = Quaternion.identity;
                telegraphIndicator.transform.localScale = new Vector3(0.9f, 0.15f, 1f);
                telegraphIndicator.color = DongHoPalette.TrangDiep;
            }
            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Thở {_stateTimer:F1}s: đánh hoặc bấm K để vật!");
        }

        private void EnterKnockedDown(int direction)
        {
            _state = EnemyBrainState.KnockedDown;
            _stateTimer = def.elite.knockdownSeconds;
            int dir = direction >= 0 ? 1 : -1;
            _motor.SetMovementLocked(true);
            _motor.SetHorizontalInput(0f);
            if (visualRoot != null) visualRoot.localRotation = Quaternion.Euler(0f, 0f, 90f);
            _health.ApplyDirectDamage(EliteRules.ClampThrowDamage(_health.CurrentHealth, def.elite.throwDamage),
                dir * Tuning.thrownKnockbackSpeed, 0f, false);
            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Bị quật ngã nhưng còn sức ({_health.CurrentHealth}/{_health.MaxHealth})");
        }

        private void TickRest(float dt)
        {
            _motor.SetMovementLocked(true);
            _motor.SetHorizontalInput(0f);
            _stateTimer -= dt;
            if (_stateTimer > 0f) return;

            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (visualRoot != null) visualRoot.localRotation = Quaternion.identity;
            _state = EnemyBrainState.IdleOrMove;
        }

        private void DropWeapon()
        {
            if (def == null || def.dropWeapon == null) return;
            var body = visualRoot != null ? visualRoot.GetComponentInChildren<SpriteRenderer>(true) : null;
            _droppedWeapon = WeaponPickup2D.Spawn(def.dropWeapon, def.dropWeapon.maxDurability, transform.position, body != null ? body.sprite : null);
        }

        private void StartMeleeAttack(AttackDef attack)
        {
            _currentAttack = attack;
            _state = EnemyBrainState.Startup;
            _stateTimer = attack.StartupSeconds + TimerCarry;
            _motor.SetMovementLocked(true);

            if (telegraphIndicator != null)
            {
                telegraphIndicator.enabled = true;
                ApplyTelegraphShape(attack.height);
            }
        }

        private void EnterActivePhase()
        {
            if (_currentAttack == null)
            {
                ReleaseSlot();
                _state = EnemyBrainState.IdleOrMove;
                return;
            }

            _state = EnemyBrainState.Active;
            _stateTimer = _currentAttack.ActiveSeconds + TimerCarry;
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;

            if (def != null && def.archetype == EnemyArchetype.NemBun && mudProjectile != null)
            {
                Vector2 origin = (Vector2)transform.position + new Vector2(_motor.FacingDirection * Tuning.mudSpawnOffset.x, Tuning.mudSpawnOffset.y);
                mudProjectile.Launch(
                    origin,
                    _motor.FacingDirection,
                    _currentAttack,
                    gameObject,
                    def.projectileSpeed,
                    def.projectileLifetime,
                    def.mudSlowMultiplier,
                    def.mudSlowSeconds);
                return;
            }

            if (def != null && def.lungeSpeed > 0f && _motor != null)
            {
                _motor.ApplyKnockback(_motor.FacingDirection * def.lungeSpeed);
            }

            if (hitbox != null)
            {
                hitbox.Activate(_currentAttack, gameObject, _motor.FacingDirection, isFromEnemy: true);
            }

            _dodgeNotified = false;
            ProbeCrouchDodge();
        }

        private void ProbeCrouchDodge()
        {
            if (_dodgeNotified || playerTarget == null || _currentAttack == null || _currentAttack.height != AttackHeight.Cao) return;
            if (def != null && def.archetype == EnemyArchetype.NemBun) return;
            if (!playerTarget.TryGetComponent(out FighterMotor targetMotor) || !targetMotor.IsCrouching || targetMotor.Config == null) return;
            if (!playerTarget.TryGetComponent(out HealthComponent targetHealth) || targetHealth.IsDead || targetHealth.IsInvulnerable) return;
            if (!CrouchDodgeRules.WouldHitStanding(transform.position, _motor.FacingDirection, _currentAttack.hitboxOffset,
                    _currentAttack.hitboxSize, playerTarget.position, targetMotor.Config.standingWidth, targetMotor.Config.standingHeight)) return;

            _dodgeNotified = true;
            targetHealth.NotifyCrouchDodge(new HitInfo(_currentAttack, gameObject, _motor.FacingDirection, true));
        }

        private void EnterRecoveryPhase()
        {
            _state = EnemyBrainState.Recovery;
            _stateTimer = (_currentAttack != null ? _currentAttack.RecoverySeconds : 0.25f) + TimerCarry;
            if (hitbox != null) hitbox.Deactivate();
        }

        private void StartGrabWarning()
        {
            _state = EnemyBrainState.GrabWarning;
            if (IsEliteWrestler) _grabsDone++;
            DifficultySettings diff = M0DebugState.CurrentDifficultySettings;
            _stateTimer = GrappleCalculator.GetEnemyGrabWarningSeconds(diff);

            if (telegraphIndicator != null)
            {
                telegraphIndicator.enabled = true;
                ApplyTelegraphShape(AttackHeight.Nam);
            }

            if (DrumCueService.Active != null)
            {
                DrumCueService.Active.TriggerCue(DrumCueType.VaoThe, transform, _stateTimer);
            }

            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Trống báo sắp nắm ({_stateTimer:F2}s) — Nhảy/Lùi để tránh!");
        }

        private void EnterGrabLunge()
        {
            _state = EnemyBrainState.GrabLunge;
            _stateTimer = def != null ? def.grabLungeDuration : 0.35f;
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (_motor != null)
            {
                _motor.SetMovementLocked(false);
                _motor.ApplyKnockback(_motor.FacingDirection * (def != null ? def.grabLungeSpeed : 5.5f));
            }
        }

        private void TickGrabLunge(float dt)
        {
            _stateTimer -= dt;

            // Hold the lunge at constant speed for the whole duration. A single knockback impulse decays
            // (MovementConfig.knockbackDeceleration) after ~0.84 u, which never closes the 2.2 u engage gap to the contact range.
            if (_motor != null && def != null)
            {
                _motor.ApplyKnockback(_motor.FacingDirection * def.grabLungeSpeed);
            }

            if (playerTarget != null && GrappleSystem.Active != null)
            {
                float absDx = Mathf.Abs(playerTarget.position.x - transform.position.x);
                float absDy = Mathf.Abs(playerTarget.position.y - transform.position.y);
                float contactX = def != null ? def.grabContactRangeX : 1.25f;
                float contactY = def != null ? def.grabContactRangeY : 0.9f;
                if (absDx <= contactX && absDy <= contactY)
                {
                    if (GrappleSystem.Active.TryStartEnemyGrab(this))
                    {
                        return;
                    }
                }
            }

            if (_stateTimer <= 0f)
            {
                ReleaseSlot();
                _state = EnemyBrainState.Recovery;
                _stateTimer = Tuning.missedLungeRecoverySeconds;
                if (_motor != null)
                {
                    _motor.ApplyKnockback(0f);
                    _motor.SetMovementLocked(true);
                }
            }
        }

        private void EnterGuardState()
        {
            _state = EnemyBrainState.Guarding;
            _stateTimer = def != null ? def.guardDurationSeconds : 0.75f;
            if (guardShieldVisual != null)
            {
                guardShieldVisual.enabled = true;
                guardShieldVisual.color = new Color(DongHoPalette.VangHoaHoe.r, DongHoPalette.VangHoaHoe.g, DongHoPalette.VangHoaHoe.b, 0.75f);
            }
            M0DebugState.PushFrameLog($"[{GetDisplayName()}] Đưa tay đỡ! (Tụ lực phá đỡ, Nhử bằng L, hoặc Vật bằng K)");
        }

        private void EnterFleeState()
        {
            _state = EnemyBrainState.Fleeing;
            _fleeTimer = Tuning.fleeDurationSeconds;
            if (_hurtboxCollider != null) _hurtboxCollider.enabled = false;
            if (visualRoot != null)
            {
                visualRoot.localScale = StandingScale;
                visualRoot.localRotation = Quaternion.identity;
            }
        }

        private void CancelActiveAttack()
        {
            if (hitbox != null) hitbox.Deactivate();
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (guardShieldVisual != null) guardShieldVisual.enabled = false;
        }

        private void ReleaseSlot()
        {
            if (!_hasAttackSlot) return;
            _hasAttackSlot = false;
            if (EnemyDirector.Active != null)
            {
                EnemyDirector.Active.ReleaseAttackSlot(this);
            }
        }

        private void ReportDefeatedOnce()
        {
            if (_defeatReported) return;
            _defeatReported = true;
            DropWeapon();
            OnEnemyDefeated?.Invoke(this);
        }

        private string GetDisplayName() => def != null ? def.displayName : name;

        private void ApplyTelegraphShape(AttackHeight height)
        {
            // Distinct shape + Dong Ho color per AttackHeight (colorblind-safe per GDD v2 §4.2)
            telegraphIndicator.transform.localRotation = Quaternion.identity;
            switch (height)
            {
                case AttackHeight.Cao:
                    telegraphIndicator.transform.localScale = new Vector3(1.2f, 0.24f, 1f);
                    telegraphIndicator.color = DongHoPalette.VangHoaHoe;
                    break;
                case AttackHeight.Thap:
                    telegraphIndicator.transform.localScale = new Vector3(0.24f, 0.9f, 1f);
                    telegraphIndicator.color = DongHoPalette.XanhLa;
                    break;
                case AttackHeight.Nam:
                    telegraphIndicator.transform.localScale = new Vector3(0.85f, 0.45f, 1f);
                    telegraphIndicator.color = DongHoPalette.DoSon;
                    break;
                case AttackHeight.ChopDo:
                    telegraphIndicator.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    telegraphIndicator.transform.localScale = new Vector3(0.68f, 0.68f, 1f);
                    telegraphIndicator.color = DongHoPalette.DoSon;
                    break;
                default: // Giua
                    telegraphIndicator.transform.localScale = new Vector3(0.50f, 0.50f, 1f);
                    telegraphIndicator.color = DongHoPalette.VangHoaHoe;
                    break;
            }
        }
    }
}
