using UnityEngine;

namespace HacHo
{
    public enum GuardHitOutcome
    {
        NotGuarded,
        Guarded,
        GuardBroken,
        Parried
    }

    /// <summary>
    /// M0-03 & M0-04: Directional front-only Guard, visible 100 Guard Stamina bar
    /// (light -10, heavy -25, regen 25/s after 1s, 1s break stun), height rules,
    /// and single-press Parry window with 20-frame anti-spam lockout.
    /// </summary>
    public class GuardSystem : MonoBehaviour
    {
        [Header("Configuration (GDD v2 §5)")]
        [SerializeField] private GuardConfig config;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer guardShieldVisual;

        private FighterMotor _motor;

        private bool _guardInputHeld;
        private bool _rawGuardHeld;
        private float _guardPressTime = -100f;
        private float _lastGuardReleaseTime = -100f;
        private bool _parryEligibleThisPress;
        private bool _parryConsumedThisPress;

        private float _currentStamina = 100f;
        private float _timeSinceNotGuarding;
        private float _guardBreakTimer;
        private float _maxStaminaBonus;

        public bool IsGuarding => _guardInputHeld && !IsGuardBroken && (_motor == null || _motor.IsGrounded);
        public bool IsGuardBroken => _guardBreakTimer > 0f;
        public float CurrentStamina => _currentStamina;
        public float MaxStamina => (config != null ? config.maxGuardStamina : 100f) + _maxStaminaBonus;
        public float StaminaNormalized => MaxStamina > 0f ? Mathf.Clamp01(_currentStamina / MaxStamina) : 0f;
        public float GuardBreakStunSeconds => config != null ? config.guardBreakStunSeconds : 1.0f;
        public float DamageReduction => config != null ? config.damageReduction : 0.8f;
        public float ParryStaggerSeconds => config != null ? config.parryStaggerSeconds : 0.6f;
        public bool HasConfig => config != null;
        public GuardConfig Config => config;

        public void Configure(GuardConfig guardConfig, SpriteRenderer shieldRenderer)
        {
            config = guardConfig;
            guardShieldVisual = shieldRenderer;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _currentStamina = MaxStamina;
            if (guardShieldVisual != null)
            {
                guardShieldVisual.enabled = false;
            }
        }

        /// <summary>
        /// Feed the physical L button state every frame, plus whether the fighter may guard right now
        /// (grounded, not attacking, not stunned). The parry window and the 20-frame re-press lockout are
        /// measured from the physical press/release of L, so a press made during an attack or stun only
        /// guards once allowed and never opens a late parry window (GDD v2 §5: "kể từ lúc vừa bấm L").
        /// </summary>
        public void SetGuardInput(bool rawHeld, bool canGuard)
        {
            float now = Time.time;

            if (rawHeld && !_rawGuardHeld)
            {
                int lockoutFrames = config != null ? config.parryRePressLockoutFrames : 20;
                bool lockedOut = !CombatCalculator.CanOpenParryWindow(now - _lastGuardReleaseTime, lockoutFrames);
                _parryEligibleThisPress = CombatCalculator.ShouldOpenParryWindow(canGuard, now - _lastGuardReleaseTime, lockoutFrames);
                _parryConsumedThisPress = false;
                _guardPressTime = now;

                if (lockedOut)
                {
                    M0DebugState.PushFrameLog($"[Đỡ] Khóa hóa giải (bấm lại trong {lockoutFrames} khung)");
                }
            }
            else if (!rawHeld && _rawGuardHeld)
            {
                _lastGuardReleaseTime = now;
                _parryEligibleThisPress = false;
            }

            bool held = rawHeld && canGuard;
            if (!held && _guardInputHeld)
            {
                _timeSinceNotGuarding = 0f;
            }

            _rawGuardHeld = rawHeld;
            _guardInputHeld = held;
        }

        /// <summary>Extra Sức đỡ from a learned move (đứng tấn vững). A full bar stays full.</summary>
        public void SetMaxStaminaBonus(float bonus)
        {
            bool wasFull = _currentStamina >= MaxStamina;
            _maxStaminaBonus = Mathf.Max(0f, bonus);
            _currentStamina = wasFull ? MaxStamina : Mathf.Min(_currentStamina, MaxStamina);
        }

        public void ResetGuard()
        {
            _guardBreakTimer = 0f;
            _currentStamina = MaxStamina;
            _guardInputHeld = false;
            _rawGuardHeld = false;
            _parryEligibleThisPress = false;
            _parryConsumedThisPress = false;
            _lastGuardReleaseTime = -100f;
            _timeSinceNotGuarding = 0f;
            UpdateVisual();
        }

