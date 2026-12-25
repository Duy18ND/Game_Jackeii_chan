using System;

namespace HacHo
{
    /// <summary>One stilt walk: keep the balance with A/D against wind and waves until the end of the beach.</summary>
    public sealed class StiltWalkRound
    {
        private const float Step = 1f / 120f;

        private readonly StiltWalkSettings _settings;
        private readonly float _forceScale;
        private float _velocity;
        private float _recover;
        private float _pending;

        public StiltWalkRound(StiltWalkSettings settings, float forceScale)
        {
            _settings = settings ?? new StiltWalkSettings();
            _forceScale = forceScale;
        }

        public float Elapsed { get; private set; }
        public float Distance { get; private set; }
        /// <summary>-1..1, positive leans toward D.</summary>
        public float Tilt { get; private set; }
        public int Falls { get; private set; }
        public bool IsDown => _recover > 0f;
        public bool Won => Distance >= _settings.courseLength - 0.0001f;
        public bool IsOver => Won || Elapsed >= _settings.durationSeconds;
        public float TimeRemaining => Math.Max(0f, _settings.durationSeconds - Elapsed);
        public float Progress => Math.Min(1f, Distance / Math.Max(1f, _settings.courseLength));

        /// <summary>Wind plus the current wave at a moment of the walk. Fixed schedule, no randomness.</summary>
        public float ForceAt(float time)
        {
            double period = Math.Max(1f, _settings.windPeriodSeconds);
            double wind = _settings.windStrength *
                (0.7 * Math.Sin(2.0 * Math.PI * time / period) + 0.3 * Math.Sin(2.0 * Math.PI * time / (period * 0.37)));

            float interval = Math.Max(1f, _settings.waveIntervalSeconds);
            int wave = (int)(time / interval);
            double push = 0.0;
            if (wave > 0 && time - wave * interval < _settings.waveSeconds)
            {
                push = wave % 2 == 0 ? -_settings.waveStrength : _settings.waveStrength;
            }
            return (float)(wind + push) * _forceScale;
        }

        /// <summary>input: -1 (A) .. +1 (D).</summary>
        public void Tick(float dt, float input)
        {
            if (dt <= 0f) return;
            _pending += Math.Min(dt, 0.25f);
            while (_pending >= Step && !IsOver)
            {
                _pending -= Step;
                Simulate(Math.Max(-1f, Math.Min(1f, input)));
            }
        }

        private void Simulate(float input)
        {
            Elapsed += Step;
            if (_recover > 0f)
            {
                _recover -= Step;
                return;
            }

            float acceleration = Tilt * _settings.instability + ForceAt(Elapsed) + input * _settings.controlStrength
                - _velocity * _settings.damping;
            _velocity += acceleration * Step;
            Tilt += _velocity * Step;

            if (Math.Abs(Tilt) >= 1f)
            {
                Falls++;
                Distance = Math.Max(0f, Distance - _settings.fallLostDistance);
                Tilt = 0f;
                _velocity = 0f;
                _recover = _settings.fallRecoverSeconds;
                return;
            }

            Distance += _settings.walkSpeed * Step;
        }
    }
}
