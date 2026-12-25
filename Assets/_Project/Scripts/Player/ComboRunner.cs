using UnityEngine;

namespace HacHo
{
    public enum AttackPhase
    {
        Idle,
        Charging,
        Startup,
        Active,
        Recovery
    }

    /// <summary>
    /// M0-05 & M0-06: GDD v2 contextual single-button J combat:
    /// - Tap J (<15f): nhe_1 -> nhe_2 -> nhe_3 (0.6s stun) with 8-frame combo buffer
    /// - Crouch S + J: quet_chan (Thap, knocks down)
    /// - Air J: da_bay (downward diagonal kick)
    /// - Hold J (>15f, full 40f): Charging -> release tu_luc (10-16 dmg, guard break, 8f hitstop)
    /// - Press L while Charging: Feint (Đòn nhử) cancels cleanly into Guard
    /// </summary>
    public class ComboRunner : MonoBehaviour
    {
        [Header("6 Unarmed Attacks (GDD v2 §4.1)")]
        [SerializeField] private AttackDef light1;
        [SerializeField] private AttackDef light2;
        [SerializeField] private AttackDef light3;
        [SerializeField] private AttackDef chargedAttack;
        [SerializeField] private AttackDef lowSweep;
        [SerializeField] private AttackDef airKick;

        [Header("Charge & Timing (60 fps frames)")]
        [SerializeField] private int inputBufferFrames = 8;
        [SerializeField] private int chargeThresholdFrames = 15;
        [SerializeField] private int chargeFullFrames = 40;
        [SerializeField] private int chargeMinDamage = 10;
        [SerializeField] private int chargeMaxDamage = 16;

        [Header("References")]
        [SerializeField] private Hitbox2D hitbox;
        [SerializeField] private SpriteRenderer chargeAuraVisual;

        private FighterMotor _motor;
        private HealthComponent _health;
        private GuardSystem _guard;

        private AttackDef _currentAttack;
        private int _currentDamageOverride;
        private AttackPhase _phase = AttackPhase.Idle;
        private int _comboStep;
        private float _phaseTimer;

        private bool _attackHeld;
        private bool _awaitingTapOrCharge;
        private float _holdElapsedSeconds;

        private bool _bufferedComboAttack;
        private float _bufferTimer;

        // M2-01: attacks of the weapon in hand (null = bare hands).
        private AttackDef _weaponLight;
        private AttackDef _weaponHeavy;

        private AttackDef Light1 => _weaponLight != null ? _weaponLight : light1;
        private AttackDef Light2 => _weaponLight != null ? _weaponLight : light2;
        private AttackDef Light3 => _weaponLight != null ? _weaponLight : light3;
        private AttackDef Charged => _weaponHeavy != null ? _weaponHeavy : chargedAttack;

        /// <summary>Speed of the attack phases (Nhịp hội raises it); 1 = normal.</summary>
        public float AttackSpeedMultiplier { get; set; } = 1f;

        public bool IsAttacking => _phase != AttackPhase.Idle;
        public bool IsCharging => _phase == AttackPhase.Charging;
        public AttackPhase Phase => _phase;
        public AttackDef CurrentAttack => _currentAttack;

        public float ChargeNormalized
        {
            get
            {
                if (_phase != AttackPhase.Charging) return 0f;
                int heldFrames = Mathf.RoundToInt(_holdElapsedSeconds * CombatCalculator.ReferenceFps);
                return Mathf.Clamp01((float)(heldFrames - chargeThresholdFrames) / Mathf.Max(1, chargeFullFrames - chargeThresholdFrames));
            }
        }

        public void Configure(
            AttackDef nhe1,
            AttackDef nhe2,
            AttackDef nhe3,
            AttackDef tuLuc,
            AttackDef quetChan,
            AttackDef daBay,
            Hitbox2D hitboxRef,
            SpriteRenderer chargeVisual = null)
        {
            light1 = nhe1;
            light2 = nhe2;
            light3 = nhe3;
            chargedAttack = tuLuc;
            lowSweep = quetChan;
            airKick = daBay;
            hitbox = hitboxRef;
            chargeAuraVisual = chargeVisual;
        }

        /// <summary>
        /// M2-01: replace the J chain and the charged attack with a weapon's. Pass nulls for bare hands.
        /// Sweep (S+J) and air kick stay unarmed. TODO(thiết kế): GDD does not say what they do with a weapon.
        /// </summary>
        public void SetWeaponAttacks(AttackDef light, AttackDef heavy)
        {
            _weaponLight = light;
            _weaponHeavy = heavy;
        }

