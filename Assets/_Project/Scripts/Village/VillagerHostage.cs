using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// A villager threatened by Lính Bóng. Never loses HP: direct melee only costs Tâm, area and
    /// thrown attacks pass through (Hurtbox2D, GDD v2 §12).
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class VillagerHostage : MonoBehaviour, IProtectedHitTarget
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Collider2D hurtbox;

        private float _leaveTimer;

        public bool IsProtectedFromUnfairHits => true;

        public void Configure(Transform visual, Collider2D hurtboxCollider)
        {
            visualRoot = visual;
            hurtbox = hurtboxCollider;
        }

        public void OnDirectMeleeHitWhileProtected(in HitInfo hit)
        {
            AttackDeliveryKind kind = hit.Attack != null ? hit.Attack.deliveryKind : AttackDeliveryKind.DirectMelee;
            if (TamService.Active != null) TamService.Active.TryRecordHitVillager(kind);
        }

        /// <summary>Cowering between the guards again (also after the player respawns).</summary>
        public void Threaten()
        {
            _leaveTimer = 0f;
            SetPresent(true);
            SetHeight(0.6f);
        }

        /// <summary>Stands up, then walks off after a moment.</summary>
        public void Free(float leaveSeconds)
        {
            SetHeight(1f);
            _leaveTimer = leaveSeconds;
        }

        public void Leave() => SetPresent(false);

        private void Update()
        {
            if (_leaveTimer <= 0f) return;
            _leaveTimer -= Time.deltaTime;
            if (_leaveTimer <= 0f) Leave();
        }

        private void SetPresent(bool present)
        {
            if (visualRoot != null) visualRoot.gameObject.SetActive(present);
            if (hurtbox != null) hurtbox.enabled = present;
        }

        private void SetHeight(float scale)
        {
            if (visualRoot != null) visualRoot.localScale = new Vector3(1f, scale, 1f);
        }
    }
}
