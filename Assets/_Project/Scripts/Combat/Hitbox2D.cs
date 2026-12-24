using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Trigger-only Hitbox on layer 8 (Hitbox). Enabled strictly during AttackDef activeFrames.
    /// Uses OverlapCollider with a preallocated buffer so contacts resolve reliably with Kinematic bodies.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Hitbox2D : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer attackFlashVisual;

        private BoxCollider2D _collider;
        private ContactFilter2D _hurtboxFilter;
        private readonly Collider2D[] _overlapBuffer = new Collider2D[8];
        private readonly HashSet<Collider2D> _hitTargets = new HashSet<Collider2D>(8);

        private HitInfo _activeHit;
        private bool _isActive;

        public bool IsActive => _isActive;

        /// <summary>Raised once per target actually hit (used for weapon durability).</summary>
        public event System.Action<AttackDef> OnHitLanded;

        public void SetAttackFlashVisual(SpriteRenderer flashRenderer)
        {
            attackFlashVisual = flashRenderer;
        }

        private void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            _collider.isTrigger = true;
            _collider.enabled = false;

            _hurtboxFilter = new ContactFilter2D
            {
                useLayerMask = true,
                useTriggers = true
            };
            _hurtboxFilter.SetLayerMask(1 << 9); // Layer 9: Hurtbox

            if (attackFlashVisual != null)
            {
                attackFlashVisual.enabled = false;
            }
        }

        public void Activate(AttackDef attack, GameObject attacker, int facingDirection, bool isFromEnemy, int damageOverride = 0)
        {
            if (attack == null) return;

            _hitTargets.Clear();
            _activeHit = new HitInfo(attack, attacker, facingDirection, isFromEnemy, damageOverride);

            int dir = facingDirection >= 0 ? 1 : -1;
            _collider.size = attack.hitboxSize;
            _collider.offset = new Vector2(attack.hitboxOffset.x * dir, attack.hitboxOffset.y);
            _collider.enabled = true;
            _isActive = true;

            if (attackFlashVisual != null)
            {
                attackFlashVisual.transform.localPosition = new Vector3(_collider.offset.x, _collider.offset.y, 0f);
                attackFlashVisual.transform.localScale = new Vector3(_collider.size.x, _collider.size.y, 1f);
                attackFlashVisual.color = attack.isHeavy
                    ? new Color(DongHoPalette.DoSon.r, DongHoPalette.DoSon.g, DongHoPalette.DoSon.b, 0.85f)
                    : new Color(DongHoPalette.VangHoaHoe.r, DongHoPalette.VangHoaHoe.g, DongHoPalette.VangHoaHoe.b, 0.78f);
                attackFlashVisual.enabled = true;
            }

            ScanTargets();
        }

        public void Deactivate()
        {
            _isActive = false;
            if (_collider != null) _collider.enabled = false;
            if (attackFlashVisual != null) attackFlashVisual.enabled = false;
        }

        private void FixedUpdate()
        {
            if (!_isActive) return;
            ScanTargets();
        }

        private void ScanTargets()
        {
            Vector2 worldCenter = (Vector2)transform.position + _collider.offset;
            int count = Physics2D.OverlapBox(worldCenter, _collider.size, 0f, _hurtboxFilter, _overlapBuffer);
            for (int i = 0; i < count; i++)
            {
                Collider2D other = _overlapBuffer[i];
                if (other == null) continue;

                if (!_hitTargets.Add(other)) continue;

                if (other.TryGetComponent<Hurtbox2D>(out Hurtbox2D hurtbox))
                {
                    if (hurtbox.TryReceiveHit(_activeHit)) OnHitLanded?.Invoke(_activeHit.Attack);
                }
            }
        }
    }
}
