using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1-07: Mid-height mud ball projectile thrown by linh_bong_nem_bun.
    /// Can be guarded or parried (AttackHeight.Giua). On direct unguarded hit, applies 40% slow for 1.0s.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class MudProjectile2D : MonoBehaviour
    {
        private AttackDef _attackDef;
        private GameObject _owner;
        private int _direction;
        private float _speed;
        private float _lifetime;
        private float _slowMultiplier;
        private float _slowDuration;
        private bool _active;

        private BoxCollider2D _collider;
        private SpriteRenderer _renderer;
        private ContactFilter2D _hurtboxFilter;
        private readonly Collider2D[] _hitBuffer = new Collider2D[4];

        public void InitializeVisual(Sprite sprite)
        {
            _collider = GetComponent<BoxCollider2D>();
            _collider.isTrigger = true;
            _collider.size = new Vector2(0.45f, 0.45f);

            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer == null) _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = sprite;
            _renderer.color = DongHoPalette.NauBun;
            _renderer.sortingOrder = 16;
            transform.localScale = new Vector3(0.45f, 0.45f, 1f);

            _hurtboxFilter = new ContactFilter2D
            {
                useLayerMask = true,
                useTriggers = true
            };
            _hurtboxFilter.SetLayerMask(1 << 9); // Hurtbox
            gameObject.SetActive(false);
        }

        public void Launch(
            Vector2 startPosition,
            int direction,
            AttackDef attackDef,
            GameObject owner,
            float speed,
            float lifetime,
            float slowMultiplier,
            float slowDuration)
        {
            if (_collider == null)
            {
                _collider = GetComponent<BoxCollider2D>();
                _collider.isTrigger = true;
                _hurtboxFilter = new ContactFilter2D { useLayerMask = true, useTriggers = true };
                _hurtboxFilter.SetLayerMask(1 << 9);
            }

            transform.position = new Vector3(startPosition.x, startPosition.y, 0f);
            _direction = direction >= 0 ? 1 : -1;
            _attackDef = attackDef;
            _owner = owner;
            _speed = Mathf.Max(1f, speed);
            _lifetime = Mathf.Max(0.2f, lifetime);
            _slowMultiplier = Mathf.Clamp(slowMultiplier, 0.2f, 1f);
            _slowDuration = Mathf.Max(0f, slowDuration);
            _active = true;
            gameObject.SetActive(true);
        }

        private void FixedUpdate()
        {
            if (!_active) return;

            float dt = Time.fixedDeltaTime;
            transform.position += new Vector3(_direction * _speed * dt, 0f, 0f);
            _lifetime -= dt;

            if (_lifetime <= 0f)
            {
                Despawn();
                return;
            }

            int hits = Physics2D.OverlapBox(transform.position, _collider.size, 0f, _hurtboxFilter, _hitBuffer);
            for (int i = 0; i < hits; i++)
            {
                Collider2D col = _hitBuffer[i];
                if (col == null) continue;
                if (!col.TryGetComponent(out Hurtbox2D hurtbox)) continue;
                if (!hurtbox.BelongsToPlayer) continue;

                HealthComponent targetHealth = hurtbox.OwnerHealth;
                int hpBefore = targetHealth != null ? targetHealth.CurrentHealth : 0;
                bool wasGuarding = targetHealth != null && targetHealth.TryGetComponent(out GuardSystem g) && g.IsGuarding;

                HitInfo hit = new HitInfo(_attackDef, _owner, _direction, isFromEnemy: true);
                hurtbox.ReceiveHit(hit);

                // Apply 1s mud slow only if the hit landed unguarded (direct hit)
                if (targetHealth != null && targetHealth.CurrentHealth < hpBefore && !wasGuarding)
                {
                    if (targetHealth.TryGetComponent(out FighterMotor targetMotor))
                    {
                        targetMotor.ApplySlow(_slowMultiplier, _slowDuration);
                        M0DebugState.PushFrameLog($"[Bùn] Trúng bùn -> Chậm {(1f - _slowMultiplier) * 100f:F0}% trong {_slowDuration:F1}s!");
                    }
                }

                Despawn();
                return;
            }
        }

        public void Despawn()
        {
            _active = false;
            gameObject.SetActive(false);
        }
    }
}