        /// <summary>M2-08: run an externally chosen attack (special move) through the normal combat path.</summary>
        public bool TryPerformAttack(AttackDef attack)
        {
            if (attack == null || _phase != AttackPhase.Idle) return false;
            if (_health != null && (_health.IsDead || _health.IsInHitstun)) return false;
            if (_guard != null && (_guard.IsGuardBroken || _guard.IsGuarding)) return false;

            _awaitingTapOrCharge = false;
            BeginAttack(attack, step: 3, damageOverride: 0);
            return true;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            _guard = GetComponent<GuardSystem>();
            if (chargeAuraVisual != null) chargeAuraVisual.enabled = false;
        }

        public void OnAttackPressed()
        {
            _attackHeld = true;

            if (_health != null && (_health.IsDead || _health.IsInHitstun)) return;
            if (_guard != null && (_guard.IsGuardBroken || _guard.IsGuarding)) return;

            // Contextual immediate attacks in air or while crouching
            if (_phase == AttackPhase.Idle && !_awaitingTapOrCharge)
            {
                if (_motor != null && !_motor.IsGrounded && airKick != null)
                {
                    BeginAttack(airKick, step: 3, damageOverride: 0);
                    return;
                }

                if (_motor != null && _motor.IsCrouching && lowSweep != null)
                {
                    BeginAttack(lowSweep, step: 3, damageOverride: 0);
                    return;
                }

                // Grounded standing Idle: track hold duration to separate fast tap (<15f) vs charge (>15f)
                _awaitingTapOrCharge = true;
                _holdElapsedSeconds = 0f;
                return;
            }

            // Already in an attack: buffer next J combo link (8 frames) for crisp J-J-J flow
            if (_phase == AttackPhase.Startup || _phase == AttackPhase.Active || _phase == AttackPhase.Recovery)
            {
                _bufferedComboAttack = true;
                _bufferTimer = CombatCalculator.FramesToSeconds(inputBufferFrames);
            }
        }

        public void OnAttackReleased()
        {
            _attackHeld = false;

            if (_awaitingTapOrCharge)
            {
                _awaitingTapOrCharge = false;
                if (_phase == AttackPhase.Idle)
                {
                    bool airborne = _motor != null && !_motor.IsGrounded;
                    AttackDef tapAttack = airborne && airKick != null ? airKick : Light1;
                    if (tapAttack != null) BeginAttack(tapAttack, step: airborne ? 3 : 1, damageOverride: 0);
                }
                return;
            }

            if (_phase == AttackPhase.Charging && Charged != null)
            {
                int heldFrames = Mathf.RoundToInt(_holdElapsedSeconds * CombatCalculator.ReferenceFps);
                // TODO(thiết kế): a weapon's heavy attack uses its own damage, without charge scaling.
                int scaledDamage = _weaponHeavy != null ? 0 : CombatCalculator.CalculateChargeDamage(
                    heldFrames,
                    chargeThresholdFrames,
                    chargeFullFrames,
                    chargeMinDamage,
                    chargeMaxDamage);

                SetChargeVisual(false, 0f);
                BeginAttack(Charged, step: 3, damageOverride: scaledDamage);
            }
        }

        /// <summary>Raised when Truong cancels a charge with L (Đòn nhử) so nearby guarding enemies open their stance.</summary>
        public static event System.Action<Vector2, int> OnFeintTriggered;

        /// <summary>
        /// GDD v2 §4.1 Feint (Đòn nhử): pressing L while charging cancels into Guard cleanly.
        /// </summary>
        public bool TryFeintCancel()
        {
            if (_phase != AttackPhase.Charging) return false;

            M0DebugState.LastAttackSummary = "Đòn nhử (Hủy tụ lực -> L)";
            M0DebugState.PushFrameLog($"[Đòn nhử] Hủy tụ lực tại khung {_holdElapsedSeconds * 60f:F0}");
            int facing = _motor != null ? _motor.FacingDirection : 1;
            CancelCurrentAttack();
            OnFeintTriggered?.Invoke(transform.position, facing);
            return true;
        }

        public void CancelCurrentAttack()
        {
            _phase = AttackPhase.Idle;
            _currentAttack = null;
            _currentDamageOverride = 0;
            _comboStep = 0;
            _awaitingTapOrCharge = false;
            _bufferedComboAttack = false;
            _bufferTimer = 0f;
            _holdElapsedSeconds = 0f;
            M0DebugState.ActiveChargeRatio = 0f;
            SetChargeVisual(false, 0f);
            if (hitbox != null) hitbox.Deactivate();
        }

        private void BeginAttack(AttackDef attack, int step, int damageOverride)
        {
            _currentAttack = attack;
            _currentDamageOverride = damageOverride;
            _comboStep = step;
            _phase = AttackPhase.Startup;
            _phaseTimer = attack.StartupSeconds;
            _bufferedComboAttack = false;
            _bufferTimer = 0f;
            M0DebugState.ActiveChargeRatio = 0f;

            if (hitbox != null) hitbox.Deactivate();

            int shownDmg = damageOverride > 0 ? damageOverride : attack.damage;
            M0DebugState.LastAttackSummary = $"{attack.displayName} [{attack.height.ToVietnameseName()}, {shownDmg} dmg]";
            M0DebugState.PushFrameLog($"{attack.displayName} ({attack.height.ToVietnameseName()}, {shownDmg} dmg) [{attack.startupFrames}/{attack.activeFrames}/{attack.recoveryFrames}f] — Khởi");
        }

