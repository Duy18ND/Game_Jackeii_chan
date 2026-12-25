using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// A village child in the stick game. HealthComponent only receives the taps: its HP is refilled every time, the
    /// child cannot be knocked out or grabbed, and it is no Tâm target.
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    public class Playmate : MonoBehaviour, IHitReactionModifier
    {
        private const float SitHeightScale = 0.6f;
        private const float TapPushScale = 0.3f;

        [SerializeField] private Hitbox2D stick;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer raisedStick;

        private FighterMotor _motor;
        private HealthComponent _health;
        private PlaymateMind _mind;
        private AttackDef _tap;
        private Vector3 _standingScale = Vector3.one;

        public bool IsStriking => _mind != null && _mind.IsStriking;
        public bool IgnoresHits => _mind == null || !_mind.CanBeTouched;

        public event Action OnSatDown;

        public void Configure(Hitbox2D stickHitbox, Transform visual, SpriteRenderer raised)
        {
            stick = stickHitbox;
            visualRoot = visual;
            raisedStick = raised;
        }

        public void SetUp(MockFightSettings settings, AttackDef tap)
        {
            _mind = new PlaymateMind(settings);
            _tap = tap;
        }

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _health = GetComponent<HealthComponent>();
            if (visualRoot != null) _standingScale = visualRoot.localScale;
            ShowStick(false);
        }

        private void OnEnable()
        {
            _health.OnDamaged += HandleTouched;
            _health.OnStaggered += HandleParried;
        }

        private void OnDisable()
        {
            _health.OnDamaged -= HandleTouched;
            _health.OnStaggered -= HandleParried;
            StopPlaying();
        }

        public void BeginPlaying(Vector2 position, float delaySeconds)
        {
            _motor.TeleportTo(position);
            SetHeight(1f);
            _mind.Begin(delaySeconds);
        }

        public void StopPlaying()
        {
            LowerStick();
            if (_motor != null) _motor.SetHorizontalInput(0f);
            if (_mind == null || _mind.State == PlaymateState.Idle) return;
            _mind.Stop();
            SetHeight(1f);
        }

        public void TickPlaying(float dt, Vector3 lamPosition, bool mayStrike)
        {
            float dx = lamPosition.x - transform.position.x;
            PlaymateState before = _mind.State;
            PlaymateState state = _mind.Tick(dt, Mathf.Abs(dx), mayStrike);
            int direction = dx >= 0f ? 1 : -1;

            bool walking = state == PlaymateState.Approach && Mathf.Abs(dx) > 1.2f;
            _motor.SetMovementLocked(!walking);
            _motor.SetHorizontalInput(walking ? direction : 0f);
            if (state == before) return;

            LowerStick();
            if (state == PlaymateState.Raise)
            {
                _motor.SetFacingDirection(direction);
                ShowStick(true);
            }
            else if (state == PlaymateState.Swing)
            {
                stick.Activate(_tap, gameObject, _motor.FacingDirection, isFromEnemy: true); // last: may be parried at once
            }
        }

        public HitReaction ModifyHitReaction(in HitInfo hit, HitReaction normal) => new HitReaction(0f, TapPushScale);

        private void HandleTouched(HitInfo hit, int damage, bool guarded, bool parried)
        {
            _health.SetCurrentHealth(_health.MaxHealth);
            LowerStick();
            if (!_mind.Touch()) return;
            SetHeight(SitHeightScale);
            OnSatDown?.Invoke();
        }

        private void HandleParried(float seconds)
        {
            LowerStick();
            _mind?.Interrupt();
        }

        private void LowerStick()
        {
            if (stick != null) stick.Deactivate();
            ShowStick(false);
        }

        private void ShowStick(bool raised)
        {
            if (raisedStick != null) raisedStick.enabled = raised;
        }

        private void SetHeight(float scale)
        {
            if (visualRoot == null || _motor == null) return;
            visualRoot.localScale = new Vector3(Mathf.Abs(_standingScale.x) * _motor.FacingDirection, _standingScale.y * scale, _standingScale.z);
        }
    }
}
