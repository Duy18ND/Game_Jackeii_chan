using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Pure tilt of one boat, covered by M5BossTests. Positive angles mean the right side is low.
    /// </summary>
    public sealed class RockingBoatTilt
    {
        private readonly RockingBoatSettings _settings;
        private float _lean;
        private float _slideTimer;

        public RockingBoatTilt(RockingBoatSettings settings)
        {
            _settings = settings;
        }

        public float Angle { get; private set; }
        public bool IsWarning => Mathf.Abs(Angle) > _settings.warningAngle;

        public void Reset()
        {
            Angle = 0f;
            _lean = 0f;
            _slideTimer = 0f;
        }

        /// <summary>Returns true in the step in which the riders for whom IsSliding is true fall off.</summary>
        public bool Step(float dt, List<BoatRider> riders)
        {
            float moment = 0f;
            int leanSide = 0;
            for (int i = 0; i < riders.Count; i++)
            {
                BoatRider rider = riders[i];
                moment += rider.Offset * rider.Weight;
                if (rider.BuildsLean && Mathf.Abs(rider.Offset) >= _settings.edgeStart) leanSide += rider.Offset > 0f ? 1 : -1;
            }

            if (leanSide == 0)
            {
                _lean = Mathf.MoveTowards(_lean, 0f, _settings.leanRecoveryPerSecond * dt);
            }
            else
            {
                float side = Mathf.Sign(leanSide);
                float speed = _lean * side < 0f ? _settings.leanRecoveryPerSecond : _settings.leanDegreesPerSecond;
                _lean = Mathf.MoveTowards(_lean, side * _settings.maxLeanDegrees, speed * dt);
            }

            float target = Mathf.Clamp(moment * _settings.degreesAtEdge + _lean, -_settings.maxAngle, _settings.maxAngle);
            Angle = Mathf.MoveTowards(Angle, target, _settings.followDegreesPerSecond * dt);

            bool anySliding = false;
            for (int i = 0; i < riders.Count; i++) anySliding |= IsSliding(riders[i]);
            if (!anySliding)
            {
                _slideTimer = 0f;
                return false;
            }

            _slideTimer += dt;
            if (_slideTimer < _settings.slideSeconds) return false;
            _slideTimer = 0f;
            return true;
        }

        /// <summary>At the low edge of a boat tilted past the slip angle.</summary>
        public bool IsSliding(in BoatRider rider)
        {
            return rider.CanSlip && Mathf.Abs(Angle) > _settings.slipAngle
                && rider.Offset * Mathf.Sign(Angle) >= _settings.edgeStart;
        }
    }
}