        private void Update()
        {
            if (_health != null && (_health.IsDead || _health.IsInHitstun))
            {
                if (IsAttacking || _awaitingTapOrCharge) CancelCurrentAttack();
                return;
            }

            float dt = Time.deltaTime;

            // Tap vs Charge hold detection (> 15 frames)
            if (_awaitingTapOrCharge)
            {
                if (!_attackHeld)
                {
                    OnAttackReleased();
                    return;
                }

                // Jumped or fell while J is still held: J in the air is da_bay (GDD v2 §4.1).
                if (_motor != null && !_motor.IsGrounded)
                {
                    _awaitingTapOrCharge = false;
                    if (airKick != null) BeginAttack(airKick, step: 3, damageOverride: 0);
                    return;
                }

                _holdElapsedSeconds += dt;
                int heldFrames = Mathf.FloorToInt(_holdElapsedSeconds * CombatCalculator.ReferenceFps);
                if (CombatCalculator.HasCrossedChargeThreshold(heldFrames, chargeThresholdFrames))
                {
                    _awaitingTapOrCharge = false;
                    // L went down while J was still undecided: keep the guard instead of charging out of it.
                    if (_guard != null && _guard.IsGuarding) return;
                    _phase = AttackPhase.Charging;
                    M0DebugState.LastAttackSummary = "Đang tụ lực (thả J đánh / bấm L nhử)...";
                    M0DebugState.PushFrameLog($"[Tụ lực] Bắt đầu tụ (> {chargeThresholdFrames}f)");
                }
                return;
            }

            if (_phase == AttackPhase.Charging)
            {
                if (!_attackHeld)
                {
                    OnAttackReleased();
                    return;
                }

                _holdElapsedSeconds += dt;
                float ratio = ChargeNormalized;
                M0DebugState.ActiveChargeRatio = ratio;
                SetChargeVisual(true, ratio);
                return;
            }

            if (_bufferTimer > 0f)
            {
                _bufferTimer -= dt;
                if (_bufferTimer <= 0f) _bufferedComboAttack = false;
            }

            if (_phase == AttackPhase.Idle || _currentAttack == null) return;

            _phaseTimer -= dt * AttackSpeedMultiplier;
            if (_phaseTimer > 0f) return;

            switch (_phase)
            {
                case AttackPhase.Startup:
                    _phase = AttackPhase.Active;
                    _phaseTimer = _currentAttack.ActiveSeconds;
                    int facing = _motor != null ? _motor.FacingDirection : 1;
                    if (hitbox != null)
                    {
                        hitbox.Activate(_currentAttack, gameObject, facing, isFromEnemy: false, damageOverride: _currentDamageOverride);
                    }
                    M0DebugState.PushFrameLog($"  -> {_currentAttack.displayName}: RA ĐÒN ({_currentAttack.activeFrames}f)");
                    break;

                case AttackPhase.Active:
                    _phase = AttackPhase.Recovery;
                    _phaseTimer = _currentAttack.RecoverySeconds;
                    if (hitbox != null) hitbox.Deactivate();
                    M0DebugState.PushFrameLog($"  -> {_currentAttack.displayName}: Hồi ({_currentAttack.recoveryFrames}f)");
                    TryConsumeComboLink();
                    break;

                case AttackPhase.Recovery:
                    if (!TryConsumeComboLink())
                    {
                        CancelCurrentAttack();
                    }
                    break;
            }
        }

        private bool TryConsumeComboLink()
        {
            if (!_bufferedComboAttack) return false;

            if (_comboStep == 1 && Light2 != null)
            {
                BeginAttack(Light2, step: 2, damageOverride: 0);
                return true;
            }

            if (_comboStep == 2 && Light3 != null)
            {
                BeginAttack(Light3, step: 3, damageOverride: 0);
                return true;
            }

            return false;
        }

        private void SetChargeVisual(bool active, float normalized)
        {
            if (chargeAuraVisual == null) return;
            chargeAuraVisual.enabled = active;
            if (!active) return;

            float scale = Mathf.Lerp(1.1f, 1.55f, normalized);
            chargeAuraVisual.transform.localScale = new Vector3(scale, scale * 1.8f, 1f);
            chargeAuraVisual.color = normalized >= 0.99f
                ? new Color(DongHoPalette.DoSon.r, DongHoPalette.DoSon.g, DongHoPalette.DoSon.b, 0.55f)
                : new Color(DongHoPalette.DenThan.r, DongHoPalette.DenThan.g, DongHoPalette.DenThan.b, 0.35f + normalized * 0.25f);
        }
    }
}
