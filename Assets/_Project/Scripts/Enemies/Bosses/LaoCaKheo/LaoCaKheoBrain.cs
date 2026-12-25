using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M6-03: Lão Cà Kheo. Phase 1: blows from above and long strides over Truong; only Low hits on the stilts count.
    /// Phase 2: off balance in the tide at half speed until thrown, or until he finds his footing again.
    /// LaoCaKheoArenaSection starts, restarts and ends the fight.
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(BossPhaseController))]
    public class LaoCaKheoBrain : MonoBehaviour, IGrappleTarget, IHitReactionModifier, IGrappleThrowOutcome, IEnemyGuardProvider
    {
        /// <summary>Height of the footrests: his body is drawn this far above the ground in phase 1.</summary>
        public const float StiltHeight = 2f;
        private const float OffBalanceHeight = 0.6f;
        private const float KneelHeightScale = 0.55f;

        [SerializeField] private LaoCaKheoConfig config;
        [SerializeField] private PlayerController player;
        [SerializeField] private Hitbox2D hitbox;
        [SerializeField] private BoxCollider2D hurtbox;
        [SerializeField] private Transform visualRoot;
        [Tooltip("Body and staff, without the stilts.")]
        [SerializeField] private Transform riderVisual;
        [SerializeField] private GameObject stiltsVisual;
        [SerializeField] private SpriteRenderer telegraph;
        [SerializeField] private float minX;
        [SerializeField] private float maxX;

        private FighterMotor _motor;
        private HealthComponent _health;
        private BossPhaseController _phases;
        private HealthComponent _playerHealth;
        private LaoCaKheoFight _fight;

        private LaoCaKheoState _state = LaoCaKheoState.Dormant;
        private LaoCaKheoMove _move;
        private float _stateTimer;
        private float _restTimer;
        private float _lostStanceTimer;
        private int _blowsSinceStride;
        private float _strideTargetX;

        public LaoCaKheoConfig Config => config;
        public LaoCaKheoState State => _state;
        /// <summary>Null before the first fight.</summary>
        public LaoCaKheoFight Fight => _fight;
        public bool IsOffBalance => _fight != null && _fight.Stage == LaoCaKheoStage.OffBalance;
        /// <summary>True after the first hit on the stilts; the HUD stops explaining them.</summary>
        public bool StiltsWereHit { get; private set; }

        public bool IsFighting => _state != LaoCaKheoState.Dormant && _state != LaoCaKheoState.Kneeling
            && _state != LaoCaKheoState.Dead;

        /// <summary>Raised once when he loses. Arg: true when thrown (spared), false when knocked out.</summary>
        public event Action<bool> OnDefeated;

        // IGrappleTarget
        public Transform Transform => transform;
        public HealthComponent Health => _health;
        public float BodyHalfWidth => _motor != null && _motor.Config != null ? _motor.Config.standingWidth * 0.5f : 0.5f;
        public bool IsAttackActive => _state == LaoCaKheoState.Active;
        /// <summary>"Mất thế" from a parry only: tottering gives no +30% advantage.</summary>
        public bool IsStaggered => _lostStanceTimer > 0f && _state == LaoCaKheoState.LostStance;
        public bool CanBeGrappled => _fight != null && LaoCaKheoRules.CanBeGrappled(_fight.Stage, _state)
            && !_health.IsDead && _motor.IsGrounded;

        // IHitReactionModifier
        public bool IgnoresHits => LaoCaKheoRules.IgnoresHits(_state);

        private float Speed => IsOffBalance ? config.offBalanceSpeed : 1f;

        public void Configure(LaoCaKheoConfig bossConfig, PlayerController target, Hitbox2D hitboxRef, BoxCollider2D hurtboxRef,
            Transform visual, Transform rider, GameObject stilts, SpriteRenderer telegraphIcon, float leftX, float rightX)
        {
            config = bossConfig;
            player = target;
            hitbox = hitboxRef;
            hurtbox = hurtboxRef;
            visualRoot = visual;
            riderVisual = rider;
            stiltsVisual = stilts;
            telegraph = telegraphIcon;
            minX = leftX;
            maxX = rightX;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            _phases = GetComponent<BossPhaseController>();
            BossTelegraph.Hide(telegraph);

            if (config == null || player == null || config.boCon == null)
            {
                Debug.LogError("[LaoCaKheoBrain] Missing config, attack or player; run M6StageBuilder again", this);
                enabled = false;
                return;
            }
            _playerHealth = player.GetComponent<HealthComponent>();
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

        // --- Called by LaoCaKheoArenaSection ---

        /// <summary>New fight: phase 1, full HP, full Vững.</summary>
        public void BeginFight(Vector2 spawnPosition)
        {
            StopFight();
            _phases.ResetEncounter();
            _fight = new LaoCaKheoFight(config.maxBalance, config.recoveredBalance, config.offBalanceSeconds, _health.MaxHealth);
            StiltsWereHit = false;
            StandAt(spawnPosition);
        }

        /// <summary>After Truong dies: the current phase again, with the Vững and HP it began with.</summary>
        public void RestartCurrentPhase(Vector2 spawnPosition)
        {
            StopFight();
            _fight.RestartPhase();
            _health.HealFull();
            _health.SetCurrentHealth(_fight.PhaseStartHealth);
            StandAt(spawnPosition);
        }

        /// <summary>Freezes him with hitbox, icon and grapple switched off. A lost fight stays lost.</summary>
        public void StopFight()
        {
            ReleaseTruong();
            CancelAttack();
            if (_state != LaoCaKheoState.Kneeling && _state != LaoCaKheoState.Dead) _state = LaoCaKheoState.Dormant;
        }

        private void StandAt(Vector2 position)
        {
            _blowsSinceStride = 0;
            _motor.ClearSlow();
            _motor.TeleportTo(position);
            EnterApproach(config.restBetweenMovesSeconds);
        }

        // --- Hits ---

        /// <summary>On stilts anything but a Low hit glances off.</summary>
        public bool TryEvaluateEnemyGuard(in HitInfo hit, int defenderFacing, out float damageReduction, out bool guardBroken)
        {
            damageReduction = 1f;
            guardBroken = false;
            return !IsOffBalance && !LaoCaKheoRules.ShakesStilts(LaoCaKheoStage.OnStilts, hit.Attack.height);
        }

        public HitReaction ModifyHitReaction(in HitInfo hit, HitReaction normal)
        {
            if (!IsOffBalance) return new HitReaction(0f, 0f);
            if (_state == LaoCaKheoState.LostStance) return normal;
            // Phase 2: normal hits push him back but only heavy ones make him flinch.
            return new HitReaction(IsHeavy(hit) && !IsAttackActive ? config.heavyFlinchSeconds : 0f, normal.KnockbackScale);
        }

        private static bool IsHeavy(in HitInfo hit) => hit.Attack.isHeavy || hit.Attack.breaksGuard;

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parried)
        {
            if (_fight == null || !IsFighting) return;

            if (IsOffBalance)
            {
                if (IsHeavy(hit) && _state == LaoCaKheoState.Startup) EnterApproach(config.restBetweenMovesSeconds);
                return;
            }

            // Phase 1 never costs HP. This runs before HealthComponent looks for a knock-out.
            _health.SetCurrentHealth(_fight.PhaseStartHealth);
            if (_state != LaoCaKheoState.Striding) _motor.ApplyKnockback(0f);
            if (!LaoCaKheoRules.ShakesStilts(_fight.Stage, hit.Attack.height)) return;

            StiltsWereHit = true;
            if (_fight.HitStilts(hit.EffectiveDamage * config.balancePerDamage, _health.CurrentHealth))
            {
                M0DebugState.PushFrameLog("[Lão Cà Kheo] Vững về 0, thủy triều lên: chới với!");
                EnterLostStance(config.toppleSeconds);
            }
        }

        private void HandleStaggered(float seconds)
        {
            if (!LaoCaKheoRules.CanBeStaggered(_state)) return;
            _lostStanceTimer = Mathf.Max(_lostStanceTimer, seconds);
            if (_state == LaoCaKheoState.LostStance && _stateTimer >= seconds) return;
            EnterLostStance(seconds);
        }

        private void HandleDied()
        {
            if (_state == LaoCaKheoState.Dead) return;
            ReleaseTruong();
            Lose(LaoCaKheoState.Dead);
        }

        // --- Grapple ---

        /// <summary>
        /// His own rule instead of an HP threshold: he can only be grabbed off balance, and any throw then ends it.
        /// </summary>
        public GrappleThrowOutcome ResolveThrowOutcome() => GrappleThrowOutcome.SpareBoss;

        public void OnGrappleEntered(Transform grappler)
        {
            CancelAttack();
            _state = LaoCaKheoState.Grappled;
            _lostStanceTimer = 0f;
            _motor.SetFacingDirection(grappler.position.x >= transform.position.x ? 1 : -1);
            Hold();
        }

        public void OnGrappleLostThrownByPlayer(int throwDirection)
        {
            if (_state != LaoCaKheoState.Grappled) return;
            _motor.ApplyKnockback((throwDirection >= 0 ? 1 : -1) * config.thrownKnockbackSpeed);
            Lose(LaoCaKheoState.Kneeling);
        }

        public void OnGrappleWonAgainstPlayer(int pushDirection)
        {
            if (_state == LaoCaKheoState.Grappled) EnterApproach(config.restAfterGrappleSeconds);
        }

        public void OnGrappleReleased(bool staggerEnemy, float staggerSeconds, int pushDirection)
        {
            if (_state != LaoCaKheoState.Grappled) return;
            EnterApproach(config.restAfterGrappleSeconds);
            _motor.ApplyKnockback(pushDirection * config.grappleReleaseKnockbackSpeed);
            if (staggerEnemy) _health.ApplyStagger(staggerSeconds);
        }

        // --- Update ---

        private void Update()
        {
            if (!IsFighting) return;
            float dt = Time.deltaTime;
            ApplyPose();
            if (_lostStanceTimer > 0f) _lostStanceTimer -= dt;
            // The 30 seconds wait while the two are wrestling, so a grapple is never cut off.
            if (_state == LaoCaKheoState.Grappled) return;

            _fight.Tick(dt);
            if (_fight.HasRegainedFooting && _state != LaoCaKheoState.Active)
            {
                EnterSteadying();
                return;
            }

            if (_state == LaoCaKheoState.Approach)
            {
                TickApproach(dt);
                return;
            }

            if (_state == LaoCaKheoState.Recovery && _health.IsInHitstun) return;
            _stateTimer -= dt;
            if (_state == LaoCaKheoState.Striding) TickStride();
            Hold();
            if (_stateTimer <= 0f) FinishState();
        }

        private void FinishState()
        {
            switch (_state)
            {
                case LaoCaKheoState.Startup:
                    if (_move == LaoCaKheoMove.BuocDai) EnterStride();
                    else EnterActive();
                    break;
                case LaoCaKheoState.Active:
                    CancelAttack();
                    EnterRecovery(config.boCon.RecoverySeconds / Speed);
                    break;
                case LaoCaKheoState.Striding:
                    _motor.ApplyKnockback(0f);
                    FacePlayer();
                    EnterRecovery(config.strideRecoverySeconds);
                    break;
                default:
                    EnterApproach(config.restBetweenMovesSeconds);
                    break;
            }
        }

        private void EnterApproach(float restSeconds)
        {
            CancelAttack();
            _lostStanceTimer = 0f;
            _state = LaoCaKheoState.Approach;
            _restTimer = restSeconds / Speed;
            ApplyPose();
        }

        private void TickApproach(float dt)
        {
            _restTimer -= dt;
            if (_health.IsInHitstun || _playerHealth.IsDead)
            {
                Hold();
                return;
            }

            float dx = player.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > config.approachRange)
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput((dx >= 0f ? 1 : -1) * config.moveSpeedFactor * Speed);
                return;
            }

            FacePlayer();
            Hold();
            if (_restTimer <= 0f) StartMove();
        }

        private void StartMove()
        {
            bool hasRoom = TryAimStride();
            _move = LaoCaKheoRules.NextMove(_fight.Stage, _blowsSinceStride, config.blowsPerStride, hasRoom);
            _state = LaoCaKheoState.Startup;
            if (_move == LaoCaKheoMove.BuocDai)
            {
                _blowsSinceStride = 0;
                _stateTimer = config.strideWindupSeconds;
                ShowIcon(new Vector2(1.2f, 0.2f), 0f, DongHoPalette.TrangDiep);
                return;
            }

            _blowsSinceStride++;
            _stateTimer = config.boCon.StartupSeconds / Speed;
            // ChopDo: a red diamond that throbs, so it does not depend on colour alone (GDD v2 §4.2).
            ShowIcon(new Vector2(0.8f, 0.8f), 45f, DongHoPalette.DoSon);
        }

        private void EnterActive()
        {
            BossTelegraph.Hide(telegraph);
            _state = LaoCaKheoState.Active;
            _stateTimer = config.boCon.ActiveSeconds;
            // Last: a parry inside Activate already moves him to LostStance.
            if (hitbox != null) hitbox.Activate(config.boCon, gameObject, _motor.FacingDirection, isFromEnemy: true);
        }

        private void EnterRecovery(float seconds)
        {
            _state = LaoCaKheoState.Recovery;
            _stateTimer = seconds;
        }

        private bool TryAimStride()
        {
            return LaoCaKheoRules.TryGetStrideLanding(transform.position.x, player.transform.position.x,
                config.strideLandingDistance, config.strideMinDistance, minX, maxX, out _strideTargetX);
        }

        private void EnterStride()
        {
            BossTelegraph.Hide(telegraph);
            if (!TryAimStride()) // Truong backed up to the wall during the wind-up
            {
                EnterApproach(config.restBetweenMovesSeconds);
                return;
            }

            _state = LaoCaKheoState.Striding;
            _stateTimer = config.strideSeconds;
            _motor.SetFacingDirection(_strideTargetX >= transform.position.x ? 1 : -1);
            TickStride();
        }

        /// <summary>Aims at the landing spot again every frame because the motor makes knockback speed decay.</summary>
        private void TickStride()
        {
            float distance = _strideTargetX - transform.position.x;
            _motor.ApplyKnockback(distance / Mathf.Max(Time.fixedDeltaTime, _stateTimer));
        }

        private void EnterLostStance(float seconds)
        {
            CancelAttack();
            _state = LaoCaKheoState.LostStance;
            _stateTimer = seconds;
            Hold();
            ApplyPose();
            if (telegraph != null) telegraph.transform.localRotation = Quaternion.identity; // the blow icon is a diamond
            BossTelegraph.ShowOpening(telegraph);
        }

        private void EnterSteadying()
        {
            CancelAttack();
            _fight.RegainFooting(_health.CurrentHealth);
            _blowsSinceStride = 0;
            _lostStanceTimer = 0f;
            _state = LaoCaKheoState.Steadying;
            _stateTimer = config.steadySeconds;
            Hold();
            ApplyPose();
            M0DebugState.PushFrameLog("[Lão Cà Kheo] Đứng vững lại, quay về pha 1");
        }

        private void Lose(LaoCaKheoState endState)
        {
            CancelAttack();
            _state = endState;
            hurtbox.enabled = false;
            Hold();
            ApplyPose();
            bool spared = endState == LaoCaKheoState.Kneeling;
            M0DebugState.PushFrameLog(spared ? "[Lão Cà Kheo] Quỳ chịu thua" : "[Lão Cà Kheo] Bị đánh gục");
            OnDefeated?.Invoke(spared);
        }

        // --- Shared clean-up ---

        /// <summary>Switches off everything a move may have left on, whatever interrupted it.</summary>
        private void CancelAttack()
        {
            if (hitbox != null) hitbox.Deactivate();
            BossTelegraph.Hide(telegraph);
            if (_state == LaoCaKheoState.Striding) _motor.ApplyKnockback(0f);
        }

        /// <summary>Ends a grapple he is part of so Truong is not left locked in it.</summary>
        private void ReleaseTruong()
        {
            if (_state != LaoCaKheoState.Grappled) return;
            _state = LaoCaKheoState.Dormant; // the grapple callbacks below must not restart him
            GrappleSystem grapple = GrappleSystem.Active;
            if (grapple != null && ReferenceEquals(grapple.ActiveTarget, this)) grapple.CancelGrapple(staggerEnemy: false);
        }

        private void Hold()
        {
            _motor.SetHorizontalInput(0f);
            _motor.SetMovementLocked(true);
        }

        private void FacePlayer() => _motor.SetFacingDirection(player.transform.position.x >= transform.position.x ? 1 : -1);

        /// <summary>Hurtbox and grey-box pose for the current phase and state.</summary>
        private void ApplyPose()
        {
            bool onStilts = !IsOffBalance;
            bool lost = _state == LaoCaKheoState.Kneeling || _state == LaoCaKheoState.Dead;

            if (!lost)
            {
                Vector2 size = onStilts ? config.stiltHurtboxSize : config.bodyHurtboxSize;
                hurtbox.size = size;
                hurtbox.offset = new Vector2(0f, size.y * 0.5f);
                hurtbox.enabled = true;
            }

            if (stiltsVisual != null) stiltsVisual.SetActive(!lost);
            if (riderVisual != null)
            {
                riderVisual.localPosition = new Vector3(0f, lost ? 0f : onStilts ? StiltHeight : OffBalanceHeight, 0f);
                riderVisual.localScale = new Vector3(1f, _state == LaoCaKheoState.Kneeling ? KneelHeightScale : 1f, 1f);
            }
            if (visualRoot != null)
            {
                float angle = _state == LaoCaKheoState.Dead ? 90f
                    : !onStilts && !lost ? Mathf.Sin(Time.time * 5f) * config.wobbleDegrees : 0f;
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
            if (telegraph != null && telegraph.enabled && _state == LaoCaKheoState.Startup && _move == LaoCaKheoMove.BoCon)
            {
                float pulse = 0.65f + 0.25f * Mathf.Sin(Time.time * 30f);
                telegraph.transform.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private void ShowIcon(Vector2 size, float angle, Color color)
        {
            if (telegraph == null) return;
            telegraph.transform.localScale = new Vector3(size.x, size.y, 1f);
            telegraph.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            telegraph.color = color;
            telegraph.enabled = true;
        }
    }
}
