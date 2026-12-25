using System;
using UnityEngine;

namespace HacHo
{
    public enum GrapplePhase
    {
        None = 0,
        Struggle = 1,
        SapNgaWindow = 2
    }

    /// <summary>
    /// M1-01 & M1-03: Traditional Vietnamese wrestling grapple loop matching GDD v2 §6.
    /// - K within 0.8u edge-to-edge reach (unarmed) enters grapple; fails if enemy is in Active attack frames.
    /// - Staggered enemies enter immediately with +30% advantage (M1-03).
    /// - Struggle 1..2s (VaoThe drum): mash J to build advantage.
    /// - SapNga drum: screen-space Left/Right/Down prompt; offensive = match direction ("Lấm Lưng Trắng Bụng",
    ///   +60 Nội khí, +Tâm, enemy surrenders); defensive = press opposite direction to escape (QuaNguy).
    /// </summary>
    public class GrappleSystem : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private GrappleConfig config;

        [Header("References")]
        [SerializeField] private LayerMask grappleTargetMask = ~0;

        private FighterMotor _motor;
        private HealthComponent _health;
        private InnerEnergy _innerEnergy;
        private ComboRunner _combo;
        private GuardSystem _guard;

        private IGrappleTarget _activeTarget;
        private GrapplePhase _phase = GrapplePhase.None;
        private bool _isPlayerInitiator;
        private float _advantage = 0.5f;
        private float _phaseTimer;
        private float _sapNgaTotalDuration;
        private int _roundsUsed;
        private GrappleDirection _promptDirection = GrappleDirection.None;
        private bool _wasHorizontalInputNeutral;
        private bool _wasVerticalInputNeutral;

        private readonly Collider2D[] _scanBuffer = new Collider2D[16];

        public static GrappleSystem Active { get; private set; }

        public bool IsGrappling => _phase != GrapplePhase.None && _activeTarget != null;
        public GrapplePhase Phase => _phase;
        public bool IsPlayerInitiator => _isPlayerInitiator;
        public float AdvantageNormalized => _advantage;
        public GrappleDirection PromptDirection => _promptDirection;
        public GrappleDirection RequiredDirection => GrappleCalculator.GetRequiredInputDirection(_promptDirection, _isPlayerInitiator);
        public float SapNgaRemainingSeconds => _phase == GrapplePhase.SapNgaWindow ? Mathf.Max(0f, _phaseTimer) : 0f;
        public float SapNgaTotalSeconds => _sapNgaTotalDuration;
        public IGrappleTarget ActiveTarget => _activeTarget;

        /// <summary>M2 weapon hook: set true when holding a weapon so K throws instead of grappling.</summary>
        public bool IsHoldingWeapon { get; set; }

        /// <summary>Effects of the moves learned at the rest village (GDD v2 §7.3).</summary>
        public GrappleMoveBonuses MoveBonuses { get; private set; }

        public void SetMoveBonuses(GrappleMoveBonuses bonuses) => MoveBonuses = bonuses;

