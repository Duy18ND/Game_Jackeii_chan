using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Sounds of one fighter: hits received, attacks, specials, steps, jumps, and for Trường weapon changes,
    /// coins and food. Listens to events; polls only what has no event (attack start, grounded).
    /// </summary>
    public class FighterAudio : MonoBehaviour
    {
        private HealthComponent _health;
        private GuardSystem _guard;
        private ComboRunner _combo;
        private FighterMotor _motor;
        private EnemyBrain _enemy;
        private WeaponHolder _weapon;
        private CoinWallet _wallet;

        private AttackPhase _lastPhase;
        private AttackDef _lastAttack;
        private EnemyBrainState _lastEnemyState;
        private bool _wasGrounded = true;
        private float _airSeconds;
        private float _walked;
        private int _lastHealth;
        private int _lastCoins;
        private bool _hadWeapon;
        private int _lastDurability;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _guard = GetComponent<GuardSystem>();
            _combo = GetComponent<ComboRunner>();
            _motor = GetComponent<FighterMotor>();
            _enemy = GetComponent<EnemyBrain>();
            _weapon = GetComponent<WeaponHolder>();
            _wallet = GetComponent<CoinWallet>();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _lastHealth = _health.CurrentHealth;
                _health.OnDamaged += HandleDamaged;
                _health.OnHealthChanged += HandleHealthChanged;
                _health.OnDied += HandleDied;
            }
            if (_weapon != null)
            {
                RememberWeapon();
                _weapon.OnWeaponChanged += HandleWeaponChanged;
            }
            if (_wallet != null)
            {
                _lastCoins = _wallet.Amount;
                _wallet.OnChanged += HandleCoins;
            }
            _wasGrounded = true;
            _walked = 0f;
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnHealthChanged -= HandleHealthChanged;
                _health.OnDied -= HandleDied;
            }
            if (_weapon != null) _weapon.OnWeaponChanged -= HandleWeaponChanged;
            if (_wallet != null) _wallet.OnChanged -= HandleCoins;
        }

        // HealthComponent.Awake has filled HP by now, whatever the component order.
        private void Start()
        {
            if (_health != null) _lastHealth = _health.CurrentHealth;
        }

        private void Update()
        {
            UpdateAttack();
            UpdateMovement();
        }

        private void UpdateAttack()
        {
            if (_combo != null)
            {
                AttackPhase phase = _combo.Phase;
                AttackDef attack = _combo.CurrentAttack;
                bool special = attack != null && FighterSoundRules.IsSpecialAttack(attack.attackId);

                // Specials sound as they start; ordinary attacks when the strike comes out.
                if (special && phase == AttackPhase.Startup && (_lastPhase != AttackPhase.Startup || _lastAttack != attack))
                {
                    Play(SfxId.SpecialInkRush);
                    Play(SfxId.Shout);
                }
                else if (!special && attack != null && phase == AttackPhase.Active && _lastPhase != AttackPhase.Active)
                {
                    Play(FighterSoundRules.IsWeaponAttack(attack.attackId, false) ? SfxId.WeaponSwing : SfxId.Whoosh);
                }
                _lastPhase = phase;
                _lastAttack = attack;
            }

            if (_enemy != null)
            {
                EnemyBrainState state = _enemy.State;
                if (state != _lastEnemyState)
                {
                    if (state == EnemyBrainState.Active) Play(SfxId.Whoosh);
                    else if (state == EnemyBrainState.GrabLunge) Play(SfxId.Shout);
                }
                _lastEnemyState = state;
            }
        }

        private void UpdateMovement()
        {
            if (_motor == null || SfxPlayer.Active == null || SfxPlayer.Active.Mix == null) return;
            if (Time.deltaTime <= 0f) return;

            AudioMixSettings mix = SfxPlayer.Active.Mix;
            bool grounded = _motor.IsGrounded;
            bool busy = _health != null && (_health.IsDead || _health.IsInHitstun);

            if (!grounded)
            {
                if (_wasGrounded && _motor.Velocity.y > 0f && !busy) Play(SfxId.Jump);
                _airSeconds += Time.deltaTime;
            }
            else
            {
                if (!_wasGrounded && _airSeconds >= mix.landMinAirSeconds) Play(SfxId.Land);
                _airSeconds = 0f;

                float speed = Mathf.Abs(_motor.Velocity.x);
                if (!busy && !_motor.IsMovementLocked && speed >= mix.footstepMinSpeed)
                {
                    _walked += speed * Time.deltaTime;
                    if (_walked >= mix.footstepStride)
                    {
                        _walked = 0f;
                        Play(SfxId.Footstep);
                    }
                }
            }
            _wasGrounded = grounded;
        }

        private void HandleDamaged(HitInfo hit, int damage, bool guarded, bool parried)
        {
            if (hit.Attack == null) return;
            // DrumCueService already clacks on a parry.
            if (parried && DrumCueService.Active != null) return;

            bool guardBroken = guarded && (_guard != null ? _guard.IsGuardBroken : hit.Attack.breaksGuard);
            bool weapon = FighterSoundRules.IsWeaponAttack(hit.Attack.attackId,
                hit.Attack.deliveryKind == AttackDeliveryKind.ThrownWeapon);
            Play(FighterSoundRules.ForHit(guarded, parried, guardBroken, hit.Attack.isHeavy, weapon));
        }

        // Only Trường eats: food is the one heal. A respawn refill starts from 0 HP and stays silent.
        private void HandleHealthChanged(int current, int max)
        {
            if (CompareTag("Player") && _lastHealth > 0 && current > _lastHealth) Play(SfxId.Eat);
            _lastHealth = current;
        }

        private void HandleDied() => Play(SfxId.Shout);

        private void HandleCoins(int amount)
        {
            if (amount > _lastCoins) Play(SfxId.Coin);
            _lastCoins = amount;
        }

        private void HandleWeaponChanged()
        {
            if (_hadWeapon && !_weapon.HasWeapon)
            {
                bool hurt = (_health != null && _health.IsInHitstun) || (_guard != null && _guard.IsGuardBroken)
                            || (GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling);
                Play(FighterSoundRules.ForWeaponLost(_lastDurability, _combo != null && _combo.IsAttacking, hurt));
            }
            RememberWeapon();
        }

        private void RememberWeapon()
        {
            _hadWeapon = _weapon.HasWeapon;
            _lastDurability = _weapon.Durability;
        }

        private static void Play(SfxId id)
        {
            if (SfxPlayer.Active != null) SfxPlayer.Active.Play(id);
        }
    }
}
