using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Optional guard provider for enemies (e.g. linh_bong_tay_khong) so frontal guarding reduces damage
    /// before HP is deducted and guard-breaking attacks cleanly shatter the guard.
    /// </summary>
    public interface IEnemyGuardProvider
    {
        bool TryEvaluateEnemyGuard(in HitInfo hit, int defenderFacing, out float damageReduction, out bool guardBroken);
    }

    /// <summary>
    /// Manages HP, crouch dodge vs High attacks (M0-07), directional Guard/Parry evaluation (M0-03/04),
    /// 0.6s post-hit invulnerability with blink (M0-08, player only), hitstop/shake feedback, and hitstun.
    /// </summary>
    public class HealthComponent : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float hitFlashDuration = 0.12f;
        [SerializeField] private bool enablePostHitInvulnerability;
        [SerializeField] private float postHitInvulnSeconds = 0.6f;
        [SerializeField] private SpriteRenderer[] flashRenderers;

        [Header("Hit Reaction Tuning")]
        [Tooltip("Hitstop (60 fps frames) when this fighter parries a hit.")]
        [SerializeField, Min(0)] private int parryHitstopFrames = 4;
        [Tooltip("Screen shake intensity on a successful parry.")]
        [SerializeField, Min(0f)] private float parryShakeIntensity = 0.06f;
        [Tooltip("Screen shake duration on a successful parry.")]
        [SerializeField, Min(0f)] private float parryShakeSeconds = 0.08f;
        [Tooltip("Screen shake duration on an unguarded hit (intensity comes from the AttackDef).")]
        [SerializeField, Min(0f)] private float hitShakeSeconds = 0.14f;
        [Tooltip("Fraction of the attack's knockback applied when the hit is guarded.")]
        [SerializeField, Range(0f, 1f)] private float guardedKnockbackScale = 0.4f;
        [Tooltip("Guard-break stun for fighters without a GuardSystem (enemies); Truong uses GuardConfig.")]
        [SerializeField, Min(0f)] private float fallbackGuardBreakStunSeconds = 0.75f;

        private Color[] _originalColors;
        private GuardSystem _guardSystem;
        private IEnemyGuardProvider _enemyGuardProvider;
        private IHitReactionModifier _reactionModifier;
        private FighterMotor _motor;
        private InnerEnergy _innerEnergy;
        private ParrySealEffect _parrySealEffect;

        private float _flashTimer;
        private float _hitstunTimer;
        private float _invulnTimer;

        public int MaxHealth => maxHealth;
        // Parry feel lives in GuardConfig (the only fighters that parry have a GuardSystem); the serialized
        // fields here are the fallback when no config is assigned.
        public int ParryHitstopFrames => _guardSystem != null && _guardSystem.HasConfig ? _guardSystem.Config.parryHitstopFrames : parryHitstopFrames;
        public float ParryShakeIntensity => _guardSystem != null && _guardSystem.HasConfig ? _guardSystem.Config.parryShakeIntensity : parryShakeIntensity;
        public float ParryShakeSeconds => _guardSystem != null && _guardSystem.HasConfig ? _guardSystem.Config.parryShakeSeconds : parryShakeSeconds;
        public float HitShakeSeconds => hitShakeSeconds;
        public float GuardedKnockbackScale => guardedKnockbackScale;
        public float FallbackGuardBreakStunSeconds => fallbackGuardBreakStunSeconds;
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public bool IsInHitstun => _hitstunTimer > 0f;
        public bool IsInvulnerable => _invulnTimer > 0f;

        public event Action<int, int> OnHealthChanged;
        public event Action<HitInfo, int, bool, bool> OnDamaged;
        public event Action<HitInfo> OnParried;
        public event Action OnDied;
        /// <summary>Raised when a High attack misses this fighter because it was crouching.</summary>
        public event Action<HitInfo> OnCrouchDodged;
        /// <summary>Raised when this fighter is staggered (e.g. its attack was parried). Arg: seconds.</summary>
        public event Action<float> OnStaggered;

        /// <summary>Optional: asked on a lethal hit with max HP; a positive result is the HP to survive with.</summary>
        public Func<int, int> LethalHitSurvival { get; set; }

        public void SetParrySealEffect(ParrySealEffect effect)
        {
            _parrySealEffect = effect;
        }

        public void Configure(int maxHp, SpriteRenderer[] renderersToFlash, bool usePostHitInvuln = false, float invulnDuration = 0.6f)
        {
            maxHealth = Mathf.Max(1, maxHp);
            flashRenderers = renderersToFlash;
            enablePostHitInvulnerability = usePostHitInvuln;
            postHitInvulnSeconds = invulnDuration;
        }

        private void Awake()
        {
            _guardSystem = GetComponent<GuardSystem>();
            _enemyGuardProvider = GetComponent<IEnemyGuardProvider>();
            _reactionModifier = GetComponent<IHitReactionModifier>();
            _motor = GetComponent<FighterMotor>();
            _innerEnergy = GetComponent<InnerEnergy>();
            if (_parrySealEffect == null)
            {
                _parrySealEffect = GetComponentInChildren<ParrySealEffect>(includeInactive: true);
            }
            CurrentHealth = maxHealth;

            if (flashRenderers == null || flashRenderers.Length == 0)
            {
                flashRenderers = GetComponentsInChildren<SpriteRenderer>();
            }

            _originalColors = new Color[flashRenderers.Length];
            for (int i = 0; i < flashRenderers.Length; i++)
            {
                _originalColors[i] = flashRenderers[i] != null ? flashRenderers[i].color : Color.white;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (_flashTimer > 0f)
            {
                _flashTimer -= dt;
                if (_flashTimer <= 0f)
                {
                    RestoreColors();
                }
            }

            if (_hitstunTimer > 0f)
            {
                _hitstunTimer = Mathf.Max(0f, _hitstunTimer - dt);
            }

            if (_invulnTimer > 0f)
            {
                _invulnTimer = Mathf.Max(0f, _invulnTimer - dt);
                bool blinkVisible = _invulnTimer <= 0f || ((int)(_invulnTimer / 0.06f) % 2 == 0);
                SetRenderersVisible(blinkVisible);
            }
        }

        /// <summary>Like <see cref="ApplyHit"/>, but says whether the hit connected: false when dead, invulnerable or
        /// crouch-dodged (a guarded or parried hit still connects). Weapons use it to wear durability only on contact.</summary>
        public bool TryApplyHit(in HitInfo hit)
        {
            if (IsDead || hit.Attack == null || IsInvulnerable) return false;
            if (_reactionModifier != null && _reactionModifier.IgnoresHits) return false;
            if (_motor != null && _motor.IsCrouching && CombatCalculator.CanCrouchDodge(hit.Attack.height))
            {
                ApplyHit(hit); // logs the dodge
                return false;
            }

            ApplyHit(hit);
            return true;
        }

        /// <summary>For attackers whose High hitbox passes over the crouched hurtbox without touching it.</summary>
        public void NotifyCrouchDodge(in HitInfo hit) => OnCrouchDodged?.Invoke(hit);

        /// <summary>Sets max HP (boss data). refill: also set current HP to the new max.</summary>
        public void SetMaxHealth(int maxHp, bool refill = true)
        {
            maxHealth = Mathf.Max(1, maxHp);
            CurrentHealth = refill ? maxHealth : Mathf.Min(CurrentHealth, maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void ApplyHit(in HitInfo hit)
        {
            if (IsDead || hit.Attack == null) return;

            // M0-08: Post-hit invulnerability (player only)
            if (IsInvulnerable) return;
            if (_reactionModifier != null && _reactionModifier.IgnoresHits) return;

            // M0-07: Crouching dodges High (Cao) attacks completely
            if (_motor != null && _motor.IsCrouching && CombatCalculator.CanCrouchDodge(hit.Attack.height))
            {
                M0DebugState.PushFrameLog($"[Né] Ngồi né thành công đòn {hit.Attack.displayName} (Cao)!");
                NotifyCrouchDodge(hit);
                return;
            }

            DifficultySettings diff = M0DebugState.CurrentDifficultySettings;
            GuardHitOutcome guardOutcome = GuardHitOutcome.NotGuarded;
            float reduction = 0f;

            if (_guardSystem != null)
            {
                int defenderFacing = _motor != null ? _motor.FacingDirection : 1;
                guardOutcome = _guardSystem.EvaluateIncomingHit(hit, defenderFacing, diff, out reduction);
            }
            else if (_enemyGuardProvider != null)
            {
                int defenderFacing = _motor != null ? _motor.FacingDirection : 1;
                if (_enemyGuardProvider.TryEvaluateEnemyGuard(hit, defenderFacing, out float enemyRed, out bool enemyGuardBroken))
                {
                    reduction = enemyRed;
                    guardOutcome = enemyGuardBroken ? GuardHitOutcome.GuardBroken : GuardHitOutcome.Guarded;
                }
            }

            bool wasParried = guardOutcome == GuardHitOutcome.Parried;
            bool wasGuarded = guardOutcome == GuardHitOutcome.Guarded || guardOutcome == GuardHitOutcome.GuardBroken;
            bool wasGuardBroken = guardOutcome == GuardHitOutcome.GuardBroken;

            if (wasParried)
            {
                TriggerFlash(DongHoPalette.DoSon);
                HitStopService.Request(ParryHitstopFrames);

                if (StageCameraController.Active != null)
                {
                    StageCameraController.Active.Shake(ParryShakeIntensity, ParryShakeSeconds);
                }

                // M1-04: Vermilion seal (dấu son đỏ) at guard contact point
                if (_parrySealEffect != null)
                {
                    int facing = _motor != null ? _motor.FacingDirection : 1;
                    Vector3 sealPos = transform.position + new Vector3(facing * 0.72f, 1.75f, 0f);
                    _parrySealEffect.TriggerAt(sealPos);
                }

                // M1-05: +35 Nội khí on Parry (GDD v2 §5 & §7.1)
                if (_innerEnergy != null)
                {
                    _innerEnergy.AddFromParry();
                }

                if (DrumCueService.Active != null)
                {
                    DrumCueService.Active.PlayParryClack();
                }

                // GDD v2 §5: the parried attacker loses its stance (mất thế) for 0.6s.
                if (hit.Attacker != null && hit.Attacker.TryGetComponent(out HealthComponent attackerHealth))
                {
                    attackerHealth.ApplyStagger(_guardSystem.ParryStaggerSeconds);
                }

                OnParried?.Invoke(hit);
                OnDamaged?.Invoke(hit, 0, true, true);
                return;
            }

            // M1-05: +2 Nội khí on normal guard (GDD v2 §7.1)
            if (guardOutcome == GuardHitOutcome.Guarded && _innerEnergy != null)
            {
                _innerEnergy.AddFromNormalGuard();
            }

            int finalDamage = CombatCalculator.CalculateDamage(
                hit.EffectiveDamage,
                hit.IsFromEnemy,
                diff.enemyDamageMultiplier,
                wasGuarded,
                reduction);

            CurrentHealth = Mathf.Max(0, CurrentHealth - finalDamage);
            TrySurviveLethalHit();

            // Apply knockback & hitstun
            HitReaction reaction = new HitReaction(hit.Attack.hitstunSeconds, 1f);
            if (_reactionModifier != null && !wasGuarded) reaction = _reactionModifier.ModifyHitReaction(hit, reaction);

            float kb = wasGuarded ? hit.Attack.knockbackSpeed * guardedKnockbackScale : hit.Attack.knockbackSpeed * reaction.KnockbackScale;
            if (_motor != null && kb > 0f)
            {
                _motor.ApplyKnockback(hit.KnockbackDirection * kb);
            }

            if (wasGuardBroken)
            {
                float breakStun = _guardSystem != null ? _guardSystem.GuardBreakStunSeconds : fallbackGuardBreakStunSeconds;
                _hitstunTimer = Mathf.Max(_hitstunTimer, breakStun);
            }
            else if (!wasGuarded && reaction.HitstunSeconds > 0f)
            {
                _hitstunTimer = Mathf.Max(_hitstunTimer, reaction.HitstunSeconds);
            }

            // M0-08: Hitstop (4/8 frames) & subtle screen shake on direct hits
            if (!wasGuarded)
            {
                if (hit.Attack.hitstopFrames > 0)
                {
                    HitStopService.Request(hit.Attack.hitstopFrames);
                }

                if (hit.Attack.screenShakeIntensity > 0f && StageCameraController.Active != null)
                {
                    StageCameraController.Active.Shake(hit.Attack.screenShakeIntensity, hitShakeSeconds);
                }

                if (enablePostHitInvulnerability && CurrentHealth > 0)
                {
                    _invulnTimer = postHitInvulnSeconds;
                }
            }

            TriggerFlash(wasGuarded ? DongHoPalette.VangHoaHoe : DongHoPalette.TrangDiep);

            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            OnDamaged?.Invoke(hit, finalDamage, wasGuarded, false);

            if (CurrentHealth <= 0)
            {
                _invulnTimer = 0f;
                SetRenderersVisible(true);
                OnDied?.Invoke();
            }
        }

        /// <summary>Put this fighter into hitstun for at least <paramref name="seconds"/> without damage.</summary>
        public void ApplyStagger(float seconds)
        {
            if (IsDead || seconds <= 0f) return;
            _hitstunTimer = Mathf.Max(_hitstunTimer, seconds);
            OnStaggered?.Invoke(seconds);
        }

        /// <summary>
        /// Direct unguardable damage (e.g. losing a wrestling throw), respecting post-hit invulnerability flag.
        /// </summary>
        public void ApplyDirectDamage(int damage, float knockbackVelocityX, float hitstunSeconds, bool triggerInvuln)
        {
            if (IsDead) return;
            int applied = Mathf.Max(0, damage);
            CurrentHealth = Mathf.Max(0, CurrentHealth - applied);
            TrySurviveLethalHit();

            if (_motor != null && Mathf.Abs(knockbackVelocityX) > 0.01f)
            {
                _motor.ApplyKnockback(knockbackVelocityX);
            }

            if (hitstunSeconds > 0f)
            {
                _hitstunTimer = Mathf.Max(_hitstunTimer, hitstunSeconds);
            }

            if (triggerInvuln && enablePostHitInvulnerability && CurrentHealth > 0)
            {
                _invulnTimer = postHitInvulnSeconds;
            }

            TriggerFlash(DongHoPalette.DoSon);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0)
            {
                _invulnTimer = 0f;
                SetRenderersVisible(true);
                OnDied?.Invoke();
            }
        }

        /// <summary>Restores up to <paramref name="amount"/> HP without exceeding max. Returns the HP actually restored.</summary>
        public int Heal(int amount)
        {
            if (IsDead || amount <= 0) return 0;
            int restored = Mathf.Min(amount, maxHealth - CurrentHealth);
            if (restored <= 0) return 0;
            CurrentHealth += restored;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            return restored;
        }

        /// <summary>Sets HP directly (1..max). Used to restart a boss at the start of its current phase.</summary>
        public void SetCurrentHealth(int value)
        {
            CurrentHealth = Mathf.Clamp(value, 1, maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void HealFull()
        {
            CurrentHealth = maxHealth;
            _hitstunTimer = 0f;
            _invulnTimer = 0f;
            SetRenderersVisible(true);
            RestoreColors();
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        private void TrySurviveLethalHit()
        {
            if (CurrentHealth > 0 || LethalHitSurvival == null) return;
            int survive = LethalHitSurvival(maxHealth);
            if (survive <= 0) return;

            CurrentHealth = Mathf.Min(survive, maxHealth);
            if (enablePostHitInvulnerability) _invulnTimer = postHitInvulnSeconds;
        }

        private void TriggerFlash(Color flashColor)
        {
            _flashTimer = hitFlashDuration;
            if (flashRenderers == null) return;
            for (int i = 0; i < flashRenderers.Length; i++)
            {
                if (flashRenderers[i] != null)
                {
                    flashRenderers[i].color = flashColor;
                }
            }
        }

        private void RestoreColors()
        {
            if (flashRenderers == null || _originalColors == null) return;
            int len = Mathf.Min(flashRenderers.Length, _originalColors.Length);
            for (int i = 0; i < len; i++)
            {
                if (flashRenderers[i] != null)
                {
                    flashRenderers[i].color = _originalColors[i];
                }
            }
        }

        private void SetRenderersVisible(bool visible)
        {
            if (flashRenderers == null) return;
            for (int i = 0; i < flashRenderers.Length; i++)
            {
                if (flashRenderers[i] != null)
                {
                    flashRenderers[i].enabled = visible;
                }
            }
        }
    }
}
