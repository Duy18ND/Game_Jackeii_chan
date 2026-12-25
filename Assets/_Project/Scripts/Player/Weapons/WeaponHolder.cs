using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M2-01: Truong's one weapon slot plus bare hands (GDD v2 §8). Q draws/sheathes, J uses the weapon's
    /// attacks, K throws (xích pulls), durability drops per landed hit, a heavy hit knocks the weapon away.
    /// </summary>
    public class WeaponHolder : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Hitbox2D hitbox;
        [SerializeField] private SpriteRenderer heldVisual;
        [SerializeField] private Sprite placeholderSprite;

        [Header("Pickup / Drop (Đề xuất)")]
        [SerializeField] private float pickupRangeX = 0.9f;
        [SerializeField] private float pickupRangeY = 1.5f;
        [SerializeField] private float dropDistance = 1.6f;
        [Tooltip("A dropped weapon lands at least this far short of a wall (arena walls are on the ground layer).")]
        [SerializeField] private float dropWallPadding = 0.4f;
        [SerializeField] private LayerMask groundMask = 1 << 6;

        private readonly WeaponSlot _slot = new WeaponSlot();
        private readonly Collider2D[] _pullBuffer = new Collider2D[8];

        private ComboRunner _combo;
        private FighterMotor _motor;
        private HealthComponent _health;
        private GuardSystem _guard;
        private GrappleSystem _grapple;
        private ThrownWeapon2D _projectile;
        private bool _pendingDirectDamage;

        public WeaponDef CurrentWeapon => _slot.Weapon;
        public int Durability => _slot.Durability;
        public bool HasWeapon => _slot.HasWeapon;
        public bool IsDrawn => _slot.IsDrawn;
        public bool IsDrawLocked => _slot.DrawLocked;

        public event Action OnWeaponChanged;

        public void Configure(Hitbox2D hitboxRef, SpriteRenderer heldRenderer, Sprite sprite)
        {
            hitbox = hitboxRef;
            heldVisual = heldRenderer;
            placeholderSprite = sprite;
        }

        private void Awake()
        {
            _combo = GetComponent<ComboRunner>();
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            _guard = GetComponent<GuardSystem>();
            _grapple = GetComponent<GrappleSystem>();
            CreateProjectile();
            RefreshState();
        }

        private void OnEnable()
        {
            if (hitbox != null) hitbox.OnHitLanded += HandleHitLanded;
            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
                _health.OnHealthChanged += HandleHealthChanged;
            }
        }

        private void OnDisable()
        {
            if (hitbox != null) hitbox.OnHitLanded -= HandleHitLanded;
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnHealthChanged -= HandleHealthChanged;
            }
        }

        private void OnDestroy()
        {
            if (_projectile != null) Destroy(_projectile.gameObject);
        }

        private void Update()
        {
            if (_slot.DrawLocked) return;

            var pickups = WeaponPickup2D.Active;
            Vector3 pos = transform.position;
            for (int i = pickups.Count - 1; i >= 0; i--)
            {
                WeaponPickup2D pickup = pickups[i];
                bool inRange = IsInPickupRange(pickup, pos);
                if (pickup.NeedsExit)
                {
                    if (!inRange) pickup.ClearExitRequirement();
                    continue;
                }

                // Empty slot: walking over a weapon picks it up.
                // TODO(thiết kế): GDD names no pickup button; auto-pickup when empty, Q swaps when the slot is full.
                if (inRange && !_slot.HasWeapon && CanAct(requireGrounded: false))
                {
                    TakePickup(pickup);
                    return;
                }
            }
        }

        private void LateUpdate()
        {
            // Direct damage raises OnHealthChanged without OnDamaged: during a grapple that is being thrown.
            if (!_pendingDirectDamage) return;
            _pendingDirectDamage = false;
            if (_slot.IsDrawn) DropWeapon(_motor != null ? -_motor.FacingDirection : -1);
        }

        /// <summary>Q: swap with a weapon underfoot when the slot is full, otherwise draw or sheathe.</summary>
        public bool TryToggleOrSwap()
        {
            if (_slot.DrawLocked || !CanAct(requireGrounded: false)) return false;

            if (_slot.HasWeapon)
            {
                var pickups = WeaponPickup2D.Active;
                Vector3 pos = transform.position;
                for (int i = pickups.Count - 1; i >= 0; i--)
                {
                    if (!IsInPickupRange(pickups[i], pos)) continue;
                    TakePickup(pickups[i]);
                    return true;
                }
            }

            if (!_slot.ToggleDrawn()) return false;
            M0DebugState.PushFrameLog(_slot.IsDrawn
                ? $"[Q] Rút {_slot.Weapon.displayName}"
                : $"[Q] Cất {_slot.Weapon.displayName}");
            RefreshState();
            return true;
        }

        /// <summary>K. Returns true when the weapon consumed the press, so no grab must follow.</summary>
        public bool TryHandleGrabInput()
        {
            WeaponDef weapon = _slot.Weapon;
            GrabInputAction action = WeaponRules.ResolveGrabInput(
                _slot.IsDrawn, weapon != null ? weapon.throwMode : WeaponThrowMode.Throw);
            if (action == GrabInputAction.Grapple) return false;

            if (!CanAct(requireGrounded: true)) return true;

            if (action == GrabInputAction.HeavyAttack)
            {
                if (_combo != null) _combo.TryPerformAttack(weapon.heavyAttack);
            }
            else if (action == GrabInputAction.Pull) PullEnemy(weapon);
            else Throw(weapon);
            return true;
        }

        /// <summary>Sheathes the weapon and keeps it sheathed (no draw, swap or pickup) until unlocked.</summary>
        public void SetDrawLocked(bool locked)
        {
            if (_slot.DrawLocked == locked) return;
            if (locked && _slot.IsDrawn && _combo != null) _combo.CancelCurrentAttack();
            _slot.SetDrawLocked(locked);
            RefreshState();
        }

        public void Equip(WeaponDef weapon, int durability)
        {
            _slot.Equip(weapon, durability, out WeaponDef replaced, out int replacedDurability);
            if (replaced != null) SpawnDrop(replaced, replacedDurability, transform.position);
            RefreshState();
        }

        private void TakePickup(WeaponPickup2D pickup)
        {
            WeaponDef weapon = pickup.Weapon;
            if (weapon == null) return;
            int durability = pickup.Durability;
            pickup.Consume();
            Equip(weapon, durability);
            M0DebugState.PushFrameLog($"[Binh khí] Nhặt {weapon.displayName} ({_slot.Durability}/{weapon.maxDurability})");
        }

        private bool IsInPickupRange(WeaponPickup2D pickup, Vector3 pos)
        {
            Vector3 p = pickup.transform.position;
            return Mathf.Abs(p.x - pos.x) <= pickupRangeX && Mathf.Abs(p.y - pos.y) <= pickupRangeY;
        }

        private bool CanAct(bool requireGrounded)
        {
            if (_health != null && (_health.IsDead || _health.IsInHitstun)) return false;
            if (_guard != null && (_guard.IsGuardBroken || _guard.IsGuarding)) return false;
            if (_combo != null && _combo.IsAttacking) return false;
            if (_grapple != null && _grapple.IsGrappling) return false;
            if (requireGrounded && _motor != null && !_motor.IsGrounded) return false;
            return true;
        }

        private void Throw(WeaponDef weapon)
        {
            // TODO(thiết kế): the throw has no startup/recovery frames yet (no throw animation in the grey box).
            int facing = _motor != null ? _motor.FacingDirection : 1;
            if (_projectile != null)
            {
                Vector2 start = (Vector2)transform.position + new Vector2(facing * 0.8f, weapon.throwHeight);
                _projectile.Launch(weapon, gameObject, facing, start);
            }

            _slot.Clear();
            M0DebugState.LastAttackSummary = $"Ném {weapon.displayName} ({weapon.throwDamage} dmg)";
            M0DebugState.PushFrameLog($"[Binh khí] Ném {weapon.displayName} -> về tay không");
            RefreshState();
        }

        private void PullEnemy(WeaponDef weapon)
        {
            int facing = _motor != null ? _motor.FacingDirection : 1;
            Vector2 origin = transform.position;
            Vector2 center = origin + new Vector2(facing * weapon.pullRange * 0.5f, 1.5f);
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true };
            filter.SetLayerMask(1 << 9);

            int count = Physics2D.OverlapBox(center, new Vector2(weapon.pullRange, 2f), 0f, filter, _pullBuffer);
            IGrappleTarget best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (_pullBuffer[i] == null || !_pullBuffer[i].TryGetComponent(out Hurtbox2D hurtbox)) continue;
                if (hurtbox.BelongsToPlayer || hurtbox.OwnerHealth == null) continue;
                if (!hurtbox.OwnerHealth.TryGetComponent(out IGrappleTarget target) || !target.CanBeGrappled) continue;
                // Same floor only: moving an enemy on a step to Truong's x would put it inside the step.
                if (Mathf.Abs(target.Transform.position.y - origin.y) > weapon.pullMaxHeightDifference) continue;

                float distance = Mathf.Abs(target.Transform.position.x - origin.x);
                if (distance < bestDistance)
                {
                    best = target;
                    bestDistance = distance;
                }
            }

            if (best == null)
            {
                M0DebugState.PushFrameLog("[Xích] Không có địch trong tầm kéo");
                return;
            }

            float playerHalfWidth = _motor != null && _motor.Config != null ? _motor.Config.standingWidth * 0.5f : 0.5f;
            Vector3 destination = best.Transform.position;
            destination.x = origin.x + facing * (playerHalfWidth + best.BodyHalfWidth + weapon.pullGap);
            if (best.Transform.TryGetComponent(out FighterMotor targetMotor)) targetMotor.TeleportTo(destination);
            else best.Transform.position = destination;
            best.Health.ApplyStagger(weapon.pullStaggerSeconds);

            // TODO(thiết kế): pulling costs no durability; the chain is sheathed so the next K grabs.
            _slot.Sheathe();
            M0DebugState.PushFrameLog("[Xích] Kéo địch lại sát -> tay không, bấm K để vật");
            RefreshState();
        }

        private void HandleHitLanded(AttackDef attack)
        {
            WeaponDef weapon = _slot.Weapon;
            if (weapon == null || !_slot.IsDrawn) return;
            if (attack != weapon.lightAttack && attack != weapon.heavyAttack) return;

            if (_slot.ApplyHitWear())
            {
                M0DebugState.PushFrameLog($"[Binh khí] {weapon.displayName} gãy!");
                RefreshState();
                return;
            }

            OnWeaponChanged?.Invoke();
        }

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parried)
        {
            _pendingDirectDamage = false;

            // TODO(thiết kế): only a weapon in hand can be knocked away; a sheathed one is safe.
            if (!_slot.IsDrawn || hit.Attack == null) return;
            bool guardBroken = _guard != null && _guard.IsGuardBroken;
            if (!WeaponRules.ShouldDropOnHit(hit.Attack.isHeavy, guarded, parried, guardBroken)) return;

            DropWeapon(hit.KnockbackDirection);
        }

        private void HandleHealthChanged(int current, int max)
        {
            // HealthComponent raises this just before OnDamaged for normal hits, which clears the flag again.
            if (current < max && _grapple != null && _grapple.IsGrappling) _pendingDirectDamage = true;
        }

        private void DropWeapon(int direction)
        {
            if (!_slot.HasWeapon) return;
            WeaponDef weapon = _slot.Weapon;
            int durability = _slot.Durability;
            _slot.Clear();
            float distance = dropDistance;
            Vector2 from = (Vector2)transform.position + Vector2.up * 0.5f;
            RaycastHit2D wall = Physics2D.Raycast(from, new Vector2(direction, 0f), dropDistance + dropWallPadding, groundMask);
            if (wall.collider != null) distance = Mathf.Max(0f, wall.distance - dropWallPadding);
            SpawnDrop(weapon, durability, (Vector2)transform.position + new Vector2(direction * distance, 0f));
            M0DebugState.PushFrameLog($"[Binh khí] Rơi {weapon.displayName}!");
            RefreshState();
        }

        private void SpawnDrop(WeaponDef weapon, int durability, Vector2 position)
        {
            RaycastHit2D ground = Physics2D.Raycast(position + Vector2.up, Vector2.down, 20f, groundMask);
            if (ground.collider != null) position.y = ground.point.y;
            WeaponPickup2D.Spawn(weapon, durability, position, placeholderSprite);
        }

        private void CreateProjectile()
        {
            var go = new GameObject("ThrownWeapon");
            var visualGo = new GameObject("Visual");
            visualGo.transform.SetParent(go.transform, false);
            var renderer = visualGo.AddComponent<SpriteRenderer>();
            renderer.sprite = placeholderSprite;
            renderer.sortingOrder = 16;
            _projectile = go.AddComponent<ThrownWeapon2D>();
            _projectile.Initialize(renderer);
        }

        private void RefreshState()
        {
            WeaponDef weapon = _slot.IsDrawn ? _slot.Weapon : null;

            if (_grapple != null) _grapple.IsHoldingWeapon = weapon != null;
            if (_combo != null)
            {
                _combo.SetWeaponAttacks(weapon != null ? weapon.lightAttack : null, weapon != null ? weapon.heavyAttack : null);
            }

            if (heldVisual != null)
            {
                heldVisual.enabled = weapon != null;
                if (weapon != null)
                {
                    heldVisual.color = weapon.color;
                    heldVisual.transform.localScale = new Vector3(weapon.visualSize.x, weapon.visualSize.y, 1f);
                    heldVisual.transform.localPosition = new Vector3(weapon.visualSize.x * 0.5f, 1.6f, 0f);
                }
            }

            OnWeaponChanged?.Invoke();
        }
    }
}
