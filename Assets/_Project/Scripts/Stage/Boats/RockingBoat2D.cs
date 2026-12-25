using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M5-01: a moored boat. The deck collider stays flat; only the visual tilts, so walking and jumping work as on
    /// ground. Whoever slides off is handed to the BoatRow2D the boat belongs to.
    /// </summary>
    [DefaultExecutionOrder(-50)] // before FighterMotor, so a teleport is not undone by its MovePosition
    [RequireComponent(typeof(BoxCollider2D))]
    public class RockingBoat2D : MonoBehaviour
    {
        private const int FighterMask = 1 << 7;
        private const float DeckTolerance = 0.15f;

        [SerializeField] private RockingBoatConfig config;
        [SerializeField, Min(1f)] private float width = 5f;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer hull;

        private readonly Collider2D[] _buffer = new Collider2D[12];
        private readonly List<BoatRider> _riders = new List<BoatRider>(8);
        private readonly List<FighterMotor> _riderMotors = new List<FighterMotor>(8);

        private RockingBoatTilt _tilt;
        private BoatRow2D _row;
        private ContactFilter2D _filter;
        private Color _hullColor;
        private float _driftFrom;
        private float _driftTo;
        private float _driftTime;
        private float _driftSeconds;

        public float CenterX => transform.position.x;
        /// <summary>Height of the deck: the boat's origin is the middle of its top side.</summary>
        public float DeckY => transform.position.y;
        public float HalfWidth => width * 0.5f;
        public float MinX => CenterX - HalfWidth;
        public float MaxX => CenterX + HalfWidth;
        public float Angle => _tilt != null ? _tilt.Angle : 0f;
        /// <summary>False: nobody climbs out of the water onto this boat (a boss boat during the fight).</summary>
        public bool AcceptsSwimmers { get; set; } = true;

        public void Configure(RockingBoatConfig boatConfig, float boatWidth, Transform visual, SpriteRenderer hullRenderer)
        {
            config = boatConfig;
            width = boatWidth;
            visualRoot = visual;
            hull = hullRenderer;
        }

        internal void SetRow(BoatRow2D row) => _row = row;

        private void Awake()
        {
            if (config == null)
            {
                Debug.LogError("[RockingBoat2D] Missing config; run M5BossBuilder again", this);
                enabled = false;
                return;
            }
            _tilt = new RockingBoatTilt(config.settings);
            _filter = new ContactFilter2D { useLayerMask = true, useTriggers = false };
            _filter.SetLayerMask(FighterMask);
            if (hull != null) _hullColor = hull.color;
        }

        private void OnDisable() => ResetTilt();

        public void ResetTilt()
        {
            if (_tilt == null) return;
            _tilt.Reset();
            ShowTilt();
        }

        /// <summary>
        /// Keeps an enemy from walking off this boat. Tilting him off still works. Call it again after moving him
        /// to another boat.
        /// </summary>
        public void Confine(FighterMotor fighter)
        {
            if (fighter != null) fighter.SetWorldBounds(MinX, MaxX);
        }

        /// <summary>Slides the empty boat sideways (opening the way after a boss fight).</summary>
        public void DriftTo(float centerX, float seconds)
        {
            _driftFrom = CenterX;
            _driftTo = centerX;
            _driftTime = 0f;
            _driftSeconds = Mathf.Max(0.01f, seconds);
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            TickDrift(dt);
            CollectRiders();
            bool fall = _tilt.Step(dt, _riders);
            ShowTilt();
            if (!fall || _row == null) return;

            for (int i = 0; i < _riders.Count; i++)
            {
                if (_tilt.IsSliding(_riders[i])) _row.DropIntoWater(_riderMotors[i]);
            }
        }

        private void TickDrift(float dt)
        {
            if (_driftSeconds <= 0f) return;
            _driftTime += dt;
            float t = Mathf.Clamp01(_driftTime / _driftSeconds);
            Vector3 position = transform.position;
            position.x = Mathf.Lerp(_driftFrom, _driftTo, Mathf.SmoothStep(0f, 1f, t));
            transform.position = position;
            if (t >= 1f) _driftSeconds = 0f;
        }

        private void CollectRiders()
        {
            _riders.Clear();
            _riderMotors.Clear();
            var center = new Vector2(CenterX, DeckY + 0.5f);
            int count = Physics2D.OverlapBox(center, new Vector2(width, 0.8f), 0f, _filter, _buffer);
            for (int i = 0; i < count; i++)
            {
                if (!_buffer[i].TryGetComponent(out FighterMotor motor) || !motor.IsGrounded) continue;
                if (Mathf.Abs(motor.transform.position.y - DeckY) > DeckTolerance) continue;
                if (motor.TryGetComponent(out HealthComponent health) && health.IsDead) continue;

                _riders.Add(DescribeRider(motor));
                _riderMotors.Add(motor);
            }
        }

        private BoatRider DescribeRider(FighterMotor motor)
        {
            float offset = (motor.transform.position.x - CenterX) / HalfWidth;
            if (motor.TryGetComponent(out IBoatPassenger passenger))
            {
                return new BoatRider(offset, passenger.BoatWeight, buildsLean: false, canSlip: false);
            }

            if (motor.TryGetComponent(out PlayerController player))
            {
                // TODO(thiết kế): nobody slides off during a grapple, nor while a story sequence holds the controls.
                bool grappling = GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling;
                return new BoatRider(offset, 1f, buildsLean: true, canSlip: player.enabled && !grappling);
            }

            // TODO(thiết kế): enemies weigh on the boat but standing long does not lean it further, otherwise one
            // waiting at the edge for Truong would drown himself.
            bool canSlip = motor.TryGetComponent(out EnemyBrain enemy) && enemy.IsCombatActive;
            return new BoatRider(offset, 1f, buildsLean: false, canSlip: canSlip);
        }

        private void ShowTilt()
        {
            if (visualRoot != null) visualRoot.localRotation = Quaternion.Euler(0f, 0f, -_tilt.Angle);
            if (hull != null) hull.color = _tilt.IsWarning ? DongHoPalette.DoSon : _hullColor;
        }
    }
}
