using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>Straw dummy: falls over when cut, stands up again for practice or for the next trial.</summary>
    [RequireComponent(typeof(HealthComponent))]
    public class StrawDummy2D : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private Collider2D hurtbox;

        private HealthComponent _health;
        private float _standUpTimer;

        public bool IsCut { get; private set; }

        /// <summary>Seconds after which a cut dummy stands up by itself; 0 = stays down.</summary>
        public float StandUpSeconds { get; set; }

        public event Action OnCut;

        public void Configure(Transform visualRoot, Collider2D hurtboxCollider)
        {
            visual = visualRoot;
            hurtbox = hurtboxCollider;
        }

        private void Awake() => _health = GetComponent<HealthComponent>();
        private void OnEnable() => _health.OnDied += HandleDied;
        private void OnDisable() => _health.OnDied -= HandleDied;

        public void SetHealth(int health) => _health.SetMaxHealth(health);

        public void StandUp()
        {
            IsCut = false;
            _health.HealFull();
            SetFallen(false);
        }

        private void HandleDied()
        {
            IsCut = true;
            _standUpTimer = StandUpSeconds;
            SetFallen(true);
            OnCut?.Invoke();
        }

        private void Update()
        {
            if (!IsCut || StandUpSeconds <= 0f) return;
            _standUpTimer -= Time.deltaTime;
            if (_standUpTimer <= 0f) StandUp();
        }

        private void SetFallen(bool fallen)
        {
            if (visual != null) visual.localRotation = Quaternion.Euler(0f, 0f, fallen ? -80f : 0f);
            if (hurtbox != null) hurtbox.enabled = !fallen;
        }
    }
}
