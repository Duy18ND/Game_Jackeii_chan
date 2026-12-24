using UnityEngine;

namespace HacHo
{
    /// <summary>Scatter arc, collect delay and despawn timer shared by the dropped pickups. No allocations.</summary>
    public struct PickupBody
    {
        private Vector2 _velocity;
        private float _groundY;
        private float _gravity;
        private float _delay;
        private float _lifetime;
        private bool _airborne;
        private bool _expires;

        public bool CanCollect => _delay <= 0f;

        public void Launch(Vector2 velocity, float groundY, float gravity, float collectDelay, float despawnSeconds)
        {
            _velocity = velocity;
            _groundY = groundY;
            _gravity = gravity;
            _delay = collectDelay;
            _lifetime = despawnSeconds;
            _expires = despawnSeconds > 0f;
            _airborne = true;
        }

        public void StopMoving() => _airborne = false;

        /// <summary>Advances the body. Returns false once the pickup has expired.</summary>
        public bool Tick(Transform transform, float dt)
        {
            if (_delay > 0f) _delay -= dt;

            if (_airborne)
            {
                _velocity.y -= _gravity * dt;
                Vector3 position = transform.position;
                position.x += _velocity.x * dt;
                position.y += _velocity.y * dt;
                if (_velocity.y <= 0f && position.y <= _groundY)
                {
                    position.y = _groundY;
                    _airborne = false;
                }
                transform.position = position;
            }

            if (!_expires) return true;
            _lifetime -= dt;
            return _lifetime > 0f;
        }
    }
}
