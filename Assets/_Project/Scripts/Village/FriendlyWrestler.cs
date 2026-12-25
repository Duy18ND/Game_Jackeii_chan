using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// A villager who only wrestles. Has no Hurtbox, so strikes never touch him, and a throw on him
    /// is NotFinished, so it gives no Tâm.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class FriendlyWrestler : MonoBehaviour, IGrappleTarget, IGrappleThrowOutcome
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float bodyHalfWidth = 0.5f;

        private HealthComponent _health;
        private Vector3 _home;
        private bool _hasHome;

        public event Action OnThrown;
        public event Action OnWonThrow;
        public event Action OnBrokeAway;

        public bool Available { get; set; }

        public Transform Transform => transform;
        public HealthComponent Health => _health != null ? _health : _health = GetComponent<HealthComponent>();
        public float BodyHalfWidth => bodyHalfWidth;
        public bool IsAttackActive => false;
        public bool IsStaggered => false;
        public bool CanBeGrappled => Available && isActiveAndEnabled;
        public Vector3 Home => _hasHome ? _home : transform.position;

        public void Configure(Transform visual) => visualRoot = visual;

        private void Awake()
        {
            _home = transform.position;
            _hasHome = true;
        }

        /// <summary>Stands him back up on his mark.</summary>
        public void ResetStance()
        {
            Available = false;
            transform.position = Home;
            if (visualRoot != null) visualRoot.localRotation = Quaternion.identity;
        }

        public GrappleThrowOutcome ResolveThrowOutcome() => GrappleThrowOutcome.NotFinished;

        public void OnGrappleEntered(Transform grappler) { }

        public void OnGrappleLostThrownByPlayer(int throwDirection)
        {
            Available = false;
            if (visualRoot != null) visualRoot.localRotation = Quaternion.Euler(0f, 0f, 90f);
            OnThrown?.Invoke();
        }

        public void OnGrappleWonAgainstPlayer(int pushDirection) => OnWonThrow?.Invoke();

        // staggerEnemy is true when Truong escaped; false when the grapple was only cancelled.
        public void OnGrappleReleased(bool staggerEnemy, float staggerSeconds, int pushDirection)
        {
            if (staggerEnemy) OnBrokeAway?.Invoke();
        }
    }
}