        public GuardHitOutcome EvaluateIncomingHit(
            in HitInfo hit,
            int defenderFacing,
            in DifficultySettings difficulty,
            out float reductionApplied)
        {
            reductionApplied = 0f;

            if (!IsGuarding || hit.Attack == null)
            {
                return GuardHitOutcome.NotGuarded;
            }

            // M0-03: Only blocks attacks coming from the front
            if (!CombatCalculator.IsHitFromFront(defenderFacing, hit.FacingDirection))
            {
                M0DebugState.PushFrameLog("[Đỡ] Đánh từ sau lưng -> Trúng đủ sát thương!");
                return GuardHitOutcome.NotGuarded;
            }

            AttackHeight height = hit.Attack.height;

            // M0-04: Single-press Parry check (blocks Cao, Giua, ChopDo with 0 damage & 0 stamina loss)
            if (_parryEligibleThisPress && !_parryConsumedThisPress && CombatCalculator.CanParryHeight(height))
            {
                float elapsed = Time.time - _guardPressTime;
                if (CombatCalculator.IsWithinParryWindow(elapsed, difficulty.parryFrames))
                {
                    _parryConsumedThisPress = true;
                    reductionApplied = 1f;
                    M0DebugState.PushFrameLog($"[HÓA GIẢI] Thành công ({elapsed * 60f:F1}/{difficulty.parryFrames}f) — 0 sát thương, 0 hao Sức đỡ!");
                    return GuardHitOutcome.Parried;
                }
            }

            // M0-07: Normal guard only blocks Cao & Giua (cannot block Thap, Nam, ChopDo)
            if (!CombatCalculator.CanNormalGuardHeight(height))
            {
                M0DebugState.PushFrameLog($"[Đỡ] Không đỡ được đòn {height.ToVietnameseName()}!");
                return GuardHitOutcome.NotGuarded;
            }

            // Normal guard: 80% damage reduction + stamina drain scaled by difficulty
            reductionApplied = DamageReduction;
            float lightCost = config != null ? config.lightHitCost : 10f;
            float heavyCost = config != null ? config.heavyHitCost : 25f;
            float drain = CombatCalculator.CalculateGuardStaminaDrain(
                hit.Attack.isHeavy || hit.Attack.breaksGuard,
                lightCost,
                heavyCost,
                difficulty.guardDrainMultiplier > 0f ? difficulty.guardDrainMultiplier : 1f);

            _currentStamina = Mathf.Max(0f, _currentStamina - drain);
            _timeSinceNotGuarding = 0f;

            if (_currentStamina <= 0f)
            {
                _guardBreakTimer = GuardBreakStunSeconds;
                M0DebugState.PushFrameLog($"[VỠ ĐỠ] Sức đỡ về 0 (-{drain:F0}) -> Choáng {GuardBreakStunSeconds:F1}s!");
                return GuardHitOutcome.GuardBroken;
            }

            return GuardHitOutcome.Guarded;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (_guardBreakTimer > 0f)
            {
                _guardBreakTimer = Mathf.Max(0f, _guardBreakTimer - dt);
                if (_guardBreakTimer <= 0f)
                {
                    _currentStamina = MaxStamina;
                }
            }
            else if (!IsGuarding && _currentStamina < MaxStamina)
            {
                float delay = config != null ? config.regenDelaySeconds : 1.0f;
                float rate = config != null ? config.regenPerSecond : 25f;
                _timeSinceNotGuarding += dt;
                if (_timeSinceNotGuarding >= delay)
                {
                    _currentStamina = Mathf.Min(MaxStamina, _currentStamina + rate * dt);
                }
            }

            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (guardShieldVisual == null) return;

            if (IsGuardBroken)
            {
                guardShieldVisual.enabled = true;
                guardShieldVisual.color = new Color(DongHoPalette.DoSon.r, DongHoPalette.DoSon.g, DongHoPalette.DoSon.b, 0.78f);
            }
            else if (IsGuarding)
            {
                guardShieldVisual.enabled = true;
                guardShieldVisual.color = new Color(DongHoPalette.VangHoaHoe.r, DongHoPalette.VangHoaHoe.g, DongHoPalette.VangHoaHoe.b, 0.78f);
            }
            else
            {
                guardShieldVisual.enabled = false;
            }
        }
    }
}
