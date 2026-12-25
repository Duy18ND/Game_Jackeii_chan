using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M4-05: turns one fighter's existing events and state into effects. Every component is optional, so it
    /// works for Truong and for enemies.
    /// </summary>
    public class VfxFighterFx : MonoBehaviour
    {
        [SerializeField] private SpecialMoveDef[] specialMoves;

        private HealthComponent _health;
        private GuardSystem _guard;
        private FighterMotor _motor;
        private ComboRunner _combo;
        private WeaponHolder _weapons;

        private bool _wasGrounded = true;
        private bool _wasDashing;
        private float _airSeconds;
        private int _chargeHandle;
        private int _bannerHandle;
        private AttackDef _lastAttack;
        private AttackPhase _lastPhase;
        private bool _hadWeapon;
        private int _lastDurability;
        private Transform _camera;

        public void Configure(SpecialMoveDef[] moves)
        {
            specialMoves = moves;
        }

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _guard = GetComponent<GuardSystem>();
            _motor = GetComponent<FighterMotor>();
            _combo = GetComponent<ComboRunner>();
            _weapons = GetComponent<WeaponHolder>();
        }

        private void OnEnable()
        {
            if (_health != null) _health.OnDamaged += HandleDamaged;
            if (_weapons != null) _weapons.OnWeaponChanged += HandleWeaponChanged;
            _wasGrounded = true;
            _wasDashing = false;
            _airSeconds = 0f;
            _lastAttack = null;
            _lastPhase = AttackPhase.Idle;
            RememberWeapon();
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnDamaged -= HandleDamaged;
            if (_weapons != null) _weapons.OnWeaponChanged -= HandleWeaponChanged;
            StopCharge();
        }

        private void LateUpdate()
        {
            VfxPlayer player = VfxPlayer.Active;
            if (player == null || player.Library == null) return;
            UpdateDust(player);
            UpdateCharge(player);
            UpdateSpecial(player);
            if (_weapons != null) RememberWeapon();
        }

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parried)
        {
            VfxPlayer player = VfxPlayer.Active;
            if (player == null || hit.Attack == null || parried) return; // the parry seal has its own effect

            int dir = hit.FacingDirection;
            Vector3 at = transform.position + new Vector3(-dir * 0.3f, VfxRules.HitHeight(hit.Attack.height), 0f);

            if (VfxRules.IsGuardBreak(guarded, parried, _guard != null, _guard != null && _guard.IsGuardBroken,
                    hit.Attack.breaksGuard))
            {
                player.Play(VfxKind.GuardShards, at, dir);
                return;
            }

            if (guarded || finalDamage <= 0) return;
            player.Play(hit.Attack.isHeavy ? VfxKind.SlashHeavy : VfxKind.SlashLight, at, dir);
        }

        private void UpdateDust(VfxPlayer player)
        {
            if (_motor == null) return;
            VfxLibrary library = player.Library;
            bool grounded = _motor.IsGrounded;

            if (VfxRules.IsLanding(_wasGrounded, grounded, _airSeconds, library.minAirSecondsForDust))
            {
                player.Play(VfxKind.DustLand, transform.position);
            }
            _airSeconds = grounded ? 0f : _airSeconds + Time.deltaTime;
            _wasGrounded = grounded;

            float walk = _motor.Config != null ? _motor.Config.moveSpeed : 0f;
            float vx = _motor.Velocity.x;
            bool dashing = VfxRules.IsDashing(grounded, _health != null && _health.IsInHitstun, vx, walk,
                library.dashSpeedRatio);
            if (dashing && !_wasDashing)
            {
                player.Play(VfxKind.DustDash, transform.position, vx >= 0f ? 1 : -1);
            }
            _wasDashing = dashing;
        }

        private void UpdateCharge(VfxPlayer player)
        {
            if (_combo == null || !_combo.IsCharging)
            {
                StopCharge();
                return;
            }

            if (!player.IsAlive(_chargeHandle))
            {
                _chargeHandle = player.Play(VfxKind.ChargeRoll, Vector3.zero, 1, transform);
            }
            Vector2 range = player.Library.chargeScale;
            player.SetScale(_chargeHandle, Mathf.Lerp(range.x, range.y, _combo.ChargeNormalized));
        }

        private void StopCharge()
        {
            if (_chargeHandle == 0) return;
            if (VfxPlayer.Active != null) VfxPlayer.Active.Stop(_chargeHandle);
            _chargeHandle = 0;
        }

        private void UpdateSpecial(VfxPlayer player)
        {
            if (_combo == null || specialMoves == null) return;
            AttackDef attack = _combo.CurrentAttack;
            AttackPhase phase = _combo.Phase;
            bool started = phase == AttackPhase.Startup && (attack != _lastAttack || _lastPhase != AttackPhase.Startup);
            _lastAttack = attack;
            _lastPhase = phase;
            if (!started || attack == null) return;

            for (int i = 0; i < specialMoves.Length; i++)
            {
                SpecialMoveDef move = specialMoves[i];
                if (move == null || move.attack != attack) continue;

                int facing = _motor != null ? _motor.FacingDirection : 1;
                // Hổ Khiếu (Lùi + I) is the ink shock wave; TryUseSpecial turns Truong back to the front first.
                VfxKind kind = move.input == SpecialMoveInput.Back ? VfxKind.RoarWave : VfxKind.SpecialTrail;
                player.Play(kind, transform.position, facing);
                PlayBanner(player, move.moveId);
                return;
            }
        }

        private void PlayBanner(VfxPlayer player, string moveId)
        {
            Sprite banner = player.Library.FindBanner(moveId);
            if (banner == null) return;
            if (_camera == null && Camera.main != null) _camera = Camera.main.transform;
            if (_camera == null) return;
            player.Stop(_bannerHandle);
            Vector2 offset = player.Library.bannerCameraOffset;
            _bannerHandle = player.Play(VfxKind.MoveName, new Vector3(offset.x, offset.y, 0f), 1, _camera, 1f, 0f, banner);
        }

        private void HandleWeaponChanged()
        {
            VfxPlayer player = VfxPlayer.Active;
            if (player != null && VfxRules.IsWeaponBreak(_hadWeapon, _lastDurability, _weapons.HasWeapon,
                    _combo != null && _combo.IsAttacking, _health != null && _health.IsInHitstun))
            {
                int facing = _motor != null ? _motor.FacingDirection : 1;
                player.Play(VfxKind.WeaponSplinters, transform.position + new Vector3(facing * 0.9f, 1.6f, 0f), facing);
            }
            RememberWeapon();
        }

        private void RememberWeapon()
        {
            if (_weapons == null) return;
            _hadWeapon = _weapons.HasWeapon;
            _lastDurability = _weapons.Durability;
        }
    }
}
