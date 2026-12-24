using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Implemented by kneeling/surrendered enemies or villagers (GDD v2 §12).
    /// Blocks AreaOfEffect and ThrownWeapon hits completely; routes DirectMelee hits for Tâm penalty handling.
    /// </summary>
    public interface IProtectedHitTarget
    {
        bool IsProtectedFromUnfairHits { get; }
        void OnDirectMeleeHitWhileProtected(in HitInfo hit);
    }

    /// <summary>
    /// Trigger-only Hurtbox on layer 9 (Hurtbox). Receives hits from Hitbox2D and forwards to HealthComponent.
    /// Enforces GDD v2 §12 anti-unfair-Tâm-penalty rule for kneeling enemies and villagers.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Hurtbox2D : MonoBehaviour
    {
        [SerializeField] private HealthComponent ownerHealth;
        [SerializeField] private bool belongsToPlayer;

        private IProtectedHitTarget _protectedTarget;

        public HealthComponent OwnerHealth => ownerHealth;
        public bool BelongsToPlayer => belongsToPlayer;

        public void Configure(HealthComponent health, bool isPlayer)
        {
            ownerHealth = health;
            belongsToPlayer = isPlayer;
            _protectedTarget = ownerHealth != null ? ownerHealth.GetComponent<IProtectedHitTarget>() : null;
        }

        private void Awake()
        {
            var col = GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            if (ownerHealth == null)
            {
                ownerHealth = GetComponentInParent<HealthComponent>();
            }
            if (ownerHealth != null)
            {
                _protectedTarget = ownerHealth.GetComponent<IProtectedHitTarget>();
            }
        }

        public void ReceiveHit(in HitInfo hit) => TryReceiveHit(hit);

        /// <summary>Like ReceiveHit, but returns true when the hit actually reached this fighter.</summary>
        public bool TryReceiveHit(in HitInfo hit)
        {
            if (ownerHealth == null || ownerHealth.IsDead) return false;
            if (hit.Attacker == ownerHealth.gameObject) return false;

            // Friendly fire guard: enemies don't hit enemies
            if (hit.IsFromEnemy && !belongsToPlayer) return false;
            if (!hit.IsFromEnemy && belongsToPlayer) return false;

            // GDD v2 §12: Kneeling surrendered enemies & villagers cannot be hit by AoE or thrown weapons
            if (_protectedTarget != null && _protectedTarget.IsProtectedFromUnfairHits)
            {
                AttackDeliveryKind kind = hit.Attack != null ? hit.Attack.deliveryKind : AttackDeliveryKind.DirectMelee;
                if (!TamRules.CanHitProtectedTarget(kind))
                {
                    M0DebugState.PushFrameLog($"[Chống trừ Tâm oan] Bỏ qua đòn {kind} lên kẻ đang quỳ/dân làng.");
                    return false;
                }

                _protectedTarget.OnDirectMeleeHitWhileProtected(hit);
                return true;
            }

            return ownerHealth.TryApplyHit(hit);
        }
    }
}
