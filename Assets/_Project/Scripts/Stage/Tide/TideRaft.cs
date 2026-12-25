using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// A raft that floats up with a tide zone and carries Truong. Moves before FighterMotor in the same fixed step:
    /// the motor only casts for ground, it is not pushed by it.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class TideRaft : MonoBehaviour
    {
        private const float RideTolerance = 0.12f;

        [SerializeField] private TideZone zone;
        [SerializeField] private FighterMotor rider;
        [SerializeField] private float restTopY = 0.35f;
        [SerializeField] private float freeboard = 0.2f;

        private Rigidbody2D _body;
        private Rigidbody2D _riderBody;
        private BoxCollider2D _box;
        private float _topOffset;

        public void Configure(TideZone tideZone, FighterMotor player, float restTop, float heightAboveWater)
        {
            zone = tideZone;
            rider = player;
            restTopY = restTop;
            freeboard = heightAboveWater;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _box = GetComponent<BoxCollider2D>();
            _topOffset = _box.offset.y + _box.size.y * 0.5f;
            if (rider != null) _riderBody = rider.GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (zone == null) return;

            float top = _body.position.y + _topOffset;
            float delta = TideRules.RaftTopY(zone.SurfaceY, restTopY, freeboard) - top;
            if (Mathf.Abs(delta) < 0.0001f) return;

            if (delta > 0f && IsRiding(top)) _riderBody.position += new Vector2(0f, delta);
            _body.MovePosition(_body.position + new Vector2(0f, delta));
        }

        private bool IsRiding(float top)
        {
            if (_riderBody == null || !rider.IsGrounded) return false;
            Vector2 feet = _riderBody.position;
            float reach = (_box.size.x + (rider.Config != null ? rider.Config.standingWidth : 1f)) * 0.5f;
            return Mathf.Abs(feet.x - (_body.position.x + _box.offset.x)) < reach && Mathf.Abs(feet.y - top) < RideTolerance;
        }
    }
}