        public event Action<bool> OnGrappleStateChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active = null;
        }

        public void Configure(GrappleConfig grappleConfig)
        {
            config = grappleConfig;
        }

        private void Awake()
        {
            Active = this;
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            _innerEnergy = GetComponent<InnerEnergy>();
            _combo = GetComponent<ComboRunner>();
            _guard = GetComponent<GuardSystem>();
        }

        private void OnEnable()
        {
            Active = this;
            if (_health != null) _health.OnDied += HandlePlayerDied;
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnDied -= HandlePlayerDied;
            if (IsGrappling) CancelGrapple(staggerEnemy: false);
            if (Active == this) Active = null;
        }

        /// <summary>
        /// Called when player presses K while unarmed. Searches for nearest grabbable target within 0.8u reach.
        /// </summary>
        public bool TryStartPlayerGrab()
        {
            if (IsGrappling || IsHoldingWeapon) return false;
            if (_health != null && (_health.IsDead || _health.IsInHitstun)) return false;
            if (_guard != null && (_guard.IsGuardBroken || _guard.IsGuarding)) return false;
            if (_motor != null && !_motor.IsGrounded) return false;
            if (_combo != null && _combo.IsAttacking) return false;

            float grabRange = config != null ? config.grabRange : 0.8f;
            float playerHalfWidth = _motor != null && _motor.Config != null ? _motor.Config.standingWidth * 0.5f : 0.5f;
            int facing = _motor != null ? _motor.FacingDirection : 1;

            IGrappleTarget bestTarget = FindNearestTarget(grabRange, playerHalfWidth, facing);
            if (bestTarget == null)
            {
                M0DebugState.LastAttackSummary = "Vật hụt (chưa sát địch trong 0,8 đv)";
                M0DebugState.PushFrameLog("[Vật] Bấm K ngoài tầm 0,8 đv");
                return false;
            }

            // GDD v2 §6.1: If enemy is currently executing Active attack frames, grab fails (Truong gets hit)
            if (bestTarget.IsAttackActive)
            {
                M0DebugState.LastAttackSummary = "Vật thất bại (địch đang ra đòn!)";
                M0DebugState.PushFrameLog("[Vật] Địch đang ra đòn -> không nắm được!");
                return false;
            }

            BeginGrapple(bestTarget, isPlayerInitiator: true, enemyWasStaggered: bestTarget.IsStaggered);
            return true;
        }

        /// <summary>
        /// Called by an enemy (e.g. linh_bong_vat) when its telegraphed grab lunge reaches Truong.
        /// Cannot grab Truong while airborne, invulnerable, already grappling, or dead.
        /// </summary>
        public bool TryStartEnemyGrab(IGrappleTarget enemyTarget)
        {
            if (enemyTarget == null || IsGrappling) return false;
            if (_health != null && (_health.IsDead || _health.IsInvulnerable)) return false;
            if (_motor != null && (!_motor.IsGrounded || _motor.IsCrouching)) return false;

            if (_guard != null) _guard.ResetGuard();

            BeginGrapple(enemyTarget, isPlayerInitiator: false, enemyWasStaggered: false);
            return true;
        }

        public void OnStruggleMashPressed()
        {
            if (!IsGrappling || _phase != GrapplePhase.Struggle) return;

            float gain = config != null ? config.playerMashGain : 0.08f;
            _advantage = Mathf.Clamp01(_advantage + gain);
        }

        public void FeedDirectionInput(Vector2 move, bool crouchPressed, bool jumpPressed)
        {
            if (!IsGrappling || _phase != GrapplePhase.SapNgaWindow) return;

            bool horizActive = Mathf.Abs(move.x) >= 0.5f;
            bool vertActive = Mathf.Abs(move.y) >= 0.5f || crouchPressed || jumpPressed;

            if (!horizActive) _wasHorizontalInputNeutral = true;
            if (!vertActive) _wasVerticalInputNeutral = true;

            GrappleDirection input = GrappleDirection.None;
            if (_wasHorizontalInputNeutral && move.x <= -0.5f)
            {
                input = GrappleDirection.Left;
            }
            else if (_wasHorizontalInputNeutral && move.x >= 0.5f)
            {
                input = GrappleDirection.Right;
            }
            else if (_wasVerticalInputNeutral && (move.y <= -0.5f || crouchPressed))
            {
                input = GrappleDirection.Down;
            }
            else if (_wasVerticalInputNeutral && (move.y >= 0.5f || jumpPressed))
            {
                input = GrappleDirection.Up;
            }

            if (input == GrappleDirection.None) return;

            ResolveSapNgaInput(input);
        }

        public void CancelGrapple(bool staggerEnemy)
        {
            if (_activeTarget != null)
            {
                int pushDir = _motor != null ? _motor.FacingDirection : 1;
                float stag = config != null ? config.escapeEnemyStaggerSeconds : 0.8f;
                _activeTarget.OnGrappleReleased(staggerEnemy, staggerEnemy ? stag : 0f, pushDir);
            }

            ClearGrappleState();
        }

        private void BeginGrapple(IGrappleTarget target, bool isPlayerInitiator, bool enemyWasStaggered)
        {
            // Drop a held J (tap-or-charge pending) so ComboRunner cannot keep charging during the grapple.
            if (_combo != null) _combo.CancelCurrentAttack();

            _activeTarget = target;
            _isPlayerInitiator = isPlayerInitiator;
            _roundsUsed = 0;

            float baseAdv = config != null ? config.baseStartingAdvantage : 0.5f;
            float stagBonus = config != null ? config.staggerAdvantageBonus : 0.3f;
            _advantage = isPlayerInitiator
                ? GrappleCalculator.CalculateStartingAdvantage(enemyWasStaggered, baseAdv, stagBonus)
                : Mathf.Clamp01(baseAdv - (config != null ? config.enemyGrabAdvantagePenalty : 0.1f));
            ChuKep kep = ChuKep.Active;
            float rhythm = kep != null ? kep.GrappleAdvantageMultiplier : 1f;
            _advantage = Mathf.Clamp01(_advantage * rhythm + MoveBonuses.struggleAdvantageBonus);

            // Align facing and wrestling stance distance
            float dx = target.Transform.position.x - transform.position.x;
            int dirToEnemy = dx >= 0f ? 1 : -1;
            if (_motor != null)
            {
                _motor.SetFacingDirection(dirToEnemy);
                _motor.SetCrouch(false);
                _motor.SetHorizontalInput(0f);
                _motor.SetMovementLocked(true);
            }

            float sep = config != null ? config.grappleSeparation : 1.05f;
            Vector3 enemyPos = target.Transform.position;
            enemyPos.x = transform.position.x + dirToEnemy * sep;
            // Move through the motor so the kinematic Rigidbody2D (interpolated) does not snap the enemy back.
            FighterMotor targetMotor = target.Transform.GetComponent<FighterMotor>();
            if (targetMotor != null) targetMotor.TeleportTo(enemyPos);
            else target.Transform.position = enemyPos;
            target.OnGrappleEntered(transform);

            EnterStrugglePhase(isFirstRound: true, enemyWasStaggered: enemyWasStaggered);
            if (EnemyDirector.Active != null) EnemyDirector.Active.EnforceAttackerCap();
            OnGrappleStateChanged?.Invoke(true);
        }

        private void EnterStrugglePhase(bool isFirstRound, bool enemyWasStaggered)
        {
            _phase = GrapplePhase.Struggle;
            _promptDirection = GrappleDirection.None;

            float minSec = config != null ? config.struggleMinSeconds : 1.0f;
            float maxSec = config != null ? config.struggleMaxSeconds : 2.0f;
            // Staggered enemies reach Sắp Ngã faster on the minimum end of the 1..2s range
            _phaseTimer = enemyWasStaggered ? minSec : UnityEngine.Random.Range(minSec, maxSec);

            if (isFirstRound && DrumCueService.Active != null)
            {
                DrumCueService.Active.TriggerCue(DrumCueType.VaoThe, transform);
            }

            string tag = _isPlayerInitiator
                ? (enemyWasStaggered ? "Vào thế ngay (+30% lợi thế choáng) — Bấm J ghì!" : "Giằng co — Bấm J ghì!")
                : "BỊ ĐỊCH NẮM! Bấm J ghì, chờ trống dồn!";
            M0DebugState.LastAttackSummary = tag;
            M0DebugState.PushFrameLog($"[Vật] {tag} (Lợi thế {_advantage * 100f:F0}%, {_phaseTimer:F2}s)");
        }

        private void EnterSapNgaPhase()
        {
            _phase = GrapplePhase.SapNgaWindow;
            _roundsUsed++;

            // Pick screen-space Left, Right, or Down (GDD v2 §6.3); ngáng chân adds Up to Truong's throws.
            int count = GrappleCalculator.PromptCount(_isPlayerInitiator, MoveBonuses.extraThrowDirection);
            _promptDirection = GrappleCalculator.PromptFromRoll(UnityEngine.Random.Range(0, count));

            DifficultySettings diff = M0DebugState.CurrentDifficultySettings;
            float bonus = MoveBonuses.sapNgaBonusSeconds + (_isPlayerInitiator ? 0f : MoveBonuses.escapeBonusSeconds);
            ChuKep kep = ChuKep.Active;
            if (kep != null) bonus += kep.SapNgaBonusSeconds;
            _sapNgaTotalDuration = GrappleCalculator.GetSapNgaWindowSeconds(diff, bonus);
            _phaseTimer = _sapNgaTotalDuration;

            // Require a fresh directional press (or already neutral) to prevent accidental instant fail from held walk key
            _wasHorizontalInputNeutral = false;
            _wasVerticalInputNeutral = false;

            if (DrumCueService.Active != null)
            {
                DrumCueService.Active.TriggerCue(DrumCueType.SapNga, transform, _sapNgaTotalDuration);
            }

            string hint = _isPlayerInitiator
                ? $"SẮP NGÃ! Bấm {_promptDirection.ToVietnameseLabel()}"
                : $"THOÁT NẮM! Bấm NGƯỢC {_promptDirection.ToVietnameseLabel()} -> {RequiredDirection.ToVietnameseLabel()}";
            M0DebugState.LastAttackSummary = hint;
            M0DebugState.PushFrameLog($"[Vật] {hint} ({_sapNgaTotalDuration:F2}s)");
        }

        private void Update()
        {
            if (!IsGrappling) return;

            if (_activeTarget == null || _activeTarget.Health == null || _activeTarget.Health.IsDead)
            {
                ClearGrappleState();
                return;
            }

            float dt = Time.deltaTime;
            if (_motor != null)
            {
                _motor.SetMovementLocked(true);
                _motor.SetHorizontalInput(0f);
            }

            if (_phase == GrapplePhase.Struggle)
            {
                float enemyPush = config != null ? config.enemyPushRatePerSecond : 0.16f;
                _advantage = Mathf.Clamp01(_advantage - enemyPush * dt);

                _phaseTimer -= dt;
                if (_phaseTimer <= 0f)
                {
                    EnterSapNgaPhase();
                }
            }
            else if (_phase == GrapplePhase.SapNgaWindow)
            {
                _phaseTimer -= dt;
                if (_phaseTimer <= 0f)
                {
                    ResolveSapNgaTimeoutOrWrong();
                }
            }
        }

        private void ResolveSapNgaInput(GrappleDirection input)
        {
            bool matched = GrappleCalculator.IsDirectionMatch(_promptDirection, input, _isPlayerInitiator);
            if (!matched)
            {
                M0DebugState.PushFrameLog($"[Vật] Bấm sai hướng ({input.ToVietnameseLabel()}, cần {RequiredDirection.ToVietnameseLabel()})!");
                ResolveSapNgaTimeoutOrWrong();
                return;
            }

            int facing = _motor != null ? _motor.FacingDirection : 1;

            if (_isPlayerInitiator)
            {
                // Lấm Lưng Trắng Bụng!
                int hitstop = config != null ? config.throwHitstopFrames : 8;
                float shake = config != null ? config.throwScreenShakeIntensity : 0.15f;
                HitStopService.Request(hitstop);
                if (StageCameraController.Active != null) StageCameraController.Active.Shake(shake, config != null ? config.throwScreenShakeSeconds : 0.16f);

                if (DrumCueService.Active != null)
                {
                    DrumCueService.Active.TriggerCue(DrumCueType.PhanThangBai, transform);
                }

                if (_innerEnergy != null)
                {
                    _innerEnergy.AddFromGrappleWin();
                }

                IGrappleTarget thrown = _activeTarget;
                GrappleThrowOutcome outcome = thrown is IGrappleThrowOutcome special
                    ? special.ResolveThrowOutcome()
                    : GrappleThrowOutcome.SpareEnemy;

                if (TamService.Active != null)
                {
                    if (outcome == GrappleThrowOutcome.SpareEnemy) TamService.Active.RecordSpareEnemy();
                    else if (outcome == GrappleThrowOutcome.SpareBoss) TamService.Active.RecordSpareBoss();
                }

                ClearGrappleState();
                thrown.OnGrappleLostThrownByPlayer(facing);

                if (outcome == GrappleThrowOutcome.NotFinished)
                {
                    M0DebugState.LastAttackSummary = "Quật ngã! (+60 Nội khí, trùm chưa chịu thua)";
                    M0DebugState.PushFrameLog("[Vật] Quật ngã trùm -> còn sức, chưa chịu thua (+60 Nội khí)");
                }
                else
                {
                    M0DebugState.LastAttackSummary = "Lấm Lưng Trắng Bụng! (+60 Nội khí, tha địch)";
                    M0DebugState.PushFrameLog("[Vật] THẮNG! Lấm Lưng Trắng Bụng -> Địch chịu thua (+60 Nội khí, +Tâm)");
                }
            }
            else
            {
                // Escaped enemy grab cleanly!
                if (DrumCueService.Active != null)
                {
                    DrumCueService.Active.TriggerCue(DrumCueType.QuaNguy, transform);
                }

                float stag = config != null ? config.escapeEnemyStaggerSeconds : 0.8f;
                IGrappleTarget escapedFrom = _activeTarget;
                ClearGrappleState();
                escapedFrom.OnGrappleReleased(staggerEnemy: true, staggerSeconds: stag, pushDirection: facing);

                M0DebugState.LastAttackSummary = "Thoát nắm thành công! (Qua nguy)";
                M0DebugState.PushFrameLog("[Vật] Thoát nắm thành công -> Trống Qua Nguy!");
            }
        }

        private void ResolveSapNgaTimeoutOrWrong()
        {
            int facing = _motor != null ? _motor.FacingDirection : 1;
            DifficultySettings diff = M0DebugState.CurrentDifficultySettings;

            if (_isPlayerInitiator)
            {
                float penalty = config != null ? config.wrongInputPenalty : 0.35f;
                float lowThreshold = config != null ? config.lowAdvantageThrowThreshold : 0.35f;
                int maxRounds = config != null ? config.maxStruggleRounds : 2;

                GrappleCalculator.EvaluateOffensiveFailure(
                    _advantage,
                    penalty,
                    lowThreshold,
                    _roundsUsed,
                    maxRounds,
                    out float newAdvantage,
                    out bool takesDamage,
                    out bool continueRound);

                _advantage = newAdvantage;

                if (DrumCueService.Active != null)
                {
                    DrumCueService.Active.TriggerCue(DrumCueType.QuaNguy, transform);
                }

                if (takesDamage)
                {
                    int baseDmg = config != null ? config.playerFailedThrowDamage : 12;
                    ApplyGrappleThrowDamageToPlayer(baseDmg, diff.enemyDamageMultiplier, -facing);
                }

                if (_health != null && _health.IsDead)
                {
                    CancelGrapple(staggerEnemy: false);
                    return;
                }

                if (continueRound)
                {
                    M0DebugState.LastAttackSummary = takesDamage
                        ? "Bị quật (Qua nguy) — Còn 1 lượt nữa!"
                        : "Mất lợi thế (Qua nguy) — Giằng co lại!";
                    EnterStrugglePhase(isFirstRound: false, enemyWasStaggered: false);
                }
                else
                {
                    IGrappleTarget winner = _activeTarget;
                    ClearGrappleState();
                    winner.OnGrappleWonAgainstPlayer(-facing);
                    M0DebugState.LastAttackSummary = "Thua keo vật!";
                }
            }
            else
            {
                // Failed to escape enemy grab -> Truong is thrown & takes damage.
                // Cache the winner first: a lethal throw fires OnDied -> CancelGrapple, which nulls _activeTarget.
                IGrappleTarget winner = _activeTarget;
                int baseDmg = config != null ? config.enemyGrabThrowDamage : 15;
                ApplyGrappleThrowDamageToPlayer(baseDmg, diff.enemyDamageMultiplier, -facing);

                if (DrumCueService.Active != null)
                {
                    DrumCueService.Active.TriggerCue(DrumCueType.PhanThangBai, transform);
                }

                if (_health != null && _health.IsDead)
                {
                    if (IsGrappling) CancelGrapple(staggerEnemy: false);
                    return;
                }

                ClearGrappleState();
                if (winner != null) winner.OnGrappleWonAgainstPlayer(-facing);
                M0DebugState.LastAttackSummary = "Bị địch quật ngã!";
                M0DebugState.PushFrameLog("[Vật] Không kịp thoát -> Trường bị quật!");
            }
        }

        private void ApplyGrappleThrowDamageToPlayer(int baseDamage, float diffMultiplier, int knockbackDir)
        {
            if (_health == null) return;
            int dmg = CombatCalculator.CalculateDamage(baseDamage, isFromEnemy: true, diffMultiplier, isGuarding: false, guardDamageReduction: 0f);
            float kb = config != null ? config.throwKnockbackSpeed : 6.5f;

            // Create a direct unguardable Nam HitInfo using a temporary runtime AttackDef-free direct damage path
            _health.ApplyDirectDamage(dmg, knockbackDir * kb, hitstunSeconds: config != null ? config.thrownHitstunSeconds : 0.45f, triggerInvuln: true);
            float shakeIntensity = config != null ? config.thrownScreenShakeIntensity : 0.12f;
            float shakeSeconds = config != null ? config.thrownScreenShakeSeconds : 0.14f;
            if (StageCameraController.Active != null) StageCameraController.Active.Shake(shakeIntensity, shakeSeconds);
        }

        private void HandlePlayerDied()
        {
            if (IsGrappling) CancelGrapple(staggerEnemy: false);
        }

        private void ClearGrappleState()
        {
            bool wasGrappling = _phase != GrapplePhase.None;
            _phase = GrapplePhase.None;
            _activeTarget = null;
            _promptDirection = GrappleDirection.None;
            _phaseTimer = 0f;
            _sapNgaTotalDuration = 0f;

            if (_motor != null)
            {
                _motor.SetMovementLocked(false);
            }

            if (wasGrappling)
            {
                OnGrappleStateChanged?.Invoke(false);
            }
        }

        private IGrappleTarget FindNearestTarget(float grabRange, float playerHalfWidth, int facing)
        {
            float radiusPadding = config != null ? config.probeRadiusPadding : 1.2f;
            Vector2 probeOffset = config != null ? config.probeCenterOffset : new Vector2(0.4f, 1.4f);
            float maxVerticalOffset = config != null ? config.grabMaxVerticalOffset : 1.35f;
            float behindTolerance = config != null ? config.grabBehindTolerance : 0.35f;
            float searchRadius = grabRange + playerHalfWidth + radiusPadding;
            Vector2 center = (Vector2)transform.position + new Vector2(facing * probeOffset.x, probeOffset.y);
            int count = Physics2D.OverlapCircle(center, searchRadius, new ContactFilter2D { useLayerMask = true, layerMask = grappleTargetMask, useTriggers = true }, _scanBuffer);

            IGrappleTarget best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider2D col = _scanBuffer[i];
                if (col == null) continue;

                IGrappleTarget candidate = col.GetComponentInParent<IGrappleTarget>();
                if (candidate == null || !candidate.CanBeGrappled) continue;

                float dy = Mathf.Abs(candidate.Transform.position.y - transform.position.y);
                if (dy > maxVerticalOffset) continue;

                float dx = candidate.Transform.position.x - transform.position.x;
                float absDx = Mathf.Abs(dx);
                float combinedHalf = playerHalfWidth + candidate.BodyHalfWidth;
                if (!GrappleCalculator.IsWithinGrabRange(absDx, combinedHalf, grabRange)) continue;

                // Prefer enemies in front of Truong, allow very close overlap behind
                if (dx * facing < -behindTolerance) continue;

                if (absDx < bestDist)
                {
                    bestDist = absDx;
                    best = candidate;
                }
            }

            return best;
        }
    }
}
