using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Simple M0 test enemy (Xanh Chàm #2F4A6B) cycling through Giua, Cao (crouchable), and Thap/Heavy attacks
    /// every 2s so the developer can test directional guard, 100 guard stamina, crouch-dodge, and jump-over in M0.
    /// Real 5-variant Lính Bóng AI belongs to M1.
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    public class SimpleEnemy : MonoBehaviour
    {
        [Header("Attacks (GDD v2 M0-07 height variety)")]
        [SerializeField] private AttackDef midPunch;
        [SerializeField] private AttackDef highSweep;
        [SerializeField] private AttackDef lowSweep;
        [SerializeField] private AttackDef heavyPunch;
        [SerializeField] private Hitbox2D hitbox;

        [Header("Simple M0 AI")]
        [SerializeField] private float detectRange = 14f;
        [SerializeField] private float attackRange = 1.65f;
        [SerializeField] private float attackCooldownSeconds = 2.0f;
        [SerializeField] private float moveSpeedFactor = 0.55f;

        [Header("Visual")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer telegraphIndicator;
        [SerializeField] private Transform playerTarget;

        private FighterMotor _motor;
        private HealthComponent _health;
        private Collider2D _hurtboxCollider;

        private enum EnemyState { IdleOrChase, Startup, Active, Recovery, Dead }
        private EnemyState _state = EnemyState.IdleOrChase;

        private AttackDef _currentAttack;
        private float _stateTimer;
        private float _cooldownTimer;
        private int _attackCount;

        public bool IsDead => _state == EnemyState.Dead;
        public event Action<SimpleEnemy> OnEnemyDied;

        public void Configure(
            AttackDef midAtk,
            AttackDef highAtk,
            AttackDef lowAtk,
            AttackDef heavyAtk,
            Hitbox2D hitboxRef,
            Transform visual,
            SpriteRenderer telegraph,
            Transform target)
        {
            midPunch = midAtk;
            highSweep = highAtk;
            lowSweep = lowAtk;
            heavyPunch = heavyAtk;
            hitbox = hitboxRef;
            visualRoot = visual;
            telegraphIndicator = telegraph;
            playerTarget = target;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            var hurtbox = GetComponentInChildren<Hurtbox2D>();
            if (hurtbox != null) _hurtboxCollider = hurtbox.GetComponent<Collider2D>();
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
                _health.OnDied += HandleDied;
                _health.OnStaggered += HandleStaggered;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnDied -= HandleDied;
                _health.OnStaggered -= HandleStaggered;
            }
        }

        public void ResetEnemy(Vector2 spawnPos)
        {
            gameObject.SetActive(true);
            _state = EnemyState.IdleOrChase;
            _cooldownTimer = 0.8f;
            _attackCount = 0;
            if (hitbox != null) hitbox.Deactivate();
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (visualRoot != null) visualRoot.localRotation = Quaternion.identity;
            if (_hurtboxCollider != null) _hurtboxCollider.enabled = true;
            if (_health != null) _health.HealFull();
            if (_motor != null)
            {
                _motor.SetMovementLocked(false);
                _motor.TeleportTo(spawnPos);
            }
        }

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parryWindow)
        {
            if (_state == EnemyState.Startup || _state == EnemyState.Active)
            {
                if (hitbox != null) hitbox.Deactivate();
                if (telegraphIndicator != null) telegraphIndicator.enabled = false;
                _state = EnemyState.IdleOrChase;
                _cooldownTimer = Mathf.Max(_cooldownTimer, 0.5f);
            }
            M0DebugState.PushFrameLog($"[Địch] Trúng {hit.Attack.displayName} (-{finalDamage} máu, còn {_health.CurrentHealth}/{_health.MaxHealth})");
        }

        private void HandleStaggered(float seconds)
        {
            // Parried: the attack is cut off (no late hitbox frames after the stagger ends).
            if (hitbox != null) hitbox.Deactivate();
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (_state != EnemyState.Dead)
            {
                _state = EnemyState.IdleOrChase;
                _cooldownTimer = Mathf.Max(_cooldownTimer, 0.5f);
            }
            M0DebugState.PushFrameLog($"[Địch] Bị hóa giải -> Mất thế {seconds:F1}s");
        }

        private void HandleDied()
        {
            _state = EnemyState.Dead;
            if (hitbox != null) hitbox.Deactivate();
            if (telegraphIndicator != null) telegraphIndicator.enabled = false;
            if (_hurtboxCollider != null) _hurtboxCollider.enabled = false;
            if (_motor != null)
            {
                _motor.SetHorizontalInput(0f);
                _motor.SetMovementLocked(true);
            }
            if (visualRoot != null) visualRoot.localRotation = Quaternion.Euler(0f, 0f, 90f);
            OnEnemyDied?.Invoke(this);
        }

        private void Update()
        {
            if (_state == EnemyState.Dead) return;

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

            float dt = Time.deltaTime;
            if (_cooldownTimer > 0f) _cooldownTimer -= dt;

            switch (_state)
            {
                case EnemyState.IdleOrChase:
                    TickChaseOrStartAttack();
                    break;

                case EnemyState.Startup:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        _state = EnemyState.Active;
                        _stateTimer = _currentAttack.ActiveSeconds;
                        if (telegraphIndicator != null) telegraphIndicator.enabled = false;
                        if (hitbox != null) hitbox.Activate(_currentAttack, gameObject, _motor.FacingDirection, isFromEnemy: true);
                    }
                    break;

                case EnemyState.Active:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        _state = EnemyState.Recovery;
                        _stateTimer = _currentAttack.RecoverySeconds;
                        if (hitbox != null) hitbox.Deactivate();
                    }
                    break;

                case EnemyState.Recovery:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        _state = EnemyState.IdleOrChase;
                        _cooldownTimer = attackCooldownSeconds;
                    }
                    break;
            }
        }

        private void TickChaseOrStartAttack()
        {
            float dx = playerTarget.position.x - transform.position.x;
            float absDx = Mathf.Abs(dx);

            if (absDx > detectRange)
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(0f);
                return;
            }

            float dir = dx >= 0f ? 1f : -1f;

            if (absDx > attackRange)
            {
                _motor.SetMovementLocked(false);
                _motor.SetHorizontalInput(dir * moveSpeedFactor);
                return;
            }

            _motor.SetHorizontalInput(dir * 0.06f);
            _motor.SetMovementLocked(true);

            if (_cooldownTimer <= 0f)
            {
                _currentAttack = PickNextAttack();
                if (_currentAttack == null) return;

                _state = EnemyState.Startup;
                _stateTimer = _currentAttack.StartupSeconds;

                if (telegraphIndicator != null)
                {
                    telegraphIndicator.enabled = true;
                    ApplyTelegraphShape(_currentAttack.height);
                }
            }
        }

        private AttackDef PickNextAttack()
        {
            int idx = _attackCount % 4;
            _attackCount++;
            switch (idx)
            {
                case 0: return midPunch;
                case 1: return highSweep != null ? highSweep : midPunch;
                case 2: return lowSweep != null ? lowSweep : midPunch;
                default: return heavyPunch != null ? heavyPunch : midPunch;
            }
        }

        private void ApplyTelegraphShape(AttackHeight height)
        {
            // Shape + color signal (readable for colorblind players per GDD v2 §4.2)
            switch (height)
            {
                case AttackHeight.Cao:
                    telegraphIndicator.transform.localScale = new Vector3(1.1f, 0.22f, 1f);
                    telegraphIndicator.color = DongHoPalette.VangHoaHoe;
                    break;
                case AttackHeight.Thap:
                    telegraphIndicator.transform.localScale = new Vector3(0.25f, 0.85f, 1f);
                    telegraphIndicator.color = DongHoPalette.XanhLa;
                    break;
                case AttackHeight.ChopDo:
                    telegraphIndicator.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
                    telegraphIndicator.color = DongHoPalette.DoSon;
                    break;
                default:
                    telegraphIndicator.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
                    telegraphIndicator.color = DongHoPalette.VangHoaHoe;
                    break;
            }
        }
    }
}
